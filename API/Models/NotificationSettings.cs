using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace API.Models
{
    public class NotificationSettings
    {
        public Guid Id { get; set; }
        [Required]
        public Guid UserId { get; set; }
        [ForeignKey(nameof(UserId))]
        public AppUser User { get; set; }
        public bool SoundNotification { get; set; }
        public bool OsNotifications { get; set; }
        public int NotifyIntervalSeconds { get; set; }
    }
}
