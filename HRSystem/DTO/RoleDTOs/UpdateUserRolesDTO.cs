using System.ComponentModel.DataAnnotations;

namespace HRSystem.DTO.RoleDTOs
{
    public class UpdateUserRolesDTO
    {
        /// <summary> The unique identifier (GUID) of the target employee. </summary>
        /// <example>user-guid-001</example>
        [Required]
        public string UserId { get; set; } = string.Empty;

        /// <summary> 
        /// A collection of role names to be assigned. 
        /// Note: Existing roles for this user will be removed and replaced by these.
        /// </summary>
        /// <example>["Admin", "Manager"]</example>
        [Required]
        public List<string> RoleName { get; set; } = new List<string>();
    }
}
