namespace HRSystem.DTO.AttendanceDTOs
{
    public class ParamDTO
    {
        /// <summary> Page number for results pagination. Starts at 1. </summary>
        /// <example>1</example>
        public int PageNumber { get; set; } = 1;

        /// <summary> Maximum number of employee records per page. </summary>
        /// <example>50</example>
        public int PageSize { get; set; } = 100;

        /// <summary> Filter records by a specific Year. Defaults to Current Year if null. </summary>
        /// <example>2025</example>
        public int? Year { get; set; }

        /// <summary> Filter records by a specific Month (1-12). Defaults to Current Month if null. </summary>
        /// <example>3</example>
        public int? Month { get; set; }
    }
}
