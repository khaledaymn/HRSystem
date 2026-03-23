namespace HRSystem.DTO.EmployeeDTOs
{
    public class EmployeeVacationsDTO
    {
        /// <summary> The full name of the employee. </summary>
        /// <example>Khaled Ayman</example>
        public string EmployeeName { get; set; }

        /// <summary> Total vacation days calculated by dividing total hours by daily working hours. </summary>
        /// <example>2.5</example>
        public double TotalVacationDays { get; set; }

        /// <summary> List of specific dates and hours consumed for vacations. </summary>
        public List<EmployeeDetailsDTO> EmployeeVacationDetails { get; set; }
    }
}
