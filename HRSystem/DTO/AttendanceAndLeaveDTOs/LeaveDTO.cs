using System.ComponentModel.DataAnnotations;

namespace HRSystem.DTO.AttendanceDTOs
{
    public class LeaveDTO
    {
        /// <summary> The exact timestamp of the check-out (leave) attempt. </summary>
        /// <example>2025-03-24T17:05:00Z</example>
        [Required(ErrorMessage = "Time of leave is required.")]
        public DateTime TimeOfLeave { get; set; }

        /// <summary> Current GPS Latitude for location verification. </summary>
        /// <example>30.0444</example>
        [Required(ErrorMessage = "Latitude is required.")]
        [Range(-90, 90)]
        public double Latitude { get; set; }

        /// <summary> Current GPS Longitude for location verification. </summary>
        /// <example>31.2357</example>
        [Required(ErrorMessage = "Longitude is required.")]
        [Range(-180, 180)]
        public double Longitude { get; set; }

        /// <summary> The Identity GUID of the employee. </summary>
        /// <example>emp-7721-v4</example>
        [Required(ErrorMessage = "Employee ID is required.")]
        public string EmployeeId { get; set; } = default!;
    }
}
