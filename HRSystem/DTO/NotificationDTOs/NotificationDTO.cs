using System.Diagnostics.CodeAnalysis;

namespace HRSystem.DTO.NotificationDTOs
{
    public class NotificationDTO
    {
        public int? Id { get; set; }
        public string Title { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Name { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string Message { get; set; }
        public string EmployeeId { get; set; }
        public int ShiftId { get; set; }
    }
    public class AddNotificationDTOComparer : IEqualityComparer<NotificationDTO>
    {
        public bool Equals(NotificationDTO? x, NotificationDTO? y)
        {
            if (x == null || y == null) return false;
            return x.EmployeeId == y.EmployeeId &&
                   x.StartTime == y.StartTime &&
                   x.EndTime == y.EndTime &&
                   x.ShiftId == y.ShiftId;
        }
        public int GetHashCode([DisallowNull] NotificationDTO obj)
        {
            unchecked // Use unchecked to handle arithmetic overflow
            {
                int hash = 17; // Prime number as initial value
                hash = (hash * 23) + (obj.EmployeeId?.GetHashCode() ?? 0); // Multiply by another prime
                hash = (hash * 23) + (obj.Title?.GetHashCode() ?? 0);
                hash = (hash * 23) + (obj.Name?.GetHashCode() ?? 0);
                hash = (hash * 23) + (obj.StartTime?.GetHashCode() ?? 0);
                hash = (hash * 23) + (obj.EndTime?.GetHashCode() ?? 0);
                hash = (hash * 23) + (obj.Message?.GetHashCode() ?? 0);
                hash = (hash * 23) + obj.ShiftId.GetHashCode();
                return hash;
            }
        }
    }
}