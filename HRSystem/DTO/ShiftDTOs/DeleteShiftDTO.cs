using System.ComponentModel.DataAnnotations;

namespace HRSystem.DTO.ShiftDTOs
{
    public class DeleteShiftDTO
    {
        /// <summary> The unique identifier of the Master Shift. </summary>
        /// <example>105</example>
        [Required]
        public int ShiftId { get; set; }

        /// <summary> The Identity GUID of the employee currently assigned to this shift. </summary>
        /// <example>emp-7721-v4</example>
        [Required]
        public string EmployeeId { get; set; } = string.Empty;
    }
}
