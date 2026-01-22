using library_managemnet_system.src.Application.Users.DTO;
using Microsoft.AspNetCore.Mvc;

namespace library_managemnet_system.src.API
{
    [ApiController]
    [Route("api/[controller]")]
	public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDTO registerDTO)
        {
            try
            {
                var result = await _userService.Register(registerDTO);
                return Ok(new { success = true, message = "user created successfully", data = result });
            }catch (Exception err)
            {
                return BadRequest(new
                {
                    success = false,
                    message = err.Message
                });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO loginDTO)
        {
            try
            {
                var user = await _userService.Login(loginDTO);
                return Ok(new { success = true, message = "user login Successfully", token = user.Token });
            }catch(Exception err)
            {
                return BadRequest(new
                {
                    success = false,
                    message = err.Message
                });
            }
        }
    }
}
