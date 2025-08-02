using CoreLayer.DTO;
using CoreLayer.ServiceCOntract;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce_SK.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        public AuthController(IUserService userService)
        {
            _userService = userService;
        }
        [HttpPost("AuthRegister")]
        public async Task<IActionResult> Register([FromBody]RegisterRequest registerRequest)
        {
            if (registerRequest == null) { return BadRequest("Invalid Register data"); }
            bool? data=await _userService.Register(registerRequest);
            if (data.HasValue==false) { return BadRequest("Invalid data"); }
            return Ok(data);

        }
        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginRequest loginRequest)
        {
            if (loginRequest.Email == null || loginRequest.Password==null) { return BadRequest("Invalid data"); }
            AuthenticationResponse authenticationResponse=await _userService.Login(loginRequest);
            if (authenticationResponse == null || authenticationResponse.IsSuccss == false)
            {
                return Unauthorized(authenticationResponse);
            }
            return Ok(authenticationResponse);
        }
    }
}
