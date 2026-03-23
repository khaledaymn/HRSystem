using HRSystem.DTO.BranchDTOs;
using HRSystem.DTO.ShiftDTOs;
using System.Text.Json.Serialization;

namespace HRSystem.DTO.AuthenticationDTOs
{
    public class AuthenticationDTO
    {
        /// <summary> Status message regarding the authentication attempt. </summary>
        /// <example>Login Successful</example>
        public string Message { get; set; }

        /// <summary> Unique Employee Identifier (GUID). </summary>
        /// <example>3fa85f64-5717-4562-b3fc-2c963f66afa6</example>
        public string? Id { get; set; }

        /// <summary> Full legal name of the employee. </summary>
        /// <example>Khaled Ayman</example>
        public string? Name { get; set; }

        /// <summary> Registered work email address. </summary>
        /// <example>k.ayman@hrsystem.com</example>
        public string? Email { get; set; }

        /// <summary> Bearer Token (JWT) for authorizing subsequent API requests. </summary>
        public string Token { get; set; }

        /// <summary> Assigned system roles (e.g., Admin, Employee). </summary>
        /// <example>["Admin"]</example>
        public IEnumerable<string> Roles { get; set; }

        /// <summary> List of work shifts assigned to this employee. </summary>
        public List<ShiftDTO> Shift { get; set; }

        /// <summary> Details of the assigned branch including GPS coordinates for attendance. </summary>
        public BranchDTO Branch { get; set; }

        /// <summary> Monthly base salary. </summary>
        /// <example>15000.00</example>
        public double? Salary { get; set; }

        /// <summary> National ID number. </summary>
        /// <example>2950101XXXXXXX</example>
        public string? NationalId { get; set; }

        /// <summary> Format: yyyy/MM/dd </summary>
        /// <example>2024/01/15</example>
        public string? HiringDate { get; set; }

        /// <summary> Format: yyyy/MM/dd </summary>
        /// <example>1995/05/20</example>
        public string? DateOfBarth { get; set; }

        /// <example>Male</example>
        public string? Gender { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }

        [JsonIgnore]
        public bool IsAuthenticated { get; set; }
    }
}
