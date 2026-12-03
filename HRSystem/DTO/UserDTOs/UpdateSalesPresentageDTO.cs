namespace HRSystem.DTO.UserDTOs
{
    public class UpdateSalesPresentageDTO
    {
        /// <summary> The unique Identity GUID of the employee. </summary>
        /// <example>emp-7721-v4</example>
        public string? EmployeeId { get; set; }

        /// <summary> The sales commission or incentive amount to be added. </summary>
        /// <example>1500.00</example>
        public decimal? SalesPercentage { get; set; }

        /// <summary> The additional daily rate for working on Fridays. </summary>
        /// <example>250.00</example>
        public decimal? FridaySalary { get; set; }

        /// <summary> The month for which these additions apply (1-12). </summary>
        /// <example>3</example>
        public int Month { get; set; }

        /// <summary> The fiscal year for these additions. </summary>
        /// <example>2026</example>
        public int Year { get; set; }
    }
}
