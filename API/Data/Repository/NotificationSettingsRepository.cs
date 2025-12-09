using API.Data.Repository.Abstraction;
using API.Models;
using API.Models.Dto;
using Microsoft.EntityFrameworkCore;

namespace API.Data.Repository
{
    public class NotificationSettingsRepository : INotificationSettingsRepository
    {
        private AppDbContext _dbContext;

        public NotificationSettingsRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext; 
        }

        public async Task<NotificationSettings?> GetNotificationSettingsByUserIdAsync(Guid userId)
        {
            var dbRes = await _dbContext.NotificationSettings
                .FirstOrDefaultAsync(ns => ns.UserId == userId);

            if (dbRes == null)
            {
                return null;
            }

            var res =  new NotificationSettings
            {
                UserId = dbRes.UserId,
                SoundNotification = dbRes.SoundNotification,
                OsNotifications = dbRes.OsNotifications,
                NotifyIntervalSeconds = dbRes.NotifyIntervalSeconds                
            };

            return res;
        }

        public async Task SetNotificationSettingsByUserIdAsync(NotificationSettings notificationSettings)
        {
            var dbRes = await _dbContext.NotificationSettings
                .FirstOrDefaultAsync(ns => ns.UserId == notificationSettings.UserId);

            if(dbRes != null) { 
                dbRes.SoundNotification = notificationSettings.SoundNotification;
                dbRes.OsNotifications = notificationSettings.OsNotifications;
                dbRes.NotifyIntervalSeconds = notificationSettings.NotifyIntervalSeconds;
                _dbContext.NotificationSettings.Update(dbRes);
            }
            else
            {
                var newSettings = new NotificationSettings
                {
                    UserId = notificationSettings.UserId,
                    SoundNotification = notificationSettings.SoundNotification,
                    OsNotifications = notificationSettings.OsNotifications,
                    NotifyIntervalSeconds = notificationSettings.NotifyIntervalSeconds
                };
                await _dbContext.NotificationSettings.AddAsync(newSettings);
            }

            await _dbContext.SaveChangesAsync();
        }
    }
}
