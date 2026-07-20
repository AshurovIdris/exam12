using LibrarySystem.API.DTOs.Books;
using LibrarySystem.API.Helpers;
using LibrarySystem.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibrarySystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? search,
            [FromQuery] int? categoryId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            var result = await _bookService.GetAllAsync(search, categoryId, page, pageSize);
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _bookService.GetByIdAsync(id);
            return result.Success ? Ok(result) : NotFound(result);
        }

        [Authorize(Roles = UserRoles.Admin + "," + UserRoles.Librarian)]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateBookDto dto)
        {
            var result = await _bookService.CreateAsync(dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [Authorize(Roles = UserRoles.Admin + "," + UserRoles.Librarian)]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateBookDto dto)
        {
            var result = await _bookService.UpdateAsync(id, dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [Authorize(Roles = UserRoles.Admin)]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _bookService.DeleteAsync(id);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [Authorize(Roles = UserRoles.Admin + "," + UserRoles.Librarian)]
        [HttpPost("copies")]
        public async Task<IActionResult> AddCopy([FromBody] CreateBookCopyDto dto)
        {
            var result = await _bookService.AddCopyAsync(dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [AllowAnonymous]
        [HttpGet("{bookId:int}/copies")]
        public async Task<IActionResult> GetCopies(int bookId)
        {
            var result = await _bookService.GetCopiesByBookIdAsync(bookId);
            return result.Success ? Ok(result) : NotFound(result);
        }

        [Authorize(Roles = UserRoles.Admin + "," + UserRoles.Librarian)]
        [HttpDelete("copies/{copyId:int}")]
        public async Task<IActionResult> DeleteCopy(int copyId)
        {
            var result = await _bookService.DeleteCopyAsync(copyId);
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}
