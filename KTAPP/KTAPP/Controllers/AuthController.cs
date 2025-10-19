using KT.DAL.DTO;
using KT.DAL.Models;
using Microsoft.AspNetCore.Mvc;
using KT.DAL.DTO;
using KT.Service;

namespace KTAPP.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        public AuthController(IUserService userService) => _userService = userService;

        [HttpPost("signin")]
        public async Task<IActionResult> SignIn([FromBody] SignInDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse { Success = false, Message = "Invalid request data", Data = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });

            var user = await _userService.SignInAsync(dto.ICNumber);
            if (user == null) return Unauthorized("Invalid credentials");
            return Ok(user);
        }

        [HttpPost("save-basic-info")]
        public async Task<IActionResult> SaveUserInfoAsync([FromBody] BasicInfoDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse { Success = false, Message = "Invalid request data", Data = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });

            var isAvailable = await _userService.CheckAvailabilityAsync(dto.ICNumber, dto.Email, dto.Phone);
            if (!isAvailable.IcAvailable || !isAvailable.EmailAvailable || !isAvailable.PhoneAvailable)
                return Conflict("User already exists");

            var user = await _userService.SaveUserInfoAsync(dto);
            return Ok(new ApiResponse { Success = true, Message = user.Message, Data = user.Data });
        }

        [HttpPost("verify-mobile-otp")]
        public async Task<IActionResult> VerifyMobileOtp([FromBody] OtpMobileVerficationDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse { Success = false, Message = "Invalid request data", Data = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });

            var result = await _userService.VerifyMobileOtpAsync(dto.Mobile, dto.Code);
            return result.Success ? Ok(new ApiResponse { Success = true, Message = "OTP verified" }) :
                            BadRequest(new ApiResponse { Success = false, Message = "Invalid OTP" });
        }

        [HttpPost("verify-email-otp")]
        public async Task<IActionResult> VerifyEmailOtp([FromBody] OtpEmailVerficationDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse { Success = false, Message = "Invalid request data", Data = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });

            var result = await _userService.VerifyEmailOtpAsync(dto.Email, dto.Code);
            return result.Success ? Ok(new ApiResponse { Success = true, Message = "OTP verified" }) :
                            BadRequest(new ApiResponse { Success = false, Message = "Invalid OTP" });
        }

        [HttpPost("acknowledge-privacy")]
        public async Task<IActionResult> AcknowledgePrivacyPolicy([FromBody] PrivacyAckDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse { Success = false, Message = "Invalid request data", Data = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });

            var result = await _userService.AcknowledgePrivacyPolicyAsync(dto);
            return result.Success ? Ok(new ApiResponse { Success = true, Message = "Privacy policy acknowledged" }) :
                            NotFound(new ApiResponse { Success = false, Message = "User not found" });
        }

        [HttpPost("set-pin")]
        public async Task<IActionResult> SetPin([FromBody] SetPinDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse { Success = false, Message = "Invalid request data", Data = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });

            var result = await _userService.SetPinAsync(dto);
            return result.Success ? Ok(new ApiResponse { Success = true, Message = "PIN set successfully" }) :
                            NotFound(new ApiResponse { Success = false, Message = "User not found" });
        }

        [HttpPost("set-biometric")]
        public async Task<IActionResult> SetBiometricPreference([FromBody] BiometricDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse { Success = false, Message = "Invalid request data", Data = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });

            var result = await _userService.SetBiometricPreferenceAsync(dto);
            return result.Success ? Ok(new ApiResponse { Success = true, Message = "Biometric preference updated" }) :
                            NotFound(new ApiResponse { Success = false, Message = "User not found" });
        }

        [HttpPost("resend-otp")]
        public async Task<IActionResult> ResendOtp([FromBody] ResendOtpDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse { Success = false, Message = "Invalid request data", Data = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });

            var result = await _userService.ResendOtpAsync(dto);
            return result.Success ? Ok(new ApiResponse { Success = true, Message = result.Message }) :
                            BadRequest(new ApiResponse { Success = false, Message = result.Message });
        }
    }
}
