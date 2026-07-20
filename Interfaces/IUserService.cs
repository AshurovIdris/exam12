using LibrarySystem.API.DTOs.Users;
using LibrarySystem.API.Helpers;
using LibrarySystem.API.Models;

namespace LibrarySystem.API.Interfaces
{
    public interface IUserService
    {
        Task<Response<IEnumerable<User>>> GetAllAsync();
        Task<Response<User>> GetByIdAsync(int id);
        Task<Response<User>> CreateAsync(CreateUserDto dto);
        Task<Response<User>> UpdateAsync(int id, UpdateUserDto dto);
        Task<Response<bool>> DeleteAsync(int id);
        Task<Response<bool>> ToggleActiveAsync(int id, bool isActive);
    }
}
