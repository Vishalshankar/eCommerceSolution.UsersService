using eCommerce.Core.DTO;
using eCommerce.Core.ServiceContracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace eCommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;

        public AuthController( IUserService userService)
        {
            _userService=userService;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            if (request == null)
            {
                return BadRequest("Invalid Register data");
            }
            AuthenticationResponse? response = await _userService.Register(request);
            if (response == null || response.Success == false)
            {
                return BadRequest(response);
            }

            return Ok(response);
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            if (request == null)
            {
                return BadRequest("Invalid Register data");
            }
            AuthenticationResponse? response = await _userService.Login(request);
            if (response == null || response.Success == false)
            {
                return Unauthorized(response);
            }

            return Ok(response);
        }
    }
}
