using Application.Contracts;
using Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AccountController : ControllerBase
    {
        // Private Fields Injected by Dependency Injection
        private readonly IAuthService _authService;

        // Constructor
        public AccountController(IAuthService authService)
        {
            _authService = authService;
        }

        // Register User Action
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> RegisterUser([FromBody] RegisterDTO registerDTO)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _authService.RegisterAsync(registerDTO);
            return result ? Ok("User registered successfully.") : BadRequest(result);
        }

        // Login User Action
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> LoginUser([FromBody] LoginDTO loginDTO)
        {
            if(!ModelState.IsValid) {
                return BadRequest(ModelState);
            }
            var token = await _authService.LoginAsync(loginDTO);
            return token != null ? Ok(new { Token = token }) : BadRequest("Invalid username or password.");
        }
        [HttpGet("get-all-users")]
        [Authorize]
        public async Task<IActionResult> GetAllUsers()
        {
            
            return Ok("Return Authorized Data.");
        }


       
        
        
        
    }
}
