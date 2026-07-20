using LibrarySystem.API.Data;
using LibrarySystem.API.DTOs.Books;
using LibrarySystem.API.Enums;
using LibrarySystem.API.Helpers;
using LibrarySystem.API.Interfaces;
using LibrarySystem.API.Models;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.API.Services
{
    public class BookService : IBookService
    {
        private readonly AppDbContext _context;

        public BookService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Response<IEnumerable<Book>>> GetAllAsync(string? search, int? categoryId, int page, int pageSize)
        {
            var query = _context.Books
                .Include(b => b.Category)
                .Include(b => b.Copies)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(b =>
                    b.Title.ToLower().Contains(term) ||
                    b.Author.ToLower().Contains(term) ||
                    (b.ISBN != null && b.ISBN.ToLower().Contains(term)));
            }

            if (categoryId.HasValue)
            {
                query = query.Where(b => b.CategoryId == categoryId.Value);
            }

            page = page < 1 ? 1 : page;
            pageSize = pageSize is < 1 or > 100 ? 20 : pageSize;

            var books = await query
                .OrderBy(b => b.Title)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Response<IEnumerable<Book>>.SuccessResponse(books);
        }

        public async Task<Response<Book>> GetByIdAsync(int id)
        {
            var book = await _context.Books
                .Include(b => b.Category)
                .Include(b => b.Copies)
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book == null)
            {
                return Response<Book>.FailResponse("Book not found.");
            }

            return Response<Book>.SuccessResponse(book);
        }

        public async Task<Response<Book>> CreateAsync(CreateBookDto dto)
        {
            var categoryExists = await _context.Categories.AnyAsync(c => c.Id == dto.CategoryId);
            if (!categoryExists)
            {
                return Response<Book>.FailResponse("Specified category does not exist.");
            }

            var book = new Book
            {
                Title = dto.Title,
                Author = dto.Author,
                ISBN = dto.ISBN,
                Publisher = dto.Publisher,
                PublicationYear = dto.PublicationYear,
                Description = dto.Description,
                CoverImageUrl = dto.CoverImageUrl,
                CategoryId = dto.CategoryId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            if (dto.InitialCopies > 0)
            {
                for (var i = 1; i <= dto.InitialCopies; i++)
                {
                    _context.BookCopies.Add(new BookCopy
                    {
                        BookId = book.Id,
                        CopyCode = $"BK{book.Id:D5}-{i:D3}",
                        Status = CopyStatus.Available,
                        CreatedAt = DateTime.UtcNow
                    });
                }
                await _context.SaveChangesAsync();
            }

            var created = await _context.Books
                .Include(b => b.Category)
                .Include(b => b.Copies)
                .FirstAsync(b => b.Id == book.Id);

            return Response<Book>.SuccessResponse(created, "Book created successfully.");
        }

        public async Task<Response<Book>> UpdateAsync(int id, UpdateBookDto dto)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
            {
                return Response<Book>.FailResponse("Book not found.");
            }

            if (dto.CategoryId.HasValue)
            {
                var categoryExists = await _context.Categories.AnyAsync(c => c.Id == dto.CategoryId.Value);
                if (!categoryExists)
                {
                    return Response<Book>.FailResponse("Specified category does not exist.");
                }
                book.CategoryId = dto.CategoryId.Value;
            }

            if (!string.IsNullOrWhiteSpace(dto.Title)) book.Title = dto.Title;
            if (!string.IsNullOrWhiteSpace(dto.Author)) book.Author = dto.Author;
            if (dto.ISBN != null) book.ISBN = dto.ISBN;
            if (dto.Publisher != null) book.Publisher = dto.Publisher;
            if (dto.PublicationYear.HasValue) book.PublicationYear = dto.PublicationYear;
            if (dto.Description != null) book.Description = dto.Description;
            if (dto.CoverImageUrl != null) book.CoverImageUrl = dto.CoverImageUrl;

            book.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return Response<Book>.SuccessResponse(book, "Book updated successfully.");
        }

        public async Task<Response<bool>> DeleteAsync(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
            {
                return Response<bool>.FailResponse("Book not found.");
            }

            var hasActiveLoans = await _context.Loans
                .Include(l => l.BookCopy)
                .AnyAsync(l => l.BookCopy!.BookId == id && !l.IsReturned);

            if (hasActiveLoans)
            {
                return Response<bool>.FailResponse("Cannot delete a book that has copies currently on loan.");
            }

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();

            return Response<bool>.SuccessResponse(true, "Book deleted successfully.");
        }

        public async Task<Response<BookCopy>> AddCopyAsync(CreateBookCopyDto dto)
        {
            var book = await _context.Books.FindAsync(dto.BookId);
            if (book == null)
            {
                return Response<BookCopy>.FailResponse("Book not found.");
            }

            var copyCode = string.IsNullOrWhiteSpace(dto.CopyCode)
                ? $"BK{dto.BookId:D5}-{Guid.NewGuid().ToString()[..6].ToUpper()}"
                : dto.CopyCode;

            var codeExists = await _context.BookCopies.AnyAsync(c => c.CopyCode == copyCode);
            if (codeExists)
            {
                return Response<BookCopy>.FailResponse("A copy with this code already exists.");
            }

            var copy = new BookCopy
            {
                BookId = dto.BookId,
                CopyCode = copyCode,
                ShelfLocation = dto.ShelfLocation,
                Status = CopyStatus.Available,
                CreatedAt = DateTime.UtcNow
            };

            _context.BookCopies.Add(copy);
            await _context.SaveChangesAsync();

            return Response<BookCopy>.SuccessResponse(copy, "Book copy added successfully.");
        }

        public async Task<Response<IEnumerable<BookCopy>>> GetCopiesByBookIdAsync(int bookId)
        {
            var bookExists = await _context.Books.AnyAsync(b => b.Id == bookId);
            if (!bookExists)
            {
                return Response<IEnumerable<BookCopy>>.FailResponse("Book not found.");
            }

            var copies = await _context.BookCopies
                .AsNoTracking()
                .Where(c => c.BookId == bookId)
                .OrderBy(c => c.CopyCode)
                .ToListAsync();

            return Response<IEnumerable<BookCopy>>.SuccessResponse(copies);
        }

        public async Task<Response<bool>> DeleteCopyAsync(int copyId)
        {
            var copy = await _context.BookCopies.FindAsync(copyId);
            if (copy == null)
            {
                return Response<bool>.FailResponse("Book copy not found.");
            }

            var hasActiveLoan = await _context.Loans.AnyAsync(l => l.BookCopyId == copyId && !l.IsReturned);
            if (hasActiveLoan)
            {
                return Response<bool>.FailResponse("Cannot delete a copy that is currently on loan.");
            }

            _context.BookCopies.Remove(copy);
            await _context.SaveChangesAsync();

            return Response<bool>.SuccessResponse(true, "Book copy deleted successfully.");
        }
    }
}
