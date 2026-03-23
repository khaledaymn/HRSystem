namespace HRSystem.DTO.EmployeeDTOs
{
    public class PaginationDTO
    {
        /// <summary> The page index to retrieve. Starts from 1. </summary>
        /// <example>1</example>
        public int PageNumber { get; set; } = 1;

        /// <summary> Number of records per page. </summary>
        /// <example>10</example>
        public int PageSize { get; set; } = 100;

        /// <summary> Filter by full or partial employee name. </summary>
        /// <example>Ahmed Ali</example>
        public string? Name { get; set; }

        /// <summary> Filter by full or partial email address. </summary>
        /// <example>employee@hrsystem.com</example>
        public string? Email { get; set; }

        /// <summary> Filter by mobile or phone number. </summary>
        /// <example>+201098684485</example>
        public string? PhoneNumber { get; set; }

        /// <summary> Filter by unique 14-digit National ID. </summary>
        /// <example>29505201234567</example>
        public string? NationalId { get; set; }

        /// <summary> Filter by Gender (e.g., Male or Female). </summary>
        /// <example>Male</example>
        public string? Gender { get; set; }

        /// <summary> Filter by exact hiring date. </summary>
        /// <example>2024-01-15T00:00:00</example>
        public DateTime? HiringDate { get; set; }

        /// <summary> Filter by exact date of birth. </summary>
        /// <example>1995-05-20T00:00:00</example>
        public DateTime? DateOfBarth { get; set; }

        /// <summary> Filter by exact base salary amount. </summary>
        /// <example>15000</example>
        public double? Salary { get; set; }
    }
}
