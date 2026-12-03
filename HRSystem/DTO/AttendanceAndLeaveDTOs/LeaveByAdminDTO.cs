using System.ComponentModel.DataAnnotations;

namespace HRSystem.DTO.AttendanceAndLeaveDTOs
{
    public class LeaveByAdminDTO
    {
        /// <summary> The unique Identity GUID of the employee. </summary>
        /// <example>emp-9921-v4</example>
        [Required]
        public string EmployeeId { get; set; }

        /// <summary> The specific Shift ID to record the leave against. </summary>
        /// <example>1</example>
        [Required]
        public int ShiftId { get; set; }

        /// <summary> The targeted date for the leave record. </summary>
        /// <example>2025-03-24T00:00:00Z</example>
        [Required]
        public DateTime LeaveDate { get; set; }
    }
}
