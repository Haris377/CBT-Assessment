using KT_IRepository;
using Microsoft.AspNetCore.Mvc;

namespace KT_APP.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _repo;
        public DashboardController(IDashboardService repo) => _repo = repo;

        [HttpGet("financing")]
        public async Task<IActionResult> GetFinancing() => Ok(await _repo.GetFinancingCardsAsync());

        [HttpGet("prizes")]
        public async Task<IActionResult> GetPrizes() => Ok(await _repo.GetPrizeOffersAsync());
    }
}
