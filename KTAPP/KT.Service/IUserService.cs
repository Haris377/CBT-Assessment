using KT.DAL.DTO;
using KT.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KT.Service
{
    public interface IUserService
    {
        Task<ApiResponse> SaveUserInfoAsync(BasicInfoDto model);
        Task<ApiResponse> VerifyMobileOtpAsync(string phone, string otp);
        Task<ApiResponse> VerifyEmailOtpAsync(string email, string otp);
        Task<ApiResponse> AcknowledgePrivacyPolicyAsync(PrivacyAckDto model);
        Task<ApiResponse> SetPinAsync(SetPinDto model);
        Task<ApiResponse> SetBiometricPreferenceAsync(BiometricDto model);
        Task<ApiResponse> CompleteSignupAsync(CompleteSignupDto model);
        Task<ApiResponse> ResendOtpAsync(ResendOtpDto dto);
        Task<User?> SignInAsync(string icNumber);
        Task<AvailabilityResponse> CheckAvailabilityAsync(string ic, string email, string phone);

    }
}
