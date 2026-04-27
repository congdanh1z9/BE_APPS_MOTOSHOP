using Application.Interfaces;
using Application.ViewModels.AccountDTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    public class AuthenticationsController : BaseController
    {
        private readonly IAuthenticationService _authenticationsService;

        public AuthenticationsController(IAuthenticationService authenticationsService)
        {
            _authenticationsService = authenticationsService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> RegisterAsync(RegisterDTO model)
        {
            var result = await _authenticationsService.RegisterAsync(model);
            return (result.IsSuccess == true) ? Ok(result):BadRequest(result);
        }

        [HttpGet("confirmAccount")]
        public async Task<IActionResult> ConfirmTokenAsync(string email, string ConfirmToken)
        {
            var result = await _authenticationsService.ConfirmEmail(email, ConfirmToken);
            return (result.IsSuccess == true) ? Ok(result) : BadRequest(result);
        }

        [HttpGet("login")]
        public async Task<IActionResult> LoginAsync([FromQuery]LoginDTO model)
        {
            var result = await _authenticationsService.LoginAsync(model);
            return (result.IsSuccess == true) ? Ok(result) : BadRequest(result);
        }

        [HttpPost("resetPassword")]
        public async Task<IActionResult> Async([FromBody]ResetPasswordDTO model)
        {
            var result = await _authenticationsService.SendOtpAsync(model.email);
            return (result.IsSuccess == true) ? Ok(result) : BadRequest(result);
        }

    }
}
