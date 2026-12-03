using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace HRSystem.DTO.NotificationDTOs
{
    public class AddNotificationDTO
    {
        /// <summary> The unique Identity GUID of the target employee. </summary>
        /// <example>user-7721-abc</example>
        [Required]
        public string EmployeeId { get; set; }

        /// <summary> General title for the notification. (Note: Service overrides this for Forget Leave alerts). </summary>
        /// <example>Shift Correction Required</example>
        public string Title { get; set; }

        /// <summary> Employee's full name for display purposes. </summary>
        /// <example>Ahmed Ali</example>
        public string Name { get; set; }

        /// <summary> The recorded or expected start time of the shift. </summary>
        /// <example>08:00 AM</example>
        public string StartTime { get; set; }

        /// <summary> The recorded or expected end time of the shift. </summary>
        /// <example>04:00 PM</example>
        public string EndTime { get; set; }

        /// <summary> Detailed message explaining the alert. </summary>
        /// <example>You forgot to register your leave for today's shift.</example>
        public string Message { get; set; }

        /// <summary> Reference ID of the linked shift. </summary>
        /// <example>5</example>
        public int ShiftId { get; set; }
    }

   
}
