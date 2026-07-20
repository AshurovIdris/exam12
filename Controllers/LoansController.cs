using System.Security.Claims;
using LibrarySystem.API.DTOs.Loans;
using LibrarySystem.API.Helpers;
using LibrarySystem.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibrarySystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class LoansController : ControllerBase
    {
        private readonly ILoanService _loanService;

        public LoansController(ILoanService loanService)
        {
            _loanService = loanService;
        }

        private int CurrentUserId =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

        private bool IsStaff => User.IsInRole(UserRoles.Admin) || User.IsInRole(UserRoles.Librarian);

        [HttpGet]
        [Authorize(Roles = UserRoles.Admin + "," + UserRoles.Librarian)]
        public async Task<IActionResult> GetAll([FromQuery] int? userId, [FromQuery] bool? isReturned)
        {
            var result = await _loanService.GetAllAsync(userId, isReturned);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _loanService.GetByIdAsync(id);
            if (!result.Success)
            {
                return NotFound(result);
            }

            if (!IsStaff && result.Data!.UserId != CurrentUserId)
            {
                return Forbid();
            }

            return Ok(result);
        }

        [HttpGet("my-loans")]
        public async Task<IActionResult> GetMyLoans()
        {
            var result = await _loanService.GetLoansByUserAsync(CurrentUserId);
            return Ok(result);
        }

        [Authorize(Roles = UserRoles.Admin + "," + UserRoles.Librarian)]
        [HttpPost("issue")]
        public async Task<IActionResult> IssueLoan([FromBody] IssueLoanDto dto)
        {
            var result = await _loanService.IssueLoanAsync(dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [Authorize(Roles = UserRoles.Admin + "," + UserRoles.Librarian)]
        [HttpPost("return")]
        public async Task<IActionResult> ReturnLoan([FromBody] ReturnLoanDto dto)
        {
            var result = await _loanService.ReturnLoanAsync(dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [Authorize(Roles = UserRoles.Admin + "," + UserRoles.Librarian)]
        [HttpGet("overdue")]
        public async Task<IActionResult> GetOverdue()
        {
            var result = await _loanService.GetOverdueLoansAsync();
            return Ok(result);
        }
    }
}
