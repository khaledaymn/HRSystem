using HRSystem.DTO.ShiftDTOs;
using HRSystem.Helper;
using HRSystem.Services.ShiftServices;
using HRSystem.Swagger.ShiftsExamples.Requests;
using HRSystem.Swagger.ShiftsExamples.Responses.Error;
using HRSystem.Swagger.ShiftsExamples.Responses.Success;
using HRSystem.UnitOfWork;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Swashbuckle.AspNetCore.Filters;
using System.Threading.Tasks;

namespace HRSystem.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ShiftsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public ShiftsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        #region Create Shift

        [HttpPost]
        [Route("~/Shifts/Create")]
        [Authorize(Roles = Roles.Admin)]
        [Consumes("application/json")]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "PostShift",
            Summary = "Create and assign a new work shift",
            Description = "### 📅 Workforce Scheduling Engine\n\n" +
                  "Creates a master shift record and immediately links it to a specific employee. This operation is wrapped in a **Database Transaction** to ensure both records are created successfully or none at all.\n\n" +
                  "#### **⚠️ Error Scenarios & Business Rules:**\n" +
                  "| Status Code | Scenario | Reason |\n" +
                  "| :--- | :--- | :--- |\n" +
                  "| **201 Created** | **Success** | Shift created and assigned to employee successfully. |\n" +
                  "| **404 Not Found** | **Employee Missing** | The provided `EmployeeId` does not exist in the database. |\n" +
                  "| **400 Bad Request** | **Invalid Duration** | Shift duration cannot be zero or exceed 24 hours. |\n" +
                  "| **400 Bad Request** | **Format Mismatch** | Time string does not match the required `h:mm` format. |\n\n" +
                  "#### **⚙️ Scheduling Intelligence:**\n" +
                  "| Logic | Description |\n" +
                  "| :--- | :--- | \n" +
                  "| **Transaction Scope** | Uses `IDbContextTransaction` to maintain ACID compliance during multi-table inserts. |\n" +
                  "| **Overnight Detection** | Automatically detects if the `EndTime` is less than `StartTime` and calculates the 24-hour duration correctly. |\n" +
                  "| **Format Validation** | Strictly enforces the `h:mm` format (e.g., 8:30 or 20:45) using `TimeSpan.TryParseExact`. |\n\n" +
                  "#### **📋 Operational Requirements:**\n" +
                  "* **Authorization**: Requires a valid JWT Token with `Admin` role privileges.\n" +
                  "* **Concurrency**: Transaction ensures that no orphaned shift records are created if the assignment fails.", 
            Tags = new[] { "3. Precision Attendance Engine" }
        )]
        [SwaggerRequestExample(typeof(AddShiftDTO), typeof(CreateShiftRequestExample))]
        [SwaggerResponseExample(StatusCodes.Status201Created, typeof(CreateShiftSuccessExample))]
        [SwaggerResponseExample(StatusCodes.Status400BadRequest, typeof(ShiftFormatErrorExample))]
        [SwaggerResponseExample(StatusCodes.Status400BadRequest, typeof(ShiftDurationErrorExample))]
        [SwaggerResponseExample(StatusCodes.Status404NotFound, typeof(ShiftEmployeeNotFoundErrorExample))]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(AddShiftDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(object), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateShift([FromBody] AddShiftDTO shiftDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _unitOfWork.ShiftServices.CreateShiftAsync(shiftDto);
            if (!result)
            {
                return BadRequest("Failed to create shift. Please check the provided data.");
            }

            return CreatedAtAction(nameof(GetShiftsByEmployeeId), new { employeeId = shiftDto.EmployeeId }, shiftDto);
        }

        #endregion

        #region Update Shift

        [HttpPut]
        [Route("~/Shifts/Update")]
        [Authorize(Roles = Roles.Admin)]
        [Consumes("application/json")]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "PutShift",
            Summary = "Modify existing shift parameters",
            Description = "### 🔄 Shift Synchronization & Validation\n\n" +
                        "Updates the timing constraints for an existing shift record. The engine performs real-time duration recalculation to prevent illogical scheduling.\n\n" +
                        "#### **⚙️ Update Intelligence:**\n" +
                        "| Logic Point | Description |\n" +
                        "| :--- | :--- |\n" +
                        "| **Partial Updates** | If `StartTime` or `EndTime` is null, the system retains the existing database value. |\n" +
                        "| **Duration Guard** | After merging new values, the system validates that the shift is between **1 minute and 24 hours**. |\n" +
                        "| **Format Rigidity** | Time strings must strictly adhere to the `h:mm` 24-hour protocol. |\n\n" +
                        "#### **⚠️ Error Handling Matrix:**\n" +
                        "* **404 Not Found**: Returned if the `Id` does not match any existing master shift.\n" +
                        "* **400 Bad Request**: Triggered by invalid time formats or if the resulting duration is zero/negative.",
            Tags = new[] { "3. Precision Attendance Engine" }
        )]
        [SwaggerRequestExample(typeof(ShiftDTO), typeof(UpdateShiftRequestExample))]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(UpdateShiftSuccessExample))]
        [SwaggerResponseExample(StatusCodes.Status404NotFound, typeof(ShiftUpdateNotFoundErrorExample))]
        [SwaggerResponseExample(StatusCodes.Status400BadRequest, typeof(ShiftDurationErrorExample))]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateShift([FromBody] ShiftDTO shiftDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _unitOfWork.ShiftServices.UpdateShiftAsync(shiftDto);
            if (!result)
            {
                return NotFound($"Shift not found or update failed.");
            }

            return Ok("Shift updated successfully.");
        }

        #endregion

        #region Delete Shift

        [HttpDelete]
        [Route("~/Shifts/Delete")]
        [Authorize(Roles = Roles.Admin)]
        [Consumes("application/json")]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "DeleteShift",
            Summary = "Remove shift assignment and master record",
            Description = "### 🗑️ Atomic Shift Deletion\n\n" +
                        "Permanently removes a work shift and its association with an employee. This is a critical administrative action protected by database transactions.\n\n" +
                        "#### **⚙️ Deletion Workflow:**\n" +
                        "| Step | Logic | Impact |\n" +
                        "| :--- | :--- | :--- |\n" +
                        "| **1. Verification** | Validates existence of both `Shift` and `EmployeeShift` records. | Prevents partial or incorrect deletions. |\n" +
                        "| **2. Transaction** | Initiates `BeginTransactionAsync`. | Ensures database consistency. |\n" +
                        "| **3. Cascaded Delete** | Removes records from `Shifts` and `EmployeeShifts` tables. | Cleans up master and junction data. |\n\n" +
                        "#### **🔐 Security & Constraints:**\n" +
                        "* **Admin Privileges**: Only users with the `Admin` role can invoke this destructive operation.\n" +
                        "* **Audit Alert**: Failed deletion attempts are logged with detailed warnings in the system telemetry.",
            Tags = new[] { "3. Precision Attendance Engine" }
        )]
        [SwaggerRequestExample(typeof(DeleteShiftDTO), typeof(DeleteShiftRequestExample))]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(DeleteShiftSuccessExample))]
        [SwaggerResponseExample(StatusCodes.Status404NotFound, typeof(DeleteShiftNotFoundErrorExample))]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteShift([FromBody] DeleteShiftDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _unitOfWork.ShiftServices.DeleteShiftAsync(dto);
            if (!result)
            {
                return NotFound($"Shift with ID {dto.ShiftId} for EmployeeId {dto.EmployeeId} not found or deletion failed.");
            }

            return Ok("Shift deleted successfully.");
        }

        #endregion

        #region Get Shifts by EmployeeId

        [HttpGet]
        [Route("~/Shifts/GetByEmployeeId/{employeeId}")]
        [Authorize(Roles = $"{Roles.Admin},{Roles.User}")]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "GetShiftsByEmployee",
            Summary = "Retrieve assigned shifts for a specific employee",
            Description = "### 📅 Work Schedule Retrieval\n\n" +
                          "Fetches all active shift assignments associated with an employee. This endpoint is used to populate calendar views or shift-selection lists in the mobile application.\n\n" +
                          "#### **⚙️ Data Formatting Logic:**\n" +
                          "| Field | Transformation | Format |\n" +
                          "| :--- | :--- | :--- |\n" +
                          "| **StartTime** | Strips Date, keeps 24h Time | `H:mm` (e.g. 9:00) |\n" +
                          "| **EndTime** | Strips Date, keeps 24h Time | `H:mm` (e.g. 17:30) |\n\n" +
                          "#### **🔐 Access Levels:**\n" +
                          "* **Employees**: Can query their own schedule to verify attendance windows.\n" +
                          "* **Administrators**: Use this to audit and manage workforce distribution.",
            Tags = new[] { "3. Precision Attendance Engine" }
        )]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(GetShiftsSuccessExample))]
        [SwaggerResponseExample(StatusCodes.Status404NotFound, typeof(GetShiftsNotFoundErrorExample))]
        [ProducesResponseType(typeof(List<ShiftDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetShiftsByEmployeeId(string employeeId)
        {
            if (string.IsNullOrEmpty(employeeId))
            {
                return BadRequest("EmployeeId cannot be empty.");
            }

            var shifts = await _unitOfWork.ShiftServices.GetByEmployeeId(employeeId);
            if (shifts == null || !shifts.Any())
            {
                return NotFound($"No shifts found for EmployeeId {employeeId}.");
            }

            return Ok(shifts);
        }
        #endregion

        #region Get Shift by Id

        [HttpGet]
        [Route("~/Shifts/GetById/{id}")]
        [Authorize(Roles = Roles.Admin)]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "GetShiftDetails",
            Summary = "Fetch detailed information for a specific shift",
            Description = "### 🔍 Individual Shift Inspection\n\n" +
                          "Retrieves the comprehensive details of a single work shift by its unique database identifier. This includes the localized time formatting and the associated employee's identity GUID.\n\n" +
                          "#### **⚙️ Retrieval Intelligence:**\n" +
                          "| Process | Description |\n" +
                          "| :--- | :--- |\n" +
                          "| **Validation** | Rejects any ID less than or equal to zero before querying the DB. |\n" +
                          "| **Relational Mapping** | Automatically scans the `EmployeeShifts` junction table to identify the linked employee. |\n" +
                          "| **Time Localization** | Converts the internal `DateTime` storage into a clean `H:mm` string format using `InvariantCulture`. |\n\n" +
                          "#### **⚠️ Operational Notes:**\n" +
                          "* **Admin Only**: This endpoint is restricted to administrative auditing.\n" +
                          "* **Data Integrity**: If a shift exists but is not yet assigned to an employee, the `EmployeeId` field will return an empty string.",
            Tags = new[] { "3. Precision Attendance Engine" }
        )]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(GetShiftByIdSuccessExample))]
        [SwaggerResponseExample(StatusCodes.Status404NotFound, typeof(ShiftIdNotFoundErrorExample))]
        [ProducesResponseType(typeof(ShiftDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(object), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetShiftById(int id)
        {
            
            var shift = await _unitOfWork.ShiftServices.GetShiftByIdAsync(id);
            if (shift == null)
            {
                return NotFound($"Shift with ID {id} not found.");
            }
            return Ok(shift);
        }

        #endregion
    }
}