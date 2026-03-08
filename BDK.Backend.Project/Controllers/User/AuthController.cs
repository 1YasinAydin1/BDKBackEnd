using BDK.Backend.Business.Abstract;
using BDK.Backend.Entities.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BDK.Backend.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService _authService) : ControllerBase
    {

        [AllowAnonymous]
        [HttpPost("Login")]
        [ApiExplorerSettings(IgnoreApi = false)]
        public ActionResult Login(UserLoginDto userLoginDto)
        {
            var userToLogin = _authService.Login(userLoginDto);
            if (!userToLogin.Success)
                return BadRequest(userToLogin.Message);
            else if (userToLogin.Success && userToLogin.Data is null)
                return Ok(userToLogin);

            var result = _authService.CreateAccessToken(userToLogin.Data);
            return StatusCode(result.StatusCode, result);
        }

        [AllowAnonymous]
        [HttpPost("NewPassword")]
        [ApiExplorerSettings(IgnoreApi = false)]
        public ActionResult NewPassword(CreatePasswordDto resetPasswordModel)
        {
            var result = _authService.NewPasswordCreate(resetPasswordModel);
            return StatusCode(result.StatusCode, result);
        }

        [AllowAnonymous]
        [HttpPost("ForgotPassword")]
        [ApiExplorerSettings(IgnoreApi = false)]
        public ActionResult ForgotPassword(UserLoginDto forgotPassword)
        {
            var result = _authService.ForgotPassword(forgotPassword);
            return StatusCode(result.StatusCode, result);
        }

        [Authorize]
        [HttpPost("RefreshToken")]
        [ApiExplorerSettings(IgnoreApi = true)]
        public IActionResult RefreshToken()
        {
            var result = _authService.RefreshToken();

            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("UserEmailControl")]
        [ApiExplorerSettings(IgnoreApi = false)]
        public ActionResult UserEmailControl(UserLoginDto control)
        {
            var result = _authService.UserEmailControl(control);
            return StatusCode(result.StatusCode, result);
        }
    }
}
