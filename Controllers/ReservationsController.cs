using System.Security.Claims;
using LibrarySystem.API.DTOs.Reservations;
using LibrarySystem.API.Helpers;
using LibrarySystem.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibrarySystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ReservationsController : ControllerBase
    {
        private readonly IReservationService _reservationService;

        public ReservationsController(IReservationService reservationService)
        {
            _reservationService = reservationService;
        }

        private int CurrentUserId =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

        private bool IsStaff => User.IsInRole(UserRoles.Admin) || User.IsInRole(UserRoles.Librarian);

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int? userId)
        {
            // Members can only view their own reservations.
            var effectiveUserId = IsStaff ? userId : CurrentUserId;
            var result = await _reservationService.GetAllAsync(effectiveUserId);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _reservationService.GetByIdAsync(id);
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

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateReservationDto dto)
        {
            var result = await _reservationService.CreateAsync(dto, CurrentUserId, IsStaff);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("{id:int}/cancel")]
        public async Task<IActionResult> Cancel(int id)
        {
            var result = await _reservationService.CancelAsync(id, CurrentUserId, IsStaff);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [Authorize(Roles = UserRoles.Admin + "," + UserRoles.Librarian)]
        [HttpPost("{id:int}/fulfill")]
        public async Task<IActionResult> Fulfill(int id)
        {
            var result = await _reservationService.FulfillAsync(id);
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}
