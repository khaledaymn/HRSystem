using HRSystem.DTO.NotificationDTOs;
using HRSystem.Helper;
using HRSystem.Models;
using HRSystem.Swagger.NotificationsExamples.Requests;
using HRSystem.Swagger.NotificationsExamples.Responses.Error;
using HRSystem.Swagger.NotificationsExamples.Responses.Success;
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
    public class NotificationsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<NotificationsController> _logger;

        public NotificationsController(IUnitOfWork unitOfWork, ILogger<NotificationsController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }


        #region AddNotification
        [HttpPost]
        [Route("~/Notifications/add")]
        [Consumes("application/json")]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "PostNotification",
            Summary = "Create a new employee alert/notification",
            Description = "### 🔔 Internal Messaging & Alerts\n\n" +
                          "Dispatches a notification to a specific employee. This is widely used by the **Attendance Engine** to flag missing timestamps or shift discrepancies.\n\n" +
                          "#### **⚙️ Service-Level Logic:**\n" +
                          "| Logic | Action |\n" +
                          "| :--- | :--- |\n" +
                          "| **Title Enforcement** | The system automatically sets the title to **'Forget Leave Notification'** regardless of input. |\n" +
                          "| **Timestamping** | `CreatedAt` is automatically assigned using `DateTime.Now` on the server. |\n" +
                          "| **Persistence** | Data is saved to the `Notifications` table via Generic Repository. |\n\n" +
                          "#### **📡 Integration Note:**\n" +
                          "This endpoint is often called internally by background workers auditing the attendance logs at the end of each shift.",
            Tags = new[] { "5. System Core & Automation" }
        )]
        [SwaggerRequestExample(typeof(AddNotificationDTO), typeof(AddNotificationRequestExample))]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(AddNotificationSuccessExample))]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddNotification(AddNotificationDTO dto)
        {
            try
            {
                await _unitOfWork.NotificationService.AddNotification(dto);
                return Ok("Notification added successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding notification");
                return StatusCode(500, "Internal server error");
            }
        }

        #endregion

        #region GetNotification
        [HttpGet]
        [Route("~/Notifications/get")]
        [Authorize(Roles = Roles.Admin)]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "GetAllNotifications",
            Summary = "Retrieve a list of all system notifications for administrators",
            Description = "### 📋 Admin Notification Hub\n\n" +
                          "Fetches all generated alerts, primarily focusing on shift discrepancies and 'Forget Leave' incidents. \n\n" +
                          "#### **⚙️ Technical Logic:**\n" +
                          "| Logic | Execution |\n" +
                          "| :--- | :--- |\n" +
                          "| **De-duplication** | Applies a custom `Distinct` comparer to ensure no redundant alerts are displayed for the same event. |\n" +
                          "| **Data Sourcing** | Pulls from the `Notifications` table via Generic Repository and maps to `NotificationDTO`. |\n" +
                          "| **Error Handling** | Returns an empty list `[]` instead of failing if a service-level exception occurs. |\n\n" +
                          "#### **🛡️ Authorization:**\n" +
                          "* **Restricted**: Only accessible by users with the **Admin** role for auditing purposes.",
            Tags = new[] { "5. System Core & Automation" }
        )]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(GetNotificationsSuccessExample))]
        [ProducesResponseType(typeof(IEnumerable<NotificationDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(string), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetNotifications()
        {
            try
            {
                var notifications = await _unitOfWork.NotificationService.GetNotifications();
                return Ok(notifications);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving notifications");
                return StatusCode(500, "Internal server error");
            }
        }

        #endregion

        #region DeleteNotification

        [HttpDelete]
        [Route("~/Notifications/delete/{id}")]
        [Authorize(Roles = Roles.Admin)]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "DeleteSystemNotification",
            Summary = "Permanently remove a notification by ID",
            Description = "### 🗑️ Record Maintenance\n\n" +
                          "Deletes a specific notification from the system. This is typically used by admins to dismiss resolved alerts or clear old logs.\n\n" +
                          "#### **⚙️ Execution Workflow:**\n" +
                          "| Phase | Action | Result if Fails |\n" +
                          "| :--- | :--- | :--- |\n" +
                          "| **Lookup** | `GetById(id)` | Returns `404 Not Found`. |\n" +
                          "| **Deletion** | `Repository.Delete` | Moves record to deletion state. |\n" +
                          "| **Commit** | `UnitOfWork.Save()` | Persists change to database. |\n\n" +
                          "#### **🛡️ Authorization:**\n" +
                          "* **Admin Only**: Restricted to administrative accounts to ensure audit logs are not cleared by unauthorized users.",
            Tags = new[] { "5. System Core & Automation" }
        )]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(DeleteNotificationSuccessExample))]
        [SwaggerResponseExample(StatusCodes.Status404NotFound, typeof(DeleteNotificationNotFoundErrorExample))]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteNotification(int id)
        {
            try
            {
                var result = await _unitOfWork.NotificationService.DeleteNotification(id);
                if (result)
                {
                    return Ok("Notification deleted successfully");
                }
                else
                {
                    return NotFound("Notification not found");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting notification");
                return StatusCode(500, "Internal server error");
            }
        }

        #endregion

        #region AddNotificationsRange
        //[HttpPost]
        //[Route("~/Notifications/addRange")]
        //public async Task<IActionResult> AddNotificationsRange(List<AddNotificationDTO> dtos)
        //{
        //    try
        //    {
        //        await _unitOfWork.NotificationService.AddNotificationsRange(dtos);
        //        return Ok("Notifications added successfully");
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error adding notifications");
        //        return StatusCode(500, "Internal server error");
        //    }
        //}
        #endregion


        [HttpPost]
        [Route("~/HangfireTest")]
        public async Task<IActionResult> HangfireTest([FromBody]DateTime shiftStartTime)
        {
            try
            {
                //9/18/2025 12:00:00 AM
                //{9/18/2025 9:30:00 AM}
                //{9/18/2025 12:00:00 PM}

                //var hasAttendance = await _unitOfWork.Repository<AttendanceAndLeave>().AnyAsync(a =>
                //            a.EmployeeId == "ad8414f7-f093-4172-94cb-0c968fa787e9" &&
                //            (a.Time.Date == previousShiftStartDate || a.Time.Date == previousShiftEndDate) &&
                //            a.Type == "Attendance" &&
                //            (a.Time.Date == previousShiftStartDate
                //                ? a.Time.TimeOfDay >= previousShift.StartTime.TimeOfDay
                //                : a.Time.TimeOfDay <= previousShift.EndTime.TimeOfDay));

                await _unitOfWork.ShiftAnalysisService.AnalyzePreviousShiftForEmployees(shiftStartTime);
                return Ok("It's OK");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error scheduling Hangfire job");
                return Ok(ex.Message);
            }
        }
    }
}
