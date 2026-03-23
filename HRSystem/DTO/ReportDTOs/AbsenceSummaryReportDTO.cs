using HRSystem.DTO.AttendanceDTOs;
using HRSystem.DTO.EmployeeDTOs;

namespace HRSystem.DTO.ReportDTOs
{
    public class AbsenceSummaryReportDTO
    {
        /// <summary> Core employee identity and total hours. </summary>
        public ReportDTO BasicInformation { get; set; }

        /// <summary> Sample detail of the first absence recorded in the period. </summary>
        public EmployeeDetailsDTO OtherData { get; set; }
    }
}
