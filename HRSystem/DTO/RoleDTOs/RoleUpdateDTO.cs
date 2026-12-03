using System.ComponentModel.DataAnnotations;

namespace HRSystem.DTO.RoleDTOs
{
    public class RoleUpdateDTO
    {
        /// <summary> The unique identifier (GUID) of the role to be modified. </summary>
        /// <example>role-123-guid</example>
        [Required]
        public string RoleId { get; set; } = string.Empty;

        /// <summary> The new descriptive name for the role. </summary>
        /// <example>SeniorAdmin</example>
        [Required]
        public string RoleName { get; set; } = string.Empty;
    }
}
