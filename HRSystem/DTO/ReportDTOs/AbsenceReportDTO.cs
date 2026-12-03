using HRSystem.DTO.EmployeeDTOs;

namespace HRSystem.DTO.ReportDTOs
{
    public class AbsenceReportDTO
    {
        /// <summary> Employee's full name. </summary>
        /// <example>Maged Ali</example>
        public string EmployeeName { get; set; }

        /// <summary> Employee's corporate email. </summary>
        /// <example>maged@company.com</example>
        public string Email { get; set; }

        /// <summary> Nested list of detailed absence entries (Date and Hours). </summary>
        public List<EmployeeDetailsDTO> Data { get; set; }
    }
}
