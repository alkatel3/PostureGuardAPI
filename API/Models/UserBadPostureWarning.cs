using System.ComponentModel.DataAnnotations.Schema;

namespace API.Models
{
    public class UserBadPostureWarning
    {
        public Guid Id { get; set; }
        public DateTime HappenedOn { get; set; }
        public int DurationSeconds { get; set; }

        [ForeignKey(nameof(User))]
        public Guid UserId { get; set; }
        public AppUser User { get; set; }

        [ForeignKey(nameof(BadPostureWarning))]
        public Guid BadPostureWarningID { get; set; }
        public BadPostureWarning BadPostureWarning { get; set; }
    }
}
