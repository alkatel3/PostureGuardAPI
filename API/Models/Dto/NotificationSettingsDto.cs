using System.ComponentModel.DataAnnotations;

namespace API.Models.Dto
{
    public class NotificationSettingsDto
    {
        public Guid Id { get; set; }
        [Required]
        public Guid UserId { get; set; }
        public bool SoundNotification { get; set; }
        public bool OsNotifications { get; set; }
        public int NotifyIntervalSeconds { get; set; }
    }
}
