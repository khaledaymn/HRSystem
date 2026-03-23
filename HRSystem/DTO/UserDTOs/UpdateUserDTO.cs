using System.ComponentModel.DataAnnotations;

namespace HRSystem.DTO.UserDTOs
{
    public class UpdateUserDTO
    {
        /// <summary> The unique Identity GUID of the user to be updated. </summary>
        /// <example>123e4567-e89b-12d3-a456-426614174000</example>
        [Required]
        public string Id { get; set; }

        /// <summary> Updated full name (also updates UserName). </summary>
        /// <example>John Doe Updated</example>
        public string? Name { get; set; }

        /// <summary> Updated work email address. </summary>
        /// <example>john.updated@hrsystem.com</example>
        public string? Email { get; set; }

        /// <summary> Updated residential address. </summary>
        /// <example>456 New Cairo, Egypt</example>
        public string? Address { get; set; }

        /// <summary> Updated date of birth. </summary>
        /// <example>1990-05-15T00:00:00</example>
        public DateTime? DateOfBarth { get; set; }

        /// <summary> Updated contact phone number. </summary>
        /// <example>+201012345678</example>
        public string? PhoneNumber { get; set; }

        /// <summary> Updated National ID number. </summary>
        /// <example>2900101XXXXXXX</example>
        public string? NationalId { get; set; }

        /// <summary> Adjusted gross base salary. </summary>
        /// <example>18500.0</example>
        public double? Salary { get; set; }

        /// <summary> Updated gender (Male / Female). </summary>
        /// <example>Male</example>
        public string? Gender { get; set; }

        /// <summary> Adjusted official hiring date. </summary>
        /// <example>2024-01-01T00:00:00</example>
        public DateTime? DateOfWork { get; set; }

        /// <summary> ID of the newly assigned office branch. </summary>
        /// <example>2</example>
        public int? BranchId { get; set; }
    }
}
