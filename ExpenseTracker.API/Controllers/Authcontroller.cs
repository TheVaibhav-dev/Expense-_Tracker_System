using Azure.Core;
using ExpenseTracker.Application.Common;
using ExpenseTracker.Application.DTO;
using ExpenseTracker.Application.Interface;
using ExpenseTracker.Application.Security;
using ExpenseTracker.Domain;
using ExpenseTracker.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize]
    public class Authcontroller : ControllerBase
    {
        private readonly IAuthService _authService;
        public Authcontroller(IAuthService authService)
        {
            _authService = authService;
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDTO dto)
        {
            try
            {
                await _authService.Register(dto);
                return Ok("User registered successfully");
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDTO dto)
        {
            var token = await _authService.Login(dto);
            if (token == null)
            {
                return Unauthorized(new ApiResponse<object>(
                    false,
                    "Invalid credentials",
                    null
                ));
            }
            return Ok(new ApiResponse<LoginResponseDto>(
                true,
                "Login successful",
                token
            ));
        }
    }
}
