using LibrarySystem.API.DTOs.Books;
using LibrarySystem.API.Helpers;
using LibrarySystem.API.Models;

namespace LibrarySystem.API.Interfaces
{
    public interface IBookService
    {
        Task<Response<IEnumerable<Book>>> GetAllAsync(string? search, int? categoryId, int page, int pageSize);
        Task<Response<Book>> GetByIdAsync(int id);
        Task<Response<Book>> CreateAsync(CreateBookDto dto);
        Task<Response<Book>> UpdateAsync(int id, UpdateBookDto dto);
        Task<Response<bool>> DeleteAsync(int id);

        Task<Response<BookCopy>> AddCopyAsync(CreateBookCopyDto dto);
        Task<Response<IEnumerable<BookCopy>>> GetCopiesByBookIdAsync(int bookId);
        Task<Response<bool>> DeleteCopyAsync(int copyId);
    }
}
