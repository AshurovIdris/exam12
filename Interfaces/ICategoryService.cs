using LibrarySystem.API.DTOs.Categories;
using LibrarySystem.API.Helpers;
using LibrarySystem.API.Models;

namespace LibrarySystem.API.Interfaces
{
    public interface ICategoryService
    {
        Task<Response<IEnumerable<Category>>> GetAllAsync();
        Task<Response<Category>> GetByIdAsync(int id);
        Task<Response<Category>> CreateAsync(CreateCategoryDto dto);
        Task<Response<Category>> UpdateAsync(int id, UpdateCategoryDto dto);
        Task<Response<bool>> DeleteAsync(int id);
    }
}
