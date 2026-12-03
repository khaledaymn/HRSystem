using HRSystem.DTO.AuthenticationDTOs;
using HRSystem.Services.AuthenticationServices;
using HRSystem.Swagger.AuthenticationExamples.Requests;
using HRSystem.Swagger.AuthenticationExamples.Responses.Error;
using HRSystem.Swagger.AuthenticationExamples.Responses.Success;
using HRSystem.UnitOfWork;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly ILogger<AuthenticationServices> _logger;
        private readonly IUnitOfWork _unitOfWork;
        public AuthenticationController(ILogger<AuthenticationServices> logger, IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        #region Login
        [HttpPost]
        [Route("~/Account/Login")]
        [Consumes("application/json")]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "AccountLogin",
            Summary = "Authenticate user and initialize session",
            Description = "### 🔐 Employee Access Gateway\n\n" +
                        "This endpoint validates employee credentials and returns a comprehensive profile payload required for mobile and web applications.\n\n" +
                        "#### **⚙️ Internal Business Logic:**\n" +
                        "| Feature | Logic |\n" +
                        "| :--- | :--- |\n" +
                        "| **Auto-Admin Bootstrapping** | If the configured Admin Email is not found in the DB but matches the request, the system **automatically creates** a default Admin record. |\n" +
                        "| **Geo-Fencing Data** | Returns Branch `Latitude`, `Longitude`, and `Radius` to enable location-based attendance checking. |\n" +
                        "| **Shift Context** | Synchronizes employee shift timings to enforce late-arrival and early-departure rules. |\n\n" +
                        "#### **📋 Security Context:**\n" +
                        "* **JWT Generation**: Returns a signed token including Role claims.\n" +
                        "* **Stateless Auth**: The token must be included in the `Authorization: Bearer <token>` header for all secure endpoints.",
            Tags = new[] { "1. Authentication & Account" }
        )]
        [SwaggerRequestExample(typeof(LoginDTO), typeof(LoginRequestExample))]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(LoginSuccessExample))]
        [SwaggerResponseExample(StatusCodes.Status400BadRequest, typeof(LoginErrorExample))]
        [ProducesResponseType(typeof(AuthenticationDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Login([FromBody] LoginDTO model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid login model state for email: {Email}", model.Email);
                    return BadRequest(ModelState);
                }

                var result = await _unitOfWork.AuthenticationService.Login(model);

                if (!result.IsAuthenticated)
                {
                    _logger.LogWarning("Authentication failed for email: {Email}. Message: {Message}", model.Email, result.Message);
                    return BadRequest(result.Message);
                }

                _logger.LogInformation("Login successful for email: {Email}", model.Email);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing login request for email: {Email}", model.Email);
                return StatusCode(500, new { message = "An error occurred while processing your request", error = ex.Message });
            }
        }

        #endregion


        #region Forget Password
        [HttpPost]
        [Route("~/Account/ForgetPassword")]
        [Consumes("application/json")]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "AccountForgetPassword",
            Summary = "Initiate password recovery process",
            Description = "### 📧 Secure Password Reset Trigger\n\n" +
                        "Sends a secure, time-sensitive reset token to the employee's registered email address. This is the first step in the automated recovery workflow.\n\n" +
                        "#### **⚙️ Recovery Logic Workflow:**\n" +
                        "| Step | Action | Logic |\n" +
                        "| :--- | :--- | :--- |\n" +
                        "| **1. Identity Check** | User Lookup | Verifies the email exists in the **ASP.NET Identity** store. |\n" +
                        "| **2. Token Generation** | Security Token | Generates a unique `PasswordResetToken` for the user. |\n" +
                        "| **3. Encoding** | URL Safety | Encodes the token using `HttpUtility.UrlEncode` to prevent transport errors. |\n" +
                        "| **4. Notification** | SMTP Service | Dispatching a recovery email containing the token through the **Email Service**. |\n\n" +
                        "#### **⚠️ Potential Failure Points:**\n" +
                        "* **Unregistered Email**: Returns a **404 Not Found** with a 'not registered' message.\n" +
                        "* **SMTP Failure**: If the email service is down, a **500 Internal Server Error** is logged and returned.",
            Tags = new[] { "1. Authentication & Account" }
        )]
        [SwaggerRequestExample(typeof(ForgetPasswordDTO), typeof(ForgetPasswordRequestExample))]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(ForgetPasswordSuccessExample))]
        [SwaggerResponseExample(StatusCodes.Status404NotFound, typeof(ForgetPasswordErrorExample))]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ForgetPassword([FromBody] ForgetPasswordDTO model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid forget password model state for email: {Email}", model.Email);
                    return BadRequest(ModelState);
                }

                var result = await _unitOfWork.AuthenticationService.ForgetPassword(model);

                if (result != "success")
                {
                    _logger.LogWarning("Forget password failed for email: {Email}. Message: {Message}", model.Email, result);
                    return NotFound(result);
                }

                _logger.LogInformation("Forget password request completed successfully for email: {Email}", model.Email);
                return Ok($"Forget password request completed successfully for email: {model.Email}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing forget password request for email: {Email}", model.Email);
                return StatusCode(500, new { message = "An error occurred while processing your request", error = ex.Message });
            }
        }

        #endregion


        #region Reset Password
        [HttpPost]
        [Route("~/Account/ResetPassword")]
        [Consumes("application/json")]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "AccountResetPassword",
            Summary = "Complete password recovery and initialize session",
            Description = "### 🔑 Secure Identity Restoration\n\n" +
                            "Finalizes the password recovery workflow by validating the security token and updating the account credentials. Upon success, the system automatically authenticates the user.\n\n" +
                            "#### **⚙️ Atomic Fulfillment Logic:**\n" +
                            "| Action | Logic |\n" +
                            "| :--- | :--- |\n" +
                            "| **Token Validation** | Verifies the token against the **ASP.NET Identity** security stamp. |\n" +
                            "| **Credential Update** | Replaces the old password hash with the new one. |\n" +
                            "| **Instant Auth** | Generates a new **JWT Token** and fetches the employee's `Shift` and `Branch` data immediately. |\n\n" +
                            "#### **⚠️ Critical Security Notes:**\n" +
                            "* **One-Time Use**: The reset token is invalidated immediately after a successful reset.\n" +
                            "* **Password Policy**: New passwords must comply with the system's complexity requirements (Length, Non-alphanumeric, etc.).",
            Tags = new[] { "1. Authentication & Account" }
        )]
        [SwaggerRequestExample(typeof(ResetPasswordDTO), typeof(ResetPasswordRequestExample))]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(ResetPasswordSuccessExample))]
        [SwaggerResponseExample(StatusCodes.Status404NotFound, typeof(LoginErrorExample))]
        [ProducesResponseType(typeof(AuthenticationDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDTO model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid reset password model state for email: {Email}", model.Email);
                    return BadRequest(ModelState);
                }

                var result = await _unitOfWork.AuthenticationService.ResetPassword(model);

                if (!result.IsAuthenticated)
                {
                    _logger.LogWarning("Reset password failed for email: {Email}. Message: {Message}", model.Email, result.Message);
                    return NotFound(result.Message);
                }

                _logger.LogInformation("Reset password completed successfully for email: {Email}", model.Email);
                return Ok(result);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing reset password request for email: {Email}", model.Email);
                return StatusCode(500, new { message = "An error occurred while resetting your password", error = ex.Message });
            }
        }

        #endregion

    }
}
