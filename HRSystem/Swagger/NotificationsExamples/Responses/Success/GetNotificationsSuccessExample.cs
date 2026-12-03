using HRSystem.DTO.NotificationDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.NotificationsExamples.Responses.Success
{
    public class GetNotificationsSuccessExample : IExamplesProvider<IEnumerable<NotificationDTO>>
    {
        public IEnumerable<NotificationDTO> GetExamples() => new List<NotificationDTO>
        {
            new NotificationDTO
            {
                Id = 1,
                Title = "Forget Leave Notification",
                CreatedAt = DateTime.Now,
                Name = "Ahmed Ali",
                Message = "Missing exit timestamp for today's shift.",
                EmployeeId = "uuid-1",
                ShiftId = 5,
                StartTime = "08:00 AM",
                EndTime = "04:00 PM"
            }
        };
    }
}
