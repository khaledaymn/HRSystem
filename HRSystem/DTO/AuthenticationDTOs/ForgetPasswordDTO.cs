using System.ComponentModel.DataAnnotations;

namespace HRSystem.DTO.AuthenticationDTOs
{
    public class ForgetPasswordDTO
    {
        /// <summary> The registered email address of the employee. </summary>
        /// <example>employee@hrsystem.com</example>
        [Required(ErrorMessage = "This Field Required")]
        [EmailAddress(ErrorMessage = "Invalid Mail")]
        public string Email { get; set; }
    }
}
