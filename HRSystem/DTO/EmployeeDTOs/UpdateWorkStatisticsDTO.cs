using System.ComponentModel.DataAnnotations;

namespace HRSystem.DTO.EmployeeDTOs
{
    public class UpdateWorkStatisticsDTO
    {
        /// <summary> The unique Identity GUID of the employee. </summary>
        /// <example>emp-7721-v4</example>
        [Required]
        public string EmployeeId { get; set; }

        /// <summary> The specific calendar date to be updated. </summary>
        /// <example>2026-03-19T00:00:00</example>
        [Required]
        public DateTime Date { get; set; }

        /// <summary> 
        /// The category of statistic to update. 
        /// Supported values: 'Absent', 'Vacation', 'Overtime', 'Late'. 
        /// </summary>
        /// <example>Overtime</example>
        [Required]
        public string Type { get; set; }

        /// <summary> The corrected number of hours to be saved. Must be zero or positive. </summary>
        /// <example>4.5</example>
        [Range(0, 24)]
        public double Hours { get; set; }
    }
}
