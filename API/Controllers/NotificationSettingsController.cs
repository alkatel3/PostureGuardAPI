using API.Data.Repository.Abstraction;
using API.Models;
using API.Models.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class NotificationSettingsController : ControllerBase
    {
        private readonly INotificationSettingsRepository _notificationSettingsRepository;

        public NotificationSettingsController(INotificationSettingsRepository notificationSettingsRepository)
        {
            _notificationSettingsRepository = notificationSettingsRepository;
        }

        [HttpGet("{userId}")]
        public async Task<ActionResult<NotificationSettings>> GetNotificationSettings(Guid userId)
        {
            var settings = await _notificationSettingsRepository.GetNotificationSettingsByUserIdAsync(userId);
            return Ok(settings);
        }

        [HttpPost]
        public async Task<IActionResult> SetNotificationSettings([FromBody] NotificationSettingsDto settings)
        {
            var settingModel = new NotificationSettings()
            {
                UserId = settings.UserId,
                SoundNotification = settings.SoundNotification,
                OsNotifications = settings.OsNotifications,
                NotifyIntervalSeconds = settings.NotifyIntervalSeconds
            };

            await _notificationSettingsRepository.SetNotificationSettingsByUserIdAsync(settingModel);
            return Ok();
        }
    }
}
