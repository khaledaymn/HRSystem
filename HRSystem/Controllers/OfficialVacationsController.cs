using HRSystem.DTO.OfficialVacationDTOs;
using HRSystem.Helper;
using HRSystem.Services.OfficialVacationServices;
using HRSystem.Swagger.OfficialVacationsExamples.Requests;
using HRSystem.Swagger.OfficialVacationsExamples.Responses.Error;
using HRSystem.Swagger.OfficialVacationsExamples.Responses.Success;
using HRSystem.UnitOfWork;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class OfficialVacationsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<OfficialVacationsController> _logger;
        public OfficialVacationsController(ILogger<OfficialVacationsController> logger, IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        #region Add Official Vacation
        [HttpPost]
        [Route("~/OfficialVacations/Create")]
        [Authorize(Roles = Roles.Admin)]
        [Consumes("application/json")]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "PostOfficialVacation",
            Summary = "Register a new public holiday in the corporate calendar",
            Description = "### 🗓️ Corporate Calendar Governance\n\n" +
                        "Adds a new fixed holiday to the system. These dates are automatically excluded from absence calculations and considered paid non-working days for all employees.\n\n" +
                        "#### **⚙️ Validation Logic:**\n" +
                        "| Phase | Action | Purpose |\n" +
                        "| :--- | :--- | :--- |\n" +
                        "| **Format Check** | `DateTime.TryParse` | Validates that the `VacationDay` string is a legitimate calendar date. |\n" +
                        "| **Persistence** | Unit of Work Sync | Commits the record via Generic Repository to the `OfficialVacations` table. |\n" +
                        "| **Formatting** | Date Normalization | The response returns the date in `yyyy/MM/dd` format for frontend consistency. |\n\n" +
                        "#### **⚠️ Admin Note:**\n" +
                        "Ensure the date provided does not conflict with existing records. This action requires **Admin** privileges.",
            Tags = new[] { "4. Compensation & Leave" }
        )]
        [SwaggerRequestExample(typeof(CreateOfficialVacationDTO), typeof(CreateVacationRequestExample))]
        [SwaggerResponseExample(StatusCodes.Status201Created, typeof(CreateVacationSuccessExample))]
        [ProducesResponseType(typeof(object), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(object), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> AddOfficialVacationAsync([FromBody] CreateOfficialVacationDTO vacation)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for creating official vacation: {Errors}",
                    string.Join("; ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));
                return BadRequest(new
                {
                    Success = false,
                    Message = "Invalid data provided.",
                    Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                });
            }


            try
            {
                var createdVacation = await _unitOfWork.OfficialVacationServices.AddOfficialVacationAsync(vacation);

                _logger.LogInformation("Successfully created official vacation with ID: {VacationId}", createdVacation.Id);
                return Created(
                    "",
                    new
                    {
                        Success = true,
                        Message = "Official vacation added successfully.",
                        Data = createdVacation
                    });
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning("Invalid data for creating official vacation: {Message}", ex.Message);
                return BadRequest(new { Success = false, Message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create official vacation with name: {VacationName}. Error: {Message}", vacation?.VacationName, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Success = false,
                    Message = "An error occurred while adding the official vacation.",
                    Error = ex.Message 
                });
            }
        }

        #endregion

        #region Get All Official Vacations

        [HttpGet]
        [Route("~/OfficialVacations/GetAll")]
        [Authorize(Roles = Roles.Admin)]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "GetAllVacations",
            Summary = "Retrieve all programmed official holidays",
            Description = "### 📅 Public Holiday Directory\n\n" +
                        "Fetches the complete list of non-working days defined by the organization. These dates impact attendance calculations and payroll cycles.\n\n" +
                        "#### **⚙️ Technical Workflow:**\n" +
                        "| Step | Logic |\n" +
                        "| :--- | :--- |\n" +
                        "| **Data Retrieval** | Uses Generic Repository to fetch all records from `OfficialVacations` table. |\n" +
                        "| **DTO Mapping** | Converts `DateTime` objects to `yyyy/MM/dd` strings for standardized JSON output. |\n" +
                        "| **Validation** | If the list is empty, a `404 Not Found` response is triggered to inform the UI. |\n\n" +
                        "#### **🛡️ Security:**\n" +
                        "* **Admin Only**: Restricted to Administrative roles to ensure calendar integrity.",
            Tags = new[] { "4. Compensation & Leave" }
        )]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(GetAllVacationsSuccessExample))]
        [SwaggerResponseExample(StatusCodes.Status404NotFound, typeof(VacationsNotFoundErrorExample))]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllOfficialVacation()
        {
            _logger.LogInformation("Received request to retrieve all official vacations.");

            try
            {
                var vacations = await _unitOfWork.OfficialVacationServices.GetAllOfficialVacationsAsync();

                if (vacations == null || !vacations.Any())
                {
                    _logger.LogInformation("No official vacations available.");
                    return NotFound("No official vacations found in the database."); 
                }

                _logger.LogInformation("Successfully retrieved {VacationCount} official vacations.", vacations.Count());
                return Ok(new
                {
                    Success = true,
                    Message = "Official vacations retrieved successfully.",
                    Data = vacations
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve official vacations. Error: {Message}", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Success = false,
                    Message = "An error occurred while retrieving official vacations.",
                    Error = ex.Message 
                });
            }
        }

        #endregion

        #region Get Official Vacation By Id

        [HttpGet]
        [Route("~/OfficialVacations/GetById/{id}")]
        [Authorize(Roles = Roles.Admin)]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "GetVacationById",
            Summary = "Retrieve a specific public holiday by its unique ID",
            Description = "### 🔍 Single Holiday Lookup\n\n" +
                        "Fetches detailed information about a registered official vacation. This is typically used before editing a record to ensure the correct data is populated.\n\n" +
                        "#### **⚙️ Retrieval Logic:**\n" +
                        "| Logic | Execution |\n" +
                        "| :--- | :--- |\n" +
                        "| **Input Validation** | Rejects any ID <= 0 with an ArgumentException to prevent unnecessary database hits. |\n" +
                        "| **Data Sync** | Direct lookup via `GenericRepository.GetById`. |\n" +
                        "| **Result Handling** | Returns a structured JSON response if found; otherwise, triggers a standard 404 response. |\n\n" +
                        "#### **🛡️ Constraints:**\n" +
                        "* **Security**: Accessible only to **Admin** users.\n" +
                        "* **Format**: The date is strictly returned as a `yyyy/MM/dd` string.",
            Tags = new[] { "4. Compensation & Leave" }
        )]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(GetVacationByIdSuccessExample))]
        [SwaggerResponseExample(StatusCodes.Status404NotFound, typeof(VacationNotFoundErrorExample))]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetOfficialVacationByIdAsync(int id)
        {
            try
            {
                var vacation = await _unitOfWork.OfficialVacationServices.GetOfficialVacationByIdAsync(id);

                if (vacation == null)
                {
                    _logger.LogWarning("Official vacation with ID {VacationId} not found.", id);
                    return NotFound(new { Success = false, Message = $"No official vacation found with ID {id}." });
                }

                _logger.LogInformation("Successfully retrieved official vacation with ID: {VacationId}", id);
                return Ok(new
                {
                    Success = true,
                    Message = "Official vacation retrieved successfully.",
                    Data = vacation
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve official vacation with ID: {VacationId}. Error: {Message}", id, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Success = false,
                    Message = "An error occurred while retrieving the official vacation.",
                    Error = ex.Message 
                });
            }
        }


        #endregion

        #region Update Official Vacation

        [HttpPut]
        [Route("~/OfficialVacations/Edit")]
        [Authorize(Roles = Roles.Admin)]
        [Consumes("application/json")]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "PutOfficialVacation",
            Summary = "Modify an existing official holiday record",
            Description = "### 🔄 Record Synchronization\n\n" +
                        "Updates the metadata of a public holiday. This endpoint is crucial for adjusting floating holidays (like lunar-based Eids) or fixing clerical errors.\n\n" +
                        "#### **⚙️ Update Intelligence:**\n" +
                        "| Logic | Technical Rule |\n" +
                        "| :--- | :--- |\n" +
                        "| **Null Safety** | Rejects null models or IDs <= 0 before database context execution. |\n" +
                        "| **Persistence Check** | Verifies existence using `GenericRepository`. Throws `KeyNotFoundException` if the record is missing. |\n" +
                        "| **Parsing** | Enforces `DateTime.TryParse` to ensure the new date is logically valid. |\n" +
                        "| **Partial Update** | Only fields provided with non-null values will be updated in the database. |\n\n" +
                        "#### **⚠️ Impact Note:**\n" +
                        "Updating a vacation date may trigger re-calculations in attendance reports for employees assigned to work during the newly defined holiday period.",
            Tags = new[] { "4. Compensation & Leave" }
        )]
        [SwaggerRequestExample(typeof(OfficialVacationDTO), typeof(UpdateVacationRequestExample))]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(UpdateVacationSuccessExample))]
        [SwaggerResponseExample(StatusCodes.Status400BadRequest, typeof(VacationUpdateBadRequestExample))]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateOfficialVacationAsync(OfficialVacationDTO vacation)
        {
            try
            {
                var updatedVacation = await _unitOfWork.OfficialVacationServices.UpdateOfficialVacationAsync(vacation);

                _logger.LogInformation("Successfully updated official vacation with ID: {VacationId}", vacation.Id);
                return Ok(new
                {
                    Success = true,
                    Message = "Official vacation updated successfully.",
                    Data = updatedVacation
                });
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning("Official vacation with ID {VacationId} not found.", vacation.Id);
                return NotFound(new { Success = false, Message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update official vacation with ID: {VacationId}. Error: {Message}", vacation.Id, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Success = false,
                    Message = "An error occurred while updating the official vacation.",
                    Error = ex.Message
                });
            }
        }

        #endregion

        #region Delete Official Vacation

        [HttpDelete]
        [Route("~/OfficialVacations/Delete/{id}")]
        [Authorize(Roles = Roles.Admin)]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "TerminateOfficialVacation",
            Summary = "Permanently remove an official holiday from the system",
            Description = "### 🗑️ Calendar Record Purge\n\n" +
                          "Deletes a specific holiday record. This action is critical and will immediately impact the Attendance Engine's holiday validation logic for the affected date.\n\n" +
                          "#### **⚙️ Deletion Workflow:**\n" +
                          "| Stage | Action | Logic |\n" +
                          "| :--- | :--- | :--- |\n" +
                          "| **1. Param Check** | ID Validation | Rejects IDs <= 0 via `ArgumentException`. |\n" +
                          "| **2. Existence Check** | Record Lookup | Queries the database to ensure the holiday exists before attempting `Delete`. |\n" +
                          "| **3. Execution** | Hard Delete | Removes the record and commits changes via `UnitOfWork.Save()`. |\n\n" +
                          "#### **⚠️ Critical Impact:**\n" +
                          "* **Attendance Re-calculation**: Days previously marked as holidays will revert to normal working days, potentially marking employees as 'Absent' if they don't check in.\n" +
                          "* **Authorization**: Strictly limited to **Admin**.",
            Tags = new[] { "4. Compensation & Leave" }
        )]
        [SwaggerResponse(StatusCodes.Status204NoContent, "Official vacation deleted successfully (No body returned).")]
        [SwaggerResponseExample(StatusCodes.Status404NotFound, typeof(VacationDeleteNotFoundErrorExample))]
        [SwaggerResponseExample(StatusCodes.Status500InternalServerError, typeof(VacationDeleteBadRequestExample))]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(object), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteOfficialVacationAsync(int id)
        {
            try
            {
                var result = await _unitOfWork.OfficialVacationServices.DeleteOfficialVacationAsync(id);

                if (!result)
                {
                    _logger.LogWarning("Official vacation with ID {VacationId} not found.", id);
                    return NotFound(new { Success = false, Message = $"No official vacation found with ID {id}." });
                }

                _logger.LogInformation("Successfully deleted official vacation with ID: {VacationId}", id);
                return NoContent(); 
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete official vacation with ID: {VacationId}. Error: {Message}", id, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Success = false,
                    Message = "An error occurred while deleting the official vacation.",
                    Error = ex.Message
                });
            }
        }


        #endregion

        #region Check Official Vacation

        [HttpGet]
        [Route("official-vacations/check")]
        [Authorize(Roles = Roles.Admin)]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "VerifyHolidayStatus",
            Summary = "Check if a specific date is a non-working day",
            Description = "### 📅 Holiday Verification Engine\n\n" +
                        "Determines the operational status of any given date by cross-referencing global system rules and the corporate holiday registry.\n\n" +
                        "#### **⚙️ Verification Logic (Priority Order):**\n" +
                        "1. **Static Rule**: Automatically confirms any **Friday** as an official vacation.\n" +
                        "2. **Dynamic Rule**: Queries the `OfficialVacations` table for matches on the provided date.\n\n" +
                        "#### **🔬 Use Cases:**\n" +
                        "* **Payroll Pre-check**: Verify if an employee's absence on a certain day should be penalized.\n" +
                        "* **Shift Planning**: Ensure no mandatory shifts are assigned on holidays unless required.\n\n" +
                        "#### **⚠️ Technical Note:**\n" +
                        "The endpoint expects an ISO 8601 date format. Providing a default or empty date string will trigger a validation error.",
            Tags = new[] { "4. Compensation & Leave" }
        )]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(CheckVacationSuccessExample))]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> IsOfficialVacationAsync([FromQuery] DateTime date)
        {
            try
            {
                var isVacation = await _unitOfWork.OfficialVacationServices.IsOfficialVacationAsync(date);

                _logger.LogInformation("Successfully checked {Date}: {Status} an official vacation.",
                    date.ToString("yyyy-MM-dd"), isVacation ? "confirmed as" : "not");
                return Ok(new
                {
                    Success = true,
                    Message = $"Date {date:yyyy-MM-dd} is {(isVacation ? "" : "not ")}an official vacation.",
                    Data = new { Date = date.ToString("yyyy-MM-dd"), IsVacation = isVacation }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to check if {Date} is an official vacation. Error: {Message}",
                    date.ToString("yyyy-MM-dd"), ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Success = false,
                    Message = "An error occurred while checking the official vacation.",
                    Error = ex.Message
                });
            }
        }


        #endregion

    }
}
