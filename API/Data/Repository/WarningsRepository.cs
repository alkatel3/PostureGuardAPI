using API.Data.Repository.Abstraction;
using API.Models;
using API.Models.Dto;
using Microsoft.EntityFrameworkCore;

namespace API.Data.Repository
{
    public class WarningsRepository: IWarningsRepository
    {
        private readonly AppDbContext _dbContext;

        public WarningsRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AddWarningsAsync(UserBadPostureWarningDto data)
        {
            var warningExisting = _dbContext.BadPostureWarnings;
            var userWarnings = _dbContext.UserBadPostureWarnings.Where(w => w.UserId == data.UserId && w.HappenedOn > DateTime.Now.AddHours(-1));

            data.WarningsInfo.Split(';', StringSplitOptions.RemoveEmptyEntries).ToList().ForEach(warning =>
            {
                var warningParts = warning.Split(':', StringSplitOptions.RemoveEmptyEntries);
                if (warningParts.Length == 2)
                {
                    Guid badPostureWarningID = warningExisting
                        .FirstOrDefault(w => w.Text == warningParts[0])?.Id ?? Guid.Empty;

                    if (badPostureWarningID == Guid.Empty) {
                        badPostureWarningID = Guid.NewGuid();
                        warningExisting.Add(new BadPostureWarning
                        {
                            Id = badPostureWarningID,
                            Text = warningParts[0]
                        });
                    }
                    var duration = int.Parse(warningParts[1]);
                    var userWarning = userWarnings
                        .Where(w => w.BadPostureWarningID == badPostureWarningID)
                        .AsEnumerable()
                        .FirstOrDefault(w => (w.HappenedOn.AddSeconds(duration) - DateTime.Now).TotalSeconds > 1);

                    if (userWarning != null)
                    {
                        userWarning.DurationSeconds = duration;
                    }
                    else
                    {
                        _dbContext.UserBadPostureWarnings.Add(new UserBadPostureWarning
                        {
                            Id = Guid.NewGuid(),
                            UserId = data.UserId,
                            BadPostureWarningID = badPostureWarningID,
                            DurationSeconds = duration,
                            HappenedOn = DateTime.Now
                        });
                    }
                }
            });

            await _dbContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<UserBadPostureWarning>> GetUsersWarningsAsync(Guid userId)
        {
            return await _dbContext.UserBadPostureWarnings
                .Include(w => w.BadPostureWarning)
                .Where(w => w.UserId == userId)
                .OrderByDescending(w => w.HappenedOn)
                .ToListAsync();
        }
    }
}
