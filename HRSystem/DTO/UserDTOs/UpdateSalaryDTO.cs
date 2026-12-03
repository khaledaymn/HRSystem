using System.ComponentModel.DataAnnotations;

namespace HRSystem.DTO.UserDTOs
{
    public class UpdateSalaryDTO
    {
        /// <summary> The unique Identity GUID of the employee. </summary>
        /// <example>emp-9921-v4</example>
        [Required]
        public string EmployeeId { get; set; }

        /// <summary> The new net salary value to be assigned. Must be non-negative. </summary>
        /// <example>15500.50</example>
        [Range(0, double.MaxValue)]
        public double NetSalary { get; set; }

        /// <summary> The specific month for which the salary is being adjusted (1-12). </summary>
        /// <example>3</example>
        [Range(1, 12)]
        public int Month { get; set; }

        /// <summary> The specific fiscal year for the adjustment. </summary>
        /// <example>2026</example>
        public int Year { get; set; }
    }
}
