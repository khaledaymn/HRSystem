namespace HRSystem.DTO.ShiftDTOs
{
    public class ShiftDTO
    {
        /// <summary> The unique database identifier for the master shift record. </summary>
        /// <example>10</example>
        public int Id { get; set; }

        /// <summary> 
        /// Shift commencement time. 
        /// Standardized in 24-hour format (H:mm) without date components.
        /// </summary>
        /// <example>08:30</example>
        public string? StartTime { get; set; }

        /// <summary> 
        /// Shift conclusion time. 
        /// Standardized in 24-hour format (H:mm). 
        /// If less than StartTime, the shift is logically treated as an overnight operation.
        /// </summary>
        /// <example>16:45</example>
        public string? EndTime { get; set; }

        /// <summary> 
        /// The unique Identity GUID of the employee assigned to this shift. 
        /// Maps to the AspNetUsers table.
        /// </summary>
        /// <example>emp-7721-v4-guid</example>
        public string EmployeeId { get; set; } = string.Empty;
    }
}
