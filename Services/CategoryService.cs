using LibrarySystem.API.Data;
using LibrarySystem.API.DTOs.Categories;
using LibrarySystem.API.Helpers;
using LibrarySystem.API.Interfaces;
using LibrarySystem.API.Models;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.API.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _context;

        public CategoryService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Response<IEnumerable<Category>>> GetAllAsync()
        {
            var categories = await _context.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync();
            return Response<IEnumerable<Category>>.SuccessResponse(categories);
        }

        public async Task<Response<Category>> GetByIdAsync(int id)
        {
            var category = await _context.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
            if (category == null)
            {
                return Response<Category>.FailResponse("Category not found.");
            }

            return Response<Category>.SuccessResponse(category);
        }

        public async Task<Response<Category>> CreateAsync(CreateCategoryDto dto)
        {
            var exists = await _context.Categories.AnyAsync(c => c.Name.ToLower() == dto.Name.ToLower());
            if (exists)
            {
                return Response<Category>.FailResponse("A category with this name already exists.");
            }

            var category = new Category
            {
                Name = dto.Name,
                Description = dto.Description,
                CreatedAt = DateTime.UtcNow
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return Response<Category>.SuccessResponse(category, "Category created successfully.");
        }

        public async Task<Response<Category>> UpdateAsync(int id, UpdateCategoryDto dto)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return Response<Category>.FailResponse("Category not found.");
            }

            if (!string.IsNullOrWhiteSpace(dto.Name)) category.Name = dto.Name;
            if (dto.Description != null) category.Description = dto.Description;

            await _context.SaveChangesAsync();

            return Response<Category>.SuccessResponse(category, "Category updated successfully.");
        }

        public async Task<Response<bool>> DeleteAsync(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return Response<bool>.FailResponse("Category not found.");
            }

            var hasBooks = await _context.Books.AnyAsync(b => b.CategoryId == id);
            if (hasBooks)
            {
                return Response<bool>.FailResponse("Cannot delete a category that has books assigned to it.");
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            return Response<bool>.SuccessResponse(true, "Category deleted successfully.");
        }
    }
}
