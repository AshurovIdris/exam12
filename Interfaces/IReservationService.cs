using LibrarySystem.API.DTOs.Reservations;
using LibrarySystem.API.Helpers;
using LibrarySystem.API.Models;

namespace LibrarySystem.API.Interfaces
{
    public interface IReservationService
    {
        Task<Response<IEnumerable<Reservation>>> GetAllAsync(int? userId);
        Task<Response<Reservation>> GetByIdAsync(int id);
        Task<Response<Reservation>> CreateAsync(CreateReservationDto dto, int requestingUserId, bool isAdminOrLibrarian);
        Task<Response<bool>> CancelAsync(int id, int requestingUserId, bool isAdminOrLibrarian);
        Task<Response<Reservation>> FulfillAsync(int id);
    }
}
