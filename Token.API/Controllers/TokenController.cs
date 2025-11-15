using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Token.API.Services;

namespace Token.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TokenController: ControllerBase
    {
        private readonly ITokenManager _tokenManager;

        public TokenController(ITokenManager tokenManager)
        {
            _tokenManager = tokenManager;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var token = await _tokenManager.GetAccessTokenAsync();
            return Ok(new { access_token = token });
        }
    }
}
