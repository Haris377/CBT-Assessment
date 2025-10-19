using KT_IRepository;
using Microsoft.AspNetCore.Mvc;

namespace KT_APP.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommonController : ControllerBase
    {
        private readonly ICommonDataRepository _repo;
        public CommonController(ICommonDataRepository repo) => _repo = repo;

        [HttpGet("policies")]
        public async Task<IActionResult> GetPolicies() => Ok(await _repo.GetPoliciesAsync());

        [HttpGet("phone-codes")]
        public async Task<IActionResult> GetPhoneCodes() => Ok(await _repo.GetPhoneCodesAsync());
    }
}
