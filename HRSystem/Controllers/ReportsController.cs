using HRSystem.DTO.AttendanceDTOs;
using HRSystem.Helper;
using HRSystem.Swagger.ReportsExamples.Requests;
using HRSystem.Swagger.ReportsExamples.Responses.Error;
using HRSystem.Swagger.ReportsExamples.Responses.Success;
using HRSystem.Swagger.UsersExamples.Requests;
using HRSystem.UnitOfWork;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ReportsController> logger;

        public ReportsController(IUnitOfWork unitOfWork, ILogger<ReportsController> logger)
        {
            _unitOfWork = unitOfWork;
            this.logger = logger;
        }

        #region Get Over Time

        [HttpGet]
        [Route("~/Reports/MonthlyOvertimeReport")]
        [Authorize(Roles = Roles.Admin)]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "GetMonthlyOvertime",
            Summary = "Generate a summary report of overtime hours for all employees",
            Description = "### 📊 Overtime Analytical Report\n\n" +
                          "Aggregates total extra working hours recorded in the `EmployeeExtraAndLateHours` table for the past 30 days. This report is essential for payroll processing and workforce efficiency auditing.\n\n" +
                          "#### **⚙️ Reporting Intelligence:**\n" +
                          "| Logic | Technical Execution |\n" +
                          "| :--- | :--- |\n" +
                          "| **Temporal Scope** | Automatically filters records from `DateTime.Now.AddMonths(-1)` to `Today`. |\n" +
                          "| **Aggregation** | Groups data by `EmployeeId` to provide a single summed `TotalHours` per person. |\n" +
                          "| **Data Sourcing** | Joins the `Users` table to retrieve human-readable names for reporting. |\n\n" +
                          "#### **🛡️ Access Policy:**\n" +
                          "* **Restricted**: This endpoint is strictly reserved for users with the **Admin** role to maintain salary and performance confidentiality.",
            Tags = new[] { "4. Compensation & Leave" }
        )]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(OvertimeReportSuccessExample))]
        [SwaggerResponseExample(StatusCodes.Status500InternalServerError, typeof(OvertimeReportErrorExample))]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetMonthlyOvertimeReport()
        {
            try
            {
                var report = await _unitOfWork.ReportServices.GetMonthlyOvertimeReport();
                return Ok(new
                {
                    Success = true,
                    Data = report
                });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error retrieving monthly overtime report");
                return StatusCode(500, new
                {
                    Success = false,
                    Message = "An unexpected error occurred while retrieving the overtime report."
                });
            }
        }

        #endregion

        #region Get Late Report

        [HttpGet]
        [Route("~/Reports/MonthlyLateReport")]
        [Authorize(Roles = Roles.Admin)]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "GetMonthlyLateness",
            Summary = "Generate a summary report of net late hours for all employees",
            Description = "### 🕒 Lateness Analytical Engine\n\n" +
                          "Calculates accumulated late hours by comparing actual attendance timestamps against assigned shift start times. This report applies specific business thresholds to filter out minor delays.\n\n" +
                          "#### **⚙️ Algorithmic Logic:**\n" +
                          "| Factor | Rule / Value |\n" +
                          "| :--- | :--- |\n" +
                          "| **Late Threshold** | **1 Hour** (Hardcoded in service). Only delays exceeding this are calculated. |\n" +
                          "| **Time Range** | Last 30 days (`AddMonths(-1)` to `Today`). |\n" +
                          "| **Shift Discovery** | Joins `Attendances` with `EmployeeShifts` and `Shifts` to identify the target start time. |\n\n" +
                          "#### **🔬 Calculation Formula:**\n" +
                          "* **Net Late Hours** = `(AttendanceTime - (ShiftStartTime + 1 Hour))`. \n" +
                          "* Records are only summed if they fall within a valid window (from 30 mins before shift up to 24 hours after).\n\n" +
                          "#### **🛡️ Access Policy:**\n" +
                          "* **Admin Only**: Restricted for HR and Management oversight to ensure attendance policy compliance.",
            Tags = new[] { "4. Compensation & Leave" }
        )]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(LateReportSuccessExample))]
        [SwaggerResponseExample(StatusCodes.Status500InternalServerError, typeof(LateReportErrorExample))]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetMonthlyLateReport()
        {
            try
            {
                var report = await _unitOfWork.ReportServices.GetMonthlyLateReport();
                return Ok(new
                {
                    Success = true,
                    Data = report
                });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error retrieving monthly late report");
                return StatusCode(500, new
                {
                    Success = false,
                    Message = "An unexpected error occurred while retrieving the late report."
                });
            }
        }

        #endregion

        #region Employee Attendance And Leave Report

        [HttpGet]
        [Route("~/Reports/GetEmployeeAttendanceAndLeaveReport")]
        [Authorize(Roles = Roles.Admin + "," + Roles.User)]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "GetDetailedDailyAttendance",
            Summary = "Get detailed daily/monthly attendance logs for employees",
            Description = "### 📋 Comprehensive Workforce Log\n\n" +
                          "Generates a multi-layered report that pairs check-ins with check-outs and attaches branch/financial metrics. Supporting both Admin oversight and User self-service.\n\n" +
                          "#### **⚙️ Intelligent Filtering:**\n" +
                          "| Scenario | Result |\n" +
                          "| :--- | :--- |\n" +
                          "| **ReportType = 0 (Daily)** | Filters specifically for the date provided in `DayDate`. |\n" +
                          "| **ReportType = 1 (Monthly)** | Filters by the provided `Month`. Defaults to current month if null. |\n" +
                          "| **Custom Range** | Uses `FromDate` and `ToDate` if no ReportType matches. |\n\n" +
                          "#### **🛡️ Critical Business Rules:**\n" +
                          "* **Shift Pairing**: Logic uses `ShiftId` to ensure attendance and leave are from the same shift instance.\n" +
                          "* **Geo-Aware**: Pulls `BranchName` directly from the employee's assigned headquarters.\n" +
                          "* **Pagination**: Enforced to prevent server timeout on large date ranges.",
            Tags = new[] { "4. Compensation & Leave" }
        )]
        [SwaggerRequestExample(typeof(AttendanceAndLeaveReportDTO), typeof(AttendanceLeaveRequestExample))]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(AttendanceLeaveReportSuccessExample))]
        [SwaggerResponseExample(StatusCodes.Status400BadRequest, typeof(AttendanceLeaveReportBadRequestExample))]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(object), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetEmployeeAttendanceAndLeaveReport([FromQuery]AttendanceAndLeaveReportDTO dto)
        {
            try
            {
                var report = await _unitOfWork.ReportServices.GetAttendanceAndLeaveReport(dto);
                return Ok(new
                {
                    Success = true,
                    Data = report
                });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error retrieving monthly attendance and leave report");
                return StatusCode(500, new
                {
                    Success = false,
                    Message = "An unexpected error occurred while retrieving the attendance and leave report."
                });
            }
        }

        #endregion

        #region Employee Attendance Report

        [HttpGet]
        [Route("~/Reports/AttendanceReport")]
        [Authorize(Roles = Roles.Admin)]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "GetMonthlySummaryReport",
            Summary = "Generate a comprehensive monthly performance and attendance summary",
            Description = "### 📈 Payroll-Ready Monthly Audit\n\n" +
                          "This endpoint acts as the final data aggregator for payroll processing. It calculates the net contribution of each employee by analyzing their entire monthly lifecycle.\n\n" +
                          "#### **⚙️ Intelligence Workflows:**\n" +
                          "| Metric | Logic Applied |\n" +
                          "| :--- | :--- |\n" +
                          "| **Working Hours** | Sophisticated pairing of `Attendance` and `Leave` events. Supports multiple shifts per day. |\n" +
                          "| **Absence/Vacation** | Direct distinct count from `EmployeeAbsents` and `EmployeeVacations` tables. |\n" +
                          "| **Adjustments** | Pulls pre-calculated `Late` and `Overtime` hours for accurate summing. |\n\n" +
                          "#### **🔬 Technical Note on Work Hours:**\n" +
                          "The engine calculates hours by ordering daily events chronologically. For every `Attendance` mark, it seeks the subsequent `Leave` mark to close the shift duration. Unclosed shifts (missing Leave) are not counted in working hours to maintain financial integrity.\n\n" +
                          "#### **🛡️ Authorization:**\n" +
                          "* **Admin Only**: Due to the sensitive nature of salary-related metrics.",
            Tags = new[] { "4. Compensation & Leave" }
        )]
        [SwaggerRequestExample(typeof(ParamDTO), typeof(ReportParamRequestExample))]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(AttendanceReportSuccessExample))]
        [SwaggerResponseExample(StatusCodes.Status400BadRequest, typeof(AttendanceReportBadRequestExample))]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> EmployeeAttendanceReport([FromQuery] ParamDTO dto)
        {
            try
            {
                var report = await _unitOfWork.ReportServices.AttendanceReport(dto);
                return Ok(new
                {
                    Success = true,
                    Data = report
                });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error retrieving employee attendance report");
                return StatusCode(500, new
                {
                    Success = false,
                    Message = "An unexpected error occurred while retrieving the attendance report."
                });
            }
        }

        #endregion

        #region Employee Absence Report
        [HttpGet]
        [Route("~/Reports/AbsenceReport")]
        // [Authorize(Roles = Roles.Admin)] // Typically restricted to Admin
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "GetEmployeeAbsenceLogs",
            Summary = "Retrieve detailed absence history for employees",
            Description = "### 🚫 Absence Tracking & Governance\n\n" +
                          "Fetches a detailed breakdown of employee absences from the `EmployeeAbsents` table. This report groups data by employee to provide a clear timeline of missing hours.\n\n" +
                          "#### **⚙️ Dynamic Date Filtering:**\n" +
                          "| ReportType | Logic |\n" +
                          "| :--- | :--- |\n" +
                          "| **0 (Daily)** | Returns absences specifically for the `DayDate` provided. |\n" +
                          "| **1 (Monthly)** | Returns all absences for a specific `Month`. Supports year detection via `FromDate`. |\n" +
                          "| **Custom Range** | Uses `FromDate` and `ToDate` for multi-day auditing. |\n\n" +
                          "#### **🔬 Technical Highlights:**\n" +
                          "* **Grouping Logic**: Data is aggregated by `EmployeeId` at the database level for performance.\n" +
                          "* **Identity Mapping**: Automatically resolves employee names and emails via the Identity store.\n" +
                          "* **Pagination**: Ordered by `EmployeeId` with configurable `PageSize` to handle large workforce data.",
            Tags = new[] { "4. Compensation & Leave" }
        )]
        [SwaggerRequestExample(typeof(AttendanceAndLeaveReportDTO), typeof(AbsenceRequestExample))]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(AbsenceReportSuccessExample))]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> EmployeeAbsenceReport([FromQuery] AttendanceAndLeaveReportDTO dto)
        {
            try
            {
                var report = await _unitOfWork.ReportServices.GetEmployeeAbsent(dto);
                return Ok(new
                {
                    Success = true,
                    Data = report
                });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error retrieving employee absence report");
                return StatusCode(500, new
                {
                    Success = false,
                    Message = "An unexpected error occurred while retrieving the absence report."
                });
            }
        }

        #endregion

        #region Employee Absence Summary Report

        [HttpGet]
        [Route("~/Reports/AbsenceSummaryReport")]
        [Authorize(Roles = Roles.Admin)]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "GetAbsenceSummary",
            Summary = "Monthly Absence Summary Dashboard",
            Description = "### 📉 Executive Absence Overview\n\n" +
                          "This endpoint provides a high-level summary of absence hours per employee for a selected month. It is optimized for HR dashboards to identify high-risk attendance patterns.\n\n" +
                          "#### **⚙️ Logic & Pagination:**\n" +
                          "* **Aggregation**: Sums all hours from the `EmployeeAbsents` table for the specified month.\n" +
                          "* **Flat Mapping**: The response is flattened in the Controller to provide direct access to `EmployeeName` and `TotalHours`.\n" +
                          "* **Data Sampling**: The `OtherData` field returns a sample entry of the first absence found in the target period.",
            Tags = new[] { "4. Compensation & Leave" }
        )]
        [SwaggerRequestExample(typeof(ParamDTO), typeof(ReportParamRequestExample))]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(AbsenceSummarySuccessExample))]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> EmployeeAbsenceSummaryReport([FromQuery] ParamDTO dto)
        {
            try
            {
                var report = await _unitOfWork.ReportServices.AbsenceReport(dto);
                var result = report.Select(x => new
                {
                    x.BasicInformation.EmployeeId,
                    x.BasicInformation.EmployeeName,
                    x.BasicInformation.TotalHours,
                    x.OtherData
                }).ToList();

                return Ok(new
                {
                    Success = true,
                    Data = result
                });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error retrieving employee absence summary report");
                return StatusCode(500, new
                {
                    Success = false,
                    Message = "An unexpected error occurred while retrieving the absence summary report."
                });
            }
        }

        #endregion
    }
}
