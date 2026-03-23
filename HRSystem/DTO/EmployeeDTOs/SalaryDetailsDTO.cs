namespace HRSystem.DTO.EmployeeDTOs
{
    public class SalaryDetailsDTO
    {
        /// <summary> Full display name of the employee. </summary>
        /// <example>Khaled Ayman</example>
        public string EmployeeName { get; set; }

        /// <summary> The fixed monthly base salary. </summary>
        /// <example>10000.0</example>
        public double BaseSalary { get; set; }

        /// <summary> Total hours of approved overtime work. </summary>
        /// <example>5.0</example>
        public double OverTime { get; set; }

        /// <summary> Monetary reward for overtime based on system rates. </summary>
        /// <example>250.0</example>
        public double OverTimeSalary { get; set; }

        /// <summary> Total cumulative hours of lateness. </summary>
        /// <example>2.0</example>
        public double LateTime { get; set; }

        /// <summary> Deduction amount for late arrival. </summary>
        /// <example>100.0</example>
        public double LateTimeSalary { get; set; }

        /// <summary> Total days marked as absent without excuse. </summary>
        /// <example>1.0</example>
        public double NumberOfAbsentDays { get; set; }

        /// <summary> Total deduction for absenteeism. </summary>
        /// <example>333.33</example>
        public double AbsentDaysSalary { get; set; }

        /// <summary> Commission or sales-based incentive. </summary>
        /// <example>500.0</example>
        public decimal SalesPercentage { get; set; }

        /// <summary> Additional pay for working on Fridays (if applicable). </summary>
        /// <example>200.0</example>
        public decimal FridaySalary { get; set; }

        /// <summary> The final net salary amount after all adjustments. </summary>
        /// <example>10516.67</example>
        public double TotalSalary { get; set; }

        /// <summary> Billing month. </summary>
        /// <example>3</example>
        public int Month { get; set; }

        /// <summary> Billing year. </summary>
        /// <example>2026</example>
        public int Year { get; set; }
    }
}
