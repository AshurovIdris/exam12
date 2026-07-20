using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.API.DTOs.Reservations
{
    public class CreateReservationDto
    {
        [Required]
        public int BookId { get; set; }

        /// <summary>
        /// Only used by Admin/Librarian creating a reservation on behalf of a user.
        /// Members creating their own reservation should leave this null (taken from the token).
        /// </summary>
        public int? UserId { get; set; }
    }
}
