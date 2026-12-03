using HRSystem.DTO.GeneralSettingsDTOs;
using HRSystem.Helper;
using HRSystem.Services.GeneralSettings;
using HRSystem.Swagger.GeneralSettingsExamples.Requests;
using HRSystem.Swagger.GeneralSettingsExamples.Responses.Success;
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
    [Authorize(Roles = Roles.Admin)]
    public class GeneralSettingsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public GeneralSettingsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        #region AddGeneralSetting
        [HttpPost]
        [Route("~/GeneralSettings/AddGeneralSetting")]
        [Authorize(Roles = Roles.Admin)]
        [Consumes("application/json")]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "PostGeneralSettings",
            Summary = "Initialize global organization policies",
            Description = "### ⚙️ System Policy Configuration\n\n" +
                          "Establishes the foundational rules for payroll and attendance calculations. These settings are applied globally across all branches and employees.\n\n" +
                          "#### **⚠️ Critical Validation Rules:**\n" +
                          "| Field | Validation Logic | Impact |\n" +
                          "| :--- | :--- | :--- |\n" +
                          "| **Vacation Balance** | Must be >= 0. | Determines total yearly time-off allowance. |\n" +
                          "| **Hourly Rate** | Must be > 0. | Direct multiplier for Overtime pay and Late penalties. |\n" +
                          "| **Working Hours** | Must be > 0. | Defines the baseline for 'Full Day' attendance. |\n\n" +
                          "#### **🛡️ Security Note:**\n" +
                          "This endpoint is strictly locked to **Admin** users. Unauthorized attempts will return a `403 Forbidden` status.",
            Tags = new[] { "5. System Core & Automation" }
        )]
        [SwaggerRequestExample(typeof(AddGeneralSettingDTO), typeof(SettingsRequestExample))]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(SettingsSuccessExample))]
        [ProducesResponseType(typeof(AddGeneralSettingDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddGeneralSetting([FromBody] AddGeneralSettingDTO model)
        {
            if (model == null)
                return BadRequest("The request body cannot be null.");

            try
            {
                var result = await _unitOfWork.GeneralSettingsServices.AddGeneralSettings(model);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An unexpected error occurred: " + ex.Message);
            }
        }
        #endregion

        #region GetGeneralSetting
        [HttpGet]
        [Route("~/GeneralSettings/GetGeneralSetting")]
        [Authorize(Roles = Roles.Admin)]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "GetSystemPolicies",
            Summary = "Retrieve current global business rules and payroll constants",
            Description = "### 📖 Policy Reference Lookup\n\n" +
                          "Provides the active configuration for the entire HR suite. These constants directly feed into the **Compensation & Leave** calculations.\n\n" +
                          "#### **⚙️ Retrieval Logic:**\n" +
                          "| Factor | Behavior |\n" +
                          "| :--- | :--- |\n" +
                          "| **Scope** | Global. Fetches the first available record from the `GeneralSettings` table. |\n" +
                          "| **Safety** | If no record exists, an `InvalidOperationException` is logged and a `404` is returned. |\n" +
                          "| **Usage** | Vital for UI components that need to display 'Allowed Vacations' or 'Work Hour' limits. |\n\n" +
                          "#### **🛡️ Authorization:**\n" +
                          "* **Admin Only**: Restricted to ensure organizational policy confidentiality.",
            Tags = new[] { "5. System Core & Automation" }
        )]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(GetSettingsSuccessExample))]
        [ProducesResponseType(typeof(AddGeneralSettingDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetGeneralSetting()
        {
            try
            {
                var result = await _unitOfWork.GeneralSettingsServices.GetGeneralSettings();

                if (result == null)
                    return NotFound("General settings not found.");

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }
        #endregion

        #region UpdateGeneralSetting
        [HttpPut]
        [Route("~/GeneralSettings/UpdateGeneralSetting")]
        [Authorize(Roles = Roles.Admin)]
        [Consumes("application/json")]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "PutGeneralPolicies",
            Summary = "Update active global business rules and payroll constants",
            Description = "### 🔄 Policy Re-calibration\n\n" +
                          "Overwrites the current system-wide settings. Note that changes here will affect all subsequent salary and attendance calculations.\n\n" +
                          "#### **⚙️ Business Rules Enforcement:**\n" +
                          "| Rule | Logic | Exception if Fails |\n" +
                          "| :--- | :--- | :--- |\n" +
                          "| **Non-Negative Vacations** | `NumberOfVacationsInYear >= 0` | `ArgumentException` (400) |\n" +
                          "| **Positive Rate** | `RateOfExtraAndLateHour > 0` | `ArgumentException` (400) |\n" +
                          "| **Positive Work Hours** | `NumberOfDayWorkingHours > 0` | `ArgumentException` (400) |\n" +
                          "| **Pre-existing Data** | Checks if any settings record exists. | `InvalidOperationException` (404) |\n\n" +
                          "#### **🛡️ Authorization:**\n" +
                          "* **Admin Only**: Unauthorized attempts (non-admins) will be rejected by the identity provider.",
            Tags = new[] { "5. System Core & Automation" }
        )]
        [SwaggerRequestExample(typeof(AddGeneralSettingDTO), typeof(SettingsRequestExample))]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(UpdateSettingsSuccessExample))]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateGeneralSetting([FromBody] AddGeneralSettingDTO model)
        {
            if (model == null)
                return BadRequest("Invalid data.");

            try
            {
                var result = await _unitOfWork.GeneralSettingsServices.UpdateGeneralSettings(model); 

                if (result == null)
                    return NotFound("General settings not found.");

                return Ok(new { message = "General settings updated successfully." });
            }
            catch (ArgumentNullException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An unexpected error occurred: {ex.Message}");
            }
        }
        #endregion
    }
}
