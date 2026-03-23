using System.ComponentModel.DataAnnotations;
namespace HRSystem.DTO.AttendanceDTOs
{
    public class AttendanceDTO
    {
        /// <summary> The exact timestamp of the check-in attempt. </summary>
        /// <example>2025-03-24T08:30:00Z</example>
        [Required(ErrorMessage = "Time of attendance is required.")]
        public DateTime TimeOfAttend { get; set; }

        /// <summary> Current GPS Latitude of the employee's device. </summary>
        /// <example>30.0444</example>
        [Required(ErrorMessage = "Latitude is required.")]
        [Range(-90, 90, ErrorMessage = "Latitude must be between -90 and 90.")]
        public double Latitude { get; set; }

        /// <summary> Current GPS Longitude of the employee's device. </summary>
        /// <example>31.2357</example>
        [Required(ErrorMessage = "Longitude is required.")]
        [Range(-180, 180, ErrorMessage = "Longitude must be between -180 and 180.")]
        public double Longitude { get; set; }

        /// <summary> The Identity GUID of the employee. </summary>
        /// <example>emp-9921-v4</example>
        [Required(ErrorMessage = "Employee ID is required.")]
        public string EmployeeId { get; set; } = default!;
    }
}
