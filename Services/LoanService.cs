using LibrarySystem.API.Data;
using LibrarySystem.API.DTOs.Loans;
using LibrarySystem.API.Enums;
using LibrarySystem.API.Helpers;
using LibrarySystem.API.Interfaces;
using LibrarySystem.API.Models;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.API.Services
{
    public class LoanService : ILoanService
    {
        private readonly AppDbContext _context;
        private const decimal FinePerDay = 0.50m;

        public LoanService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Response<IEnumerable<Loan>>> GetAllAsync(int? userId, bool? isReturned)
        {
            var query = _context.Loans
                .Include(l => l.User)
                .Include(l => l.BookCopy)!.ThenInclude(bc => bc!.Book)
                .AsNoTracking()
                .AsQueryable();

            if (userId.HasValue)
            {
                query = query.Where(l => l.UserId == userId.Value);
            }

            if (isReturned.HasValue)
            {
                query = query.Where(l => l.IsReturned == isReturned.Value);
            }

            var loans = await query.OrderByDescending(l => l.LoanDate).ToListAsync();
            return Response<IEnumerable<Loan>>.SuccessResponse(loans);
        }

        public async Task<Response<Loan>> GetByIdAsync(int id)
        {
            var loan = await _context.Loans
                .Include(l => l.User)
                .Include(l => l.BookCopy)!.ThenInclude(bc => bc!.Book)
                .AsNoTracking()
                .FirstOrDefaultAsync(l => l.Id == id);

            if (loan == null)
            {
                return Response<Loan>.FailResponse("Loan not found.");
            }

            return Response<Loan>.SuccessResponse(loan);
        }

        public async Task<Response<Loan>> IssueLoanAsync(IssueLoanDto dto)
        {
            var user = await _context.Users.FindAsync(dto.UserId);
            if (user == null || !user.IsActive)
            {
                return Response<Loan>.FailResponse("User not found or inactive.");
            }

            var copy = await _context.BookCopies.FindAsync(dto.BookCopyId);
            if (copy == null)
            {
                return Response<Loan>.FailResponse("Book copy not found.");
            }

            if (copy.Status != CopyStatus.Available)
            {
                return Response<Loan>.FailResponse("This copy is not currently available for loan.");
            }

            var outstandingFines = await _context.Loans
                .AnyAsync(l => l.UserId == dto.UserId && l.IsReturned && l.FineAmount > 0 && !l.IsFinePaid);

            if (outstandingFines)
            {
                return Response<Loan>.FailResponse("User has unpaid fines. Please settle fines before issuing new loans.");
            }

            var loan = new Loan
            {
                UserId = dto.UserId,
                BookCopyId = dto.BookCopyId,
                LoanDate = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.AddDays(dto.LoanPeriodDays),
                IsReturned = false,
                Notes = dto.Notes,
                CreatedAt = DateTime.UtcNow
            };

            copy.Status = CopyStatus.Loaned;

            _context.Loans.Add(loan);
            await _context.SaveChangesAsync();

            var created = await _context.Loans
                .Include(l => l.User)
                .Include(l => l.BookCopy)!.ThenInclude(bc => bc!.Book)
                .FirstAsync(l => l.Id == loan.Id);

            return Response<Loan>.SuccessResponse(created, "Loan issued successfully.");
        }

        public async Task<Response<Loan>> ReturnLoanAsync(ReturnLoanDto dto)
        {
            var loan = await _context.Loans
                .Include(l => l.BookCopy)
                .FirstOrDefaultAsync(l => l.Id == dto.LoanId);

            if (loan == null)
            {
                return Response<Loan>.FailResponse("Loan not found.");
            }

            if (loan.IsReturned)
            {
                return Response<Loan>.FailResponse("This loan has already been returned.");
            }

            loan.ReturnDate = DateTime.UtcNow;
            loan.IsReturned = true;

            if (loan.ReturnDate > loan.DueDate)
            {
                var daysLate = (loan.ReturnDate.Value.Date - loan.DueDate.Date).Days;
                loan.FineAmount = daysLate * FinePerDay;
            }

            if (dto.MarkFineAsPaid)
            {
                loan.IsFinePaid = true;
            }

            if (dto.Notes != null)
            {
                loan.Notes = dto.Notes;
            }

            if (loan.BookCopy != null)
            {
                loan.BookCopy.Status = CopyStatus.Available;
            }

            await _context.SaveChangesAsync();

            // If there's a pending reservation for this book, mark the next one as fulfillable.
            if (loan.BookCopy != null)
            {
                var pendingReservation = await _context.Reservations
                    .Where(r => r.BookId == loan.BookCopy.BookId && r.Status == ReservationStatus.Pending)
                    .OrderBy(r => r.ReservationDate)
                    .FirstOrDefaultAsync();

                if (pendingReservation != null)
                {
                    // Reserve this now-available copy for the next person in line.
                    loan.BookCopy.Status = CopyStatus.Reserved;
                    pendingReservation.ExpiryDate = DateTime.UtcNow.AddDays(2);
                    await _context.SaveChangesAsync();
                }
            }

            var updated = await _context.Loans
                .Include(l => l.User)
                .Include(l => l.BookCopy)!.ThenInclude(bc => bc!.Book)
                .FirstAsync(l => l.Id == loan.Id);

            return Response<Loan>.SuccessResponse(updated, "Loan returned successfully.");
        }

        public async Task<Response<IEnumerable<Loan>>> GetOverdueLoansAsync()
        {
            var overdue = await _context.Loans
                .Include(l => l.User)
                .Include(l => l.BookCopy)!.ThenInclude(bc => bc!.Book)
                .AsNoTracking()
                .Where(l => !l.IsReturned && l.DueDate < DateTime.UtcNow)
                .OrderBy(l => l.DueDate)
                .ToListAsync();

            return Response<IEnumerable<Loan>>.SuccessResponse(overdue);
        }

        public async Task<Response<IEnumerable<Loan>>> GetLoansByUserAsync(int userId)
        {
            var loans = await _context.Loans
                .Include(l => l.BookCopy)!.ThenInclude(bc => bc!.Book)
                .AsNoTracking()
                .Where(l => l.UserId == userId)
                .OrderByDescending(l => l.LoanDate)
                .ToListAsync();

            return Response<IEnumerable<Loan>>.SuccessResponse(loans);
        }
    }
}
