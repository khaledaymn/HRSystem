using System.ComponentModel.DataAnnotations;
namespace HRSystem.DTO.UserDTOs
{
    public class CreateUserDTO
    {
        /// <summary> Full legal name of the employee (used as Username). </summary>
        /// <example>Khaled Ayman</example>
        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; }

        /// <summary> Official work email address (Must be unique). </summary>
        /// <example>k.ayman@hrsystem.com</example>
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; }

        /// <summary> Current residential address. </summary>
        /// <example>123 Nasr City, Cairo, Egypt</example>
        [Required(ErrorMessage = "Address is required.")]
        public string Address { get; set; }

        /// <summary> Employee's date of birth (ISO Format). </summary>
        /// <example>1995-05-20T00:00:00</example>
        [Required(ErrorMessage = "Date of Birth is required.")]
        public DateTime DateOfBarth { get; set; }

        /// <summary> Active mobile or landline number. </summary>
        /// <example>+201098684485</example>
        [Required(ErrorMessage = "Phone number is required.")]
        [Phone(ErrorMessage = "Invalid phone number format.")]
        public string PhoneNumber { get; set; }

        /// <summary> 14-digit National Identification Number. </summary>
        /// <example>29505201234567</example>
        [Required(ErrorMessage = "National ID is required.")]
        public string Nationalid { get; set; }

        /// <summary> Gross monthly base salary. </summary>
        /// <example>15500.50</example>
        [Required(ErrorMessage = "Salary is required.")]
        [Range(0, int.MaxValue, ErrorMessage = "Salary must be a positive value.")]
        public double Salary { get; set; }

        /// <summary> Employee gender (Male / Female). </summary>
        /// <example>Male</example>
        [Required(ErrorMessage = "Gender is required.")]
        public string Gender { get; set; }

        /// <summary> The official date the employee joined the company. </summary>
        /// <example>2024-01-15T00:00:00</example>
        [Required(ErrorMessage = "Date of Work is required.")]
        public DateTime DateOfWork { get; set; }

        /// <summary> ID of the assigned office branch for geofencing. </summary>
        /// <example>1</example>
        [Required(ErrorMessage = "Branch ID is required.")]
        public int BranchId { get; set; }

        /// <summary> Account password (Min 8 characters, includes symbols). </summary>
        /// <example>P@ssw0rd2025</example>
        [Required(ErrorMessage = "Password is required.")]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters.")]
        public string Password { get; set; }
    }
}
