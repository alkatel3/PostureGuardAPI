using API.Data.Repository.Abstraction;
using API.Models;
using API.Models.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text;
using System.Text.Json;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WarningsController : ControllerBase
    {
        private readonly IWarningsRepository _warningsRepository;

        public WarningsController(IWarningsRepository warningsRepository)
        {
            _warningsRepository = warningsRepository;
        }


        [HttpPost]
        public async Task AddWarnings(UserBadPostureWarningDto data)
        {
            await _warningsRepository.AddWarningsAsync(data);
        }

        [HttpGet("{userId}")]
        public async Task<IEnumerable<UserBadPostureWarning>> GetUsersWarnings(Guid userId)
        {
            return await _warningsRepository.GetUsersWarningsAsync(userId);
        }
    }
}