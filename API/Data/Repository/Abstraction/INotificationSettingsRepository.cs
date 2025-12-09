using API.Models;
using API.Models.Dto;

namespace API.Data.Repository.Abstraction
{
    public interface INotificationSettingsRepository
    {
        Task<NotificationSettings?> GetNotificationSettingsByUserIdAsync(Guid userId);
        Task SetNotificationSettingsByUserIdAsync(NotificationSettings notificationSettings);
    }
}
