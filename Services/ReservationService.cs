using LibrarySystem.API.Data;
using LibrarySystem.API.DTOs.Reservations;
using LibrarySystem.API.Enums;
using LibrarySystem.API.Helpers;
using LibrarySystem.API.Interfaces;
using LibrarySystem.API.Models;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.API.Services
{
    public class ReservationService : IReservationService
    {
        private readonly AppDbContext _context;

        public ReservationService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Response<IEnumerable<Reservation>>> GetAllAsync(int? userId)
        {
            var query = _context.Reservations
                .Include(r => r.User)
                .Include(r => r.Book)
                .AsNoTracking()
                .AsQueryable();

            if (userId.HasValue)
            {
                query = query.Where(r => r.UserId == userId.Value);
            }

            var reservations = await query.OrderByDescending(r => r.ReservationDate).ToListAsync();
            return Response<IEnumerable<Reservation>>.SuccessResponse(reservations);
        }

        public async Task<Response<Reservation>> GetByIdAsync(int id)
        {
            var reservation = await _context.Reservations
                .Include(r => r.User)
                .Include(r => r.Book)
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == id);

            if (reservation == null)
            {
                return Response<Reservation>.FailResponse("Reservation not found.");
            }

            return Response<Reservation>.SuccessResponse(reservation);
        }

        public async Task<Response<Reservation>> CreateAsync(CreateReservationDto dto, int requestingUserId, bool isAdminOrLibrarian)
        {
            var targetUserId = isAdminOrLibrarian && dto.UserId.HasValue ? dto.UserId.Value : requestingUserId;

            var user = await _context.Users.FindAsync(targetUserId);
            if (user == null || !user.IsActive)
            {
                return Response<Reservation>.FailResponse("User not found or inactive.");
            }

            var book = await _context.Books.Include(b => b.Copies).FirstOrDefaultAsync(b => b.Id == dto.BookId);
            if (book == null)
            {
                return Response<Reservation>.FailResponse("Book not found.");
            }

            var alreadyReserved = await _context.Reservations.AnyAsync(r =>
                r.UserId == targetUserId && r.BookId == dto.BookId && r.Status == ReservationStatus.Pending);

            if (alreadyReserved)
            {
                return Response<Reservation>.FailResponse("You already have a pending reservation for this book.");
            }

            var hasAvailableCopy = book.Copies.Any(c => c.Status == CopyStatus.Available);
            if (hasAvailableCopy)
            {
                return Response<Reservation>.FailResponse("This book currently has available copies. Please borrow it directly instead of reserving.");
            }

            var reservation = new Reservation
            {
                UserId = targetUserId,
                BookId = dto.BookId,
                Status = ReservationStatus.Pending,
                ReservationDate = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            };

            _context.Reservations.Add(reservation);
            await _context.SaveChangesAsync();

            var created = await _context.Reservations
                .Include(r => r.User)
                .Include(r => r.Book)
                .FirstAsync(r => r.Id == reservation.Id);

            return Response<Reservation>.SuccessResponse(created, "Reservation created successfully.");
        }

        public async Task<Response<bool>> CancelAsync(int id, int requestingUserId, bool isAdminOrLibrarian)
        {
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation == null)
            {
                return Response<bool>.FailResponse("Reservation not found.");
            }

            if (!isAdminOrLibrarian && reservation.UserId != requestingUserId)
            {
                return Response<bool>.FailResponse("You are not authorized to cancel this reservation.");
            }

            if (reservation.Status != ReservationStatus.Pending)
            {
                return Response<bool>.FailResponse("Only pending reservations can be cancelled.");
            }

            reservation.Status = ReservationStatus.Cancelled;
            await _context.SaveChangesAsync();

            return Response<bool>.SuccessResponse(true, "Reservation cancelled successfully.");
        }

        public async Task<Response<Reservation>> FulfillAsync(int id)
        {
            var reservation = await _context.Reservations
                .Include(r => r.Book)!.ThenInclude(b => b!.Copies)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (reservation == null)
            {
                return Response<Reservation>.FailResponse("Reservation not found.");
            }

            if (reservation.Status != ReservationStatus.Pending)
            {
                return Response<Reservation>.FailResponse("Only pending reservations can be fulfilled.");
            }

            var availableCopy = reservation.Book?.Copies
                .FirstOrDefault(c => c.Status is CopyStatus.Available or CopyStatus.Reserved);

            if (availableCopy == null)
            {
                return Response<Reservation>.FailResponse("No available copy to fulfill this reservation.");
            }

            reservation.Status = ReservationStatus.Fulfilled;
            await _context.SaveChangesAsync();

            var updated = await _context.Reservations
                .Include(r => r.User)
                .Include(r => r.Book)
                .FirstAsync(r => r.Id == reservation.Id);

            return Response<Reservation>.SuccessResponse(updated, "Reservation fulfilled. Please proceed to issue the loan for this copy.");
        }
    }
}
