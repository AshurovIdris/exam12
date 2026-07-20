using LibrarySystem.API.DTOs.Loans;
using LibrarySystem.API.Helpers;
using LibrarySystem.API.Models;

namespace LibrarySystem.API.Interfaces
{
    public interface ILoanService
    {
        Task<Response<IEnumerable<Loan>>> GetAllAsync(int? userId, bool? isReturned);
        Task<Response<Loan>> GetByIdAsync(int id);
        Task<Response<Loan>> IssueLoanAsync(IssueLoanDto dto);
        Task<Response<Loan>> ReturnLoanAsync(ReturnLoanDto dto);
        Task<Response<IEnumerable<Loan>>> GetOverdueLoansAsync();
        Task<Response<IEnumerable<Loan>>> GetLoansByUserAsync(int userId);
    }
}
