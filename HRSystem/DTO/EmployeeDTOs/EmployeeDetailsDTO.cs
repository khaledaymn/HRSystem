namespace HRSystem.DTO.EmployeeDTOs
{
    public class EmployeeDetailsDTO
    {
        /// <summary> Number of vacation hours taken on this specific date. </summary>
        /// <example>8.0</example>
        public double Hours { get; set; }

        /// <summary> The date of the vacation in YYYY-MM-DD format. </summary>
        /// <example>2025-03-19</example>
        public string Date { get; set; }
    }
}
