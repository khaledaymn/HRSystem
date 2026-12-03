namespace HRSystem.DTO.RoleDTOs
{
    public class RoleDTO
    {
        /// <summary> The unique identifier (GUID) of the role. </summary>
        /// <example>role-admin-123</example>
        public string? Id { get; set; }

        /// <summary> The display name of the role. </summary>
        /// <example>Admin</example>
        public string? Name { get; set; }
    }
}
