using LibrarySystem.API.Data;
using LibrarySystem.API.DTOs.Users;
using LibrarySystem.API.Helpers;
using LibrarySystem.API.Interfaces;
using LibrarySystem.API.Models;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.API.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Response<IEnumerable<User>>> GetAllAsync()
        {
            var users = await _context.Users.AsNoTracking().OrderBy(u => u.FullName).ToListAsync();
            return Response<IEnumerable<User>>.SuccessResponse(users);
        }

        public async Task<Response<User>> GetByIdAsync(int id)
        {
            var user = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
            if (user == null)
            {
                return Response<User>.FailResponse("User not found.");
            }

            return Response<User>.SuccessResponse(user);
        }

        public async Task<Response<User>> CreateAsync(CreateUserDto dto)
        {
            var emailExists = await _context.Users.AnyAsync(u => u.Email.ToLower() == dto.Email.ToLower());
            if (emailExists)
            {
                return Response<User>.FailResponse("Email is already in use.");
            }

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                PhoneNumber = dto.PhoneNumber,
                Address = dto.Address,
                Role = string.IsNullOrWhiteSpace(dto.Role) ? UserRoles.Member : dto.Role,
                IsActive = true,
                IsEmailVerified = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Response<User>.SuccessResponse(user, "User created successfully.");
        }

        public async Task<Response<User>> UpdateAsync(int id, UpdateUserDto dto)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return Response<User>.FailResponse("User not found.");
            }

            if (!string.IsNullOrWhiteSpace(dto.FullName)) user.FullName = dto.FullName;
            if (dto.PhoneNumber != null) user.PhoneNumber = dto.PhoneNumber;
            if (dto.Address != null) user.Address = dto.Address;
            if (!string.IsNullOrWhiteSpace(dto.Role)) user.Role = dto.Role;
            if (dto.IsActive.HasValue) user.IsActive = dto.IsActive.Value;

            user.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return Response<User>.SuccessResponse(user, "User updated successfully.");
        }

        public async Task<Response<bool>> DeleteAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return Response<bool>.FailResponse("User not found.");
            }

            var hasActiveLoans = await _context.Loans.AnyAsync(l => l.UserId == id && !l.IsReturned);
            if (hasActiveLoans)
            {
                return Response<bool>.FailResponse("Cannot delete a user with active loans.");
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return Response<bool>.SuccessResponse(true, "User deleted successfully.");
        }

        public async Task<Response<bool>> ToggleActiveAsync(int id, bool isActive)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return Response<bool>.FailResponse("User not found.");
            }

            user.IsActive = isActive;
            user.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return Response<bool>.SuccessResponse(true, isActive ? "User activated." : "User deactivated.");
        }
    }
}
