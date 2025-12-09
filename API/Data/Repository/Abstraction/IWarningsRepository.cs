using API.Models;
using API.Models.Dto;

namespace API.Data.Repository.Abstraction
{
    public interface IWarningsRepository
    {
        Task AddWarningsAsync(UserBadPostureWarningDto data);
        Task<IEnumerable<UserBadPostureWarning>> GetUsersWarningsAsync(Guid userId);
    }
}
