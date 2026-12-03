namespace HRSystem.DTO.EmployeeDTOs
{
    public class EmployeesWithSalaryDTO
    {
        /// <summary> The unique Identity GUID of the employee. </summary>
        /// <example>emp-9921-v4</example>
        public string EmployeeId { get; set; }

        /// <summary> The full display name of the employee. </summary>
        /// <example>Ahmed Mohamed</example>
        public string EmployeeName { get; set; } = string.Empty;

        /// <summary> The calculated net salary after all additions and deductions. </summary>
        /// <example>14250.75</example>
        public double NetSalary { get; set; }
    }
}
