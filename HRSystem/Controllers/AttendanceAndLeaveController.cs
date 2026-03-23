using HRSystem.DTO.AttendanceAndLeaveDTOs;
using HRSystem.DTO.AttendanceDTOs;
using HRSystem.Helper;
using HRSystem.Swagger.AttendanceAndLeaveExamples.Requests;
using HRSystem.Swagger.AttendanceAndLeaveExamples.Requests.HRSystem.SwaggerExamples.Attendance;
using HRSystem.Swagger.AttendanceAndLeaveExamples.Responses.Error;
using HRSystem.Swagger.AttendanceAndLeaveExamples.Responses.Success;
using HRSystem.UnitOfWork;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Swashbuckle.AspNetCore.Filters;

namespace HR_System_API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class AttendanceAndLeaveController : ControllerBase
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<AttendanceAndLeaveController> logger;
        public AttendanceAndLeaveController(ILogger<AttendanceAndLeaveController> logger, IUnitOfWork unitOfWork)
        {
            this.logger = logger;
            _unitOfWork = unitOfWork;
        }

        #region Take Attendance

        [HttpPost]
        [Route("~/Attendance/TakeAttendance")]
        [Authorize(Roles = Roles.User)]
        [Consumes("application/json")]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "PostAttendance",
            Summary = "Submit employee check-in with GPS verification",
            Description = "### 📍 Precision Attendance Engine\n\n" +
                        "This endpoint validates and records employee attendance using a multi-layered verification process. It ensures the employee is physically present and checking in within their assigned shift window.\n\n" +
                        "#### **⚙️ Verification Pipeline:**\n" +
                        "| Layer | Validation Logic |\n" +
                        "| :--- | :--- |\n" +
                        "| **Geo-Fencing** | Calculates the distance between the employee's coordinates and the branch center point. Must be within the branch `Radius`. |\n" +
                        "| **Shift Matching** | Identifies the correct shift (including overnight support). Allows check-in **30 mins before** start and up to **1 hour before** end. |\n" +
                        "| **Lateness Calculation** | Automatically triggers a 'Late' record if the check-in is more than **15 mins** after the shift start. |\n" +
                        "| **Duplicate Prevention** | Prevents multiple check-ins for the same shift instance. |\n\n" +
                        "#### **🕒 Time Handling:**\n" +
                        "* **Overnight Support**: Seamlessly handles shifts that cross the midnight boundary.\n" +
                        "* **Immutable Records**: Once a successful check-in is logged, it cannot be modified by the user.",
            Tags = new[] { "3. Precision Attendance Engine" }
        )]
        [SwaggerRequestExample(typeof(AttendanceDTO), typeof(AttendanceRequestExample))]
        [SwaggerResponseExample(StatusCodes.Status201Created, typeof(AttendanceSuccessExample))]
        [SwaggerResponseExample(StatusCodes.Status422UnprocessableEntity, typeof(AttendanceShiftErrorExample))]
        [SwaggerResponseExample(StatusCodes.Status400BadRequest, typeof(AttendanceLocationErrorExample))]
        [ProducesResponseType(typeof(string), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(object), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddAttendance([FromBody] AttendanceDTO attendanceDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                logger.LogWarning("Invalid model state for attendance request. EmployeeId: {EmployeeId}, Errors: {Errors}", attendanceDto?.EmployeeId, string.Join("; ", errors));
                return BadRequest(new { Success = false, Message = "Invalid input data.", Errors = errors });
            }

            try
            {
                var result = await _unitOfWork.AttendanceAndLeaveServices.AddAttendance(attendanceDto);
                logger.LogInformation("Successfully recorded attendance for EmployeeId: {EmployeeId}, UserId", attendanceDto.EmployeeId);
                return Created("","Attendance recorded successfully." );
            }
            catch (ArgumentNullException ex)
            {
                logger.LogWarning("Null attendance data provided. EmployeeId: {EmployeeId}, Error: {Error}", attendanceDto?.EmployeeId, ex.Message);
                return BadRequest(new { Success = false, Message = "Attendance data is required." });
            }
            catch (FormatException ex)
            {
                logger.LogWarning("Invalid time format for attendance. EmployeeId: {EmployeeId}, Error: {Error}", attendanceDto?.EmployeeId, ex.Message);
                return BadRequest(new { Success = false, Message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                logger.LogWarning("Failed to record attendance. EmployeeId: {EmployeeId}, Error: {Error}", attendanceDto?.EmployeeId, ex.Message);
                return UnprocessableEntity(new { Success = false, Message = ex.Message });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Unexpected error while processing attendance for EmployeeId: {EmployeeId}", attendanceDto?.EmployeeId);
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        #endregion


        #region Take Leave

        [HttpPost]
        [Route("~/Attendance/TakeLeave")]
        [Authorize(Roles = Roles.User)]
        [Consumes("application/json")]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "PostLeave",
            Summary = "Record employee check-out and finalize shift",
            Description = "### 🏁 Shift Termination & Overtime Engine\n\n" +
                          "This endpoint finalizes the working session for an employee. It performs a reverse-lookup to match the check-out time with the previously recorded check-in.\n\n" +
                          "#### **⚙️ Business Rules & Workflow:**\n" +
                          "| Rule | Validation Logic |\n" +
                          "| :--- | :--- |\n" +
                          "| **Attendance Check** | **Strict Dependency**: User cannot record a leave unless a matching `Attendance` record exists for the current shift. |\n" +
                          "| **Location Tracking** | Verifies the employee is still within the branch's GPS `Radius` during check-out. |\n" +
                          "| **Shift Alignment** | Handles complex transitions, including **Overnight Shifts** and matching with the `NextShift` window. |\n" +
                          "| **Overtime Processing** | Automatically triggers the `RecordOvertimeForDay` logic to calculate extra hours based on `GeneralSettings`. |\n\n" +
                          "#### **⚠️ Operational Constraints:**\n" +
                          "* **Duplicate Leave**: Prevents recording multiple leave entries for the same shift instance.\n" +
                          "* **Time Range**: Leave must be recorded between the shift end time and the start of the next assigned shift.",
            Tags = new[] { "3. Precision Attendance Engine" }
        )]
        [SwaggerRequestExample(typeof(LeaveDTO), typeof(LeaveRequestExample))]
        [SwaggerResponseExample(StatusCodes.Status201Created, typeof(LeaveSuccessExample))]
        [SwaggerResponseExample(StatusCodes.Status400BadRequest, typeof(AttendanceLocationErrorExample))]
        [SwaggerResponseExample(StatusCodes.Status422UnprocessableEntity, typeof(LeaveNoAttendanceErrorExample))]
        [ProducesResponseType(typeof(object), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(object), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddLeave([FromBody] LeaveDTO leaveDto)
        {
            //_unitOfWork.ShiftAnalysisService.AnalyzePreviousShiftForEmployees(new DateTime(2025, 3, 24, 10, 00, 0));
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                logger.LogWarning("Invalid model state for leave request. EmployeeId: {EmployeeId}, Errors: {Errors}", leaveDto?.EmployeeId, string.Join("; ", errors));
                return BadRequest(new { Success = false, Message = "Invalid input data.", Errors = errors });
            }

            try
            {
                var result = await _unitOfWork.AttendanceAndLeaveServices.AddLeave(leaveDto);
                logger.LogInformation("Successfully recorded leave for EmployeeId: {EmployeeId}", leaveDto.EmployeeId);
                return Created("", new { Success = true, EmployeeId = leaveDto.EmployeeId, Message = "Leave recorded successfully." });
            }
            catch (ArgumentNullException ex)
            {
                logger.LogWarning("Null leave data provided. EmployeeId: {EmployeeId}, Error: {Error}", leaveDto?.EmployeeId, ex.Message);
                return BadRequest(new { Success = false, Message = "Leave data is required." });
            }
            catch (FormatException ex)
            {
                logger.LogWarning("Invalid time format for leave. EmployeeId: {EmployeeId}, Error: {Error}", leaveDto?.EmployeeId, ex.Message);
                return BadRequest(new { Success = false, Message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                logger.LogWarning("Failed to record leave. EmployeeId: {EmployeeId}, Error: {Error}", leaveDto?.EmployeeId, ex.Message);
                return UnprocessableEntity(new { Success = false, Message = ex.Message });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Unexpected error while processing leave for EmployeeId: {EmployeeId}", leaveDto?.EmployeeId);
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        #endregion


        #region Take Leave By Admin
        [HttpPost]
        [Route("~/Attendance/TakeLeaveByAdmin")]
        [Authorize(Roles = Roles.Admin)]
        [Consumes("application/json")]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "PostLeaveByAdmin",
            Summary = "Administrative check-out override",
            Description = "### 🛡️ Authorized Attendance Correction\n\n" +
                        "This endpoint allows administrators to manually record a check-out (leave) for an employee. It is primarily used for compliance corrections or when an employee is unable to check out via the mobile app.\n\n" +
                        "#### **⚙️ Automated Simulation Logic:**\n" +
                        "Unlike standard check-outs, this process auto-populates critical data to ensure a valid record:\n" +
                        "| Data Point | Source of Simulation |\n" +
                        "| :--- | :--- |\n" +
                        "| **Geofencing** | Automatically uses the **Branch's Latitude/Longitude** coordinates to ensure the record passes location audits. |\n" +
                        "| **Timestamp** | Combines the provided `LeaveDate` with the assigned **Shift End Time** from the database. |\n" +
                        "| **Validation** | Verifies the employee-shift relationship before persistence. |\n\n" +
                        "#### **⚠️ Security & Audit:**\n" +
                        "* **Admin Only**: Strictly restricted to users with the `Admin` role.\n" +
                        "* **Audit Trail**: This operation is logged as an administrative action for transparency.",
            Tags = new[] { "3. Precision Attendance Engine" }
        )]
        [SwaggerRequestExample(typeof(LeaveByAdminDTO), typeof(LeaveByAdminRequestExample))]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(LeaveByAdminSuccessExample))]
        [SwaggerResponseExample(StatusCodes.Status400BadRequest, typeof(LeaveAdminValidationErrorExample))]
        [SwaggerResponseExample(StatusCodes.Status422UnprocessableEntity, typeof(LeaveAdminInvalidEmployeeErrorExample))]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(object), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddLeaveByAdmin([FromBody] LeaveByAdminDTO leaveDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                logger.LogWarning("Invalid model state for leave request. EmployeeId: {EmployeeId}, Errors: {Errors}", leaveDto?.EmployeeId, string.Join("; ", errors));
                return BadRequest(new { Success = false, Message = "Invalid input data.", Errors = errors });
            }
            try
            {
                var result = await _unitOfWork.AttendanceAndLeaveServices.AddLeaveByAdmin(leaveDto);
                logger.LogInformation("Successfully recorded leave for EmployeeId: {EmployeeId}", leaveDto.EmployeeId);
                return Ok("Leave recorded successfull");
            }
            catch (ArgumentNullException ex)
            {
                logger.LogWarning("Null leave data provided. EmployeeId: {EmployeeId}, Error: {Error}", leaveDto?.EmployeeId, ex.Message);
                return BadRequest(new { Success = false, Message = "Leave data is required." });
            }
            catch (FormatException ex)
            {
                logger.LogWarning("Invalid time format for leave. EmployeeId: {EmployeeId}, Error: {Error}", leaveDto?.EmployeeId, ex.Message);
                return BadRequest(new { Success = false, Message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                logger.LogWarning("Failed to record leave. EmployeeId: {EmployeeId}, Error: {Error}", leaveDto?.EmployeeId, ex.Message);
                return UnprocessableEntity(new { Success = false, Message = ex.Message });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Unexpected error while processing leave for EmployeeId: {EmployeeId}", leaveDto?.EmployeeId);
                return StatusCode(500, new { Success = false, Message = "An unexpected error occurred. Please try again later." });
            }
        }

        #endregion

    }
}

