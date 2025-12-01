using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Store.Domain.Exceptions.NotFound;
using Store.Service.Abstractions;
using Store.Shared.DTOs.AuthModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Store.Presentation.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public  class AuthController(IServiceManager _serviceManager) : ControllerBase
    {
        // login EndPoint
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest model)
        {
            var result = await _serviceManager.AuthService.LoginAsync(model);
            return Ok(result);
        }
        
        // Register EndPoint
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest model)
        {
            var result = await _serviceManager.AuthService.RegisterAsync(model);
            return Ok(result);
        }

        // Check Email Exist 
        [HttpGet] 
        public async Task<IActionResult> FindEmail(string email)
        {
           bool check = await _serviceManager.AuthService.CheckEmailExistAsync(email);
            return Ok(check);
        }
        // Get Current User by Email
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetCurrentUser()
        {
            var GetEmail = User.FindFirst(ClaimTypes.Email)?? throw new UserNotFoundException(ClaimTypes.Email);

            var user = await _serviceManager.AuthService.GetCurrentUserAsync(GetEmail.Value);
            return Ok(user);
        } 
    
    
        [Authorize]
        [HttpGet("Address")]
        public async Task<IActionResult> GetCurrentUserAddress()
        {
            var Email = User.FindFirstValue(ClaimTypes.Email);
            var userAddress = await _serviceManager.AuthService.GetCurrentAddressAsync(Email);
            return Ok(userAddress);
        }

        [Authorize]
        [HttpPut("Address")]
        public async Task<IActionResult> UpdateCurrentUserAddress(AddressDto dto)
        {
            var Email = User.FindFirstValue(ClaimTypes.Email);
            var userAddress = await _serviceManager.AuthService.UpdateCurrentAddressAsync(dto,Email);
            return Ok(userAddress);
        }
    }
}
