using System.ComponentModel.DataAnnotations;

namespace HRSystem.DTO.AuthenticationDTOs
{
    public class ResetPasswordDTO
    {
        /// <summary> The security token received via email. </summary>
        /// <example>CfDJ8M... (Long Encoded String)</example>
        [Required(ErrorMessage = "Token is Required")]
        public string Token { get; set; }

        /// <summary> The employee's registered email address. </summary>
        /// <example>employee@hrsystem.com</example>
        [Required(ErrorMessage = "Email is Required")]
        [EmailAddress(ErrorMessage = "Email not in correct format")]
        public string Email { get; set; }

        /// <summary> The new secure password for the account. </summary>
        /// <example>NewSecureP@ss123</example>
        [Required(ErrorMessage = "Password is Required")]
        public string Password { get; set; }
    }
}
