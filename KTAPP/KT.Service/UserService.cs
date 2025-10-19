using KT.DAL;
using KT.DAL.DTO;
using KT.Service;
using KT.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KT.Service
{
    public class UserService : IUserService
    {
        private readonly IRepository<User> _repository;

        public UserService(IRepository<User> repository)
        {
            _repository = repository;
        }

        public async Task<User?> SignInAsync(string icNumber)
        {
            return await _repository.FindAsync(u => u.Icnumber == icNumber);
        }

        public async Task<ApiResponse> SaveUserInfoAsync(BasicInfoDto model)
        {
            if (await _repository.AnyAsync(u => u.Icnumber == model.ICNumber))
                return new ApiResponse { Success = false, Message = "User already exists" };

            var user = new User
            {
                CustomerName = model.UserName,
                Icnumber = model.ICNumber,
                Email = model.Email,
                MobileNumber = model.Phone,
                PhoneOtpCode = GenerateOtp(),
                PhoneOtpGeneratedAt = DateTime.Now,
                EmailOtpCode = GenerateOtp(),
                EmailOtpGeneratedAt = DateTime.Now,
                CreatedAt = DateTime.Now
            };

            await _repository.AddAsync(user);
            await _repository.SaveChangesAsync();

            return new ApiResponse
            {
                Success = true,
                Message = $"User info saved successfully Mobile OTP: {user.PhoneOtpCode}, Email OTP: {user.EmailOtpCode}",
                Data = user
            };
        }

        public async Task<ApiResponse> VerifyMobileOtpAsync(string phone, string otp)
        {
            var user = await _repository.FindAsync(u => u.MobileNumber == phone && u.PhoneOtpCode == otp);
            if (user == null) return new ApiResponse { Success = false, Message = "Invalid OTP" };

            user.IsPhoneOtpVerified = true;
            await _repository.UpdateAsync(user);
            await _repository.SaveChangesAsync();

            return new ApiResponse { Success = true, Message = "OTP verified" };
        }

        public async Task<ApiResponse> VerifyEmailOtpAsync(string email, string otp)
        {
            var user = await _repository.FindAsync(u => u.Email == email && u.EmailOtpCode == otp);
            if (user == null) return new ApiResponse { Success = false, Message = "Invalid OTP" };

            user.IsEmailOtpVerified = true;
            await _repository.UpdateAsync(user);
            await _repository.SaveChangesAsync();

            return new ApiResponse { Success = true, Message = "OTP verified" };
        }

        public async Task<ApiResponse> AcknowledgePrivacyPolicyAsync(PrivacyAckDto model)
        {
            var user = await _repository.FindAsync(u => u.Icnumber == model.ICNumber);
            if (user == null) return new ApiResponse { Success = false, Message = "User not found" };

            user.IsPolicyAcknowledged = model.Acknowledged;
            await _repository.UpdateAsync(user);
            await _repository.SaveChangesAsync();

            return new ApiResponse { Success = true, Message = "Privacy policy acknowledged" };
        }

        public async Task<ApiResponse> SetPinAsync(SetPinDto model)
        {
            var user = await _repository.FindAsync(u => u.Icnumber == model.ICNumber);
            if (user == null) return new ApiResponse { Success = false, Message = "User not found" };

            user.Pin = model.PIN;
            await _repository.UpdateAsync(user);
            await _repository.SaveChangesAsync();

            return new ApiResponse { Success = true, Message = "PIN set successfully" };
        }

        public async Task<ApiResponse> SetBiometricPreferenceAsync(BiometricDto model)
        {
            var user = await _repository.FindAsync(u => u.Icnumber == model.ICNumber);
            if (user == null) return new ApiResponse { Success = false, Message = "User not found" };

            user.EnableBiometric = model.Enabled;
            await _repository.UpdateAsync(user);
            await _repository.SaveChangesAsync();

            return new ApiResponse { Success = true, Message = "Biometric preference updated" };
        }

        public async Task<ApiResponse> CompleteSignupAsync(CompleteSignupDto model)
        {
            var user = await _repository.FindAsync(u => u.Icnumber == model.ICNumber);
            if (user == null) return new ApiResponse { Success = false, Message = "User not found" };

            user.IsSignupCompleted = true;
            await _repository.UpdateAsync(user);
            await _repository.SaveChangesAsync();

            return new ApiResponse { Success = true, Message = "Signup completed" };
        }

        public async Task<ApiResponse> ResendOtpAsync(ResendOtpDto dto)
        {
            string OTPCode = GenerateOtp();
            var user = await _repository.FindAsync(u => u.Icnumber == dto.ICNumber);
            if (user == null) return new ApiResponse { Success = false, Message = "User not found" };

            if (dto.Type.ToLower() == "phone")
            {
                user.PhoneOtpCode = OTPCode;
                user.PhoneOtpGeneratedAt = DateTime.Now;
            }
            else if (dto.Type.ToLower() == "email")
            {
                user.EmailOtpCode = OTPCode;
                user.EmailOtpGeneratedAt = DateTime.Now;
            }
            else
            {
                return new ApiResponse { Success = false, Message = "Invalid OTP type" };
            }

            await _repository.UpdateAsync(user);
            await _repository.SaveChangesAsync();

            return new ApiResponse { Success = true, Message = $"OTP resent successfully {OTPCode}" };
        }

        public async Task<AvailabilityResponse> CheckAvailabilityAsync(string ic, string email, string phone)
        {
            return new AvailabilityResponse
            {
                IcAvailable = !await _repository.AnyAsync(u => u.Icnumber == ic),
                EmailAvailable = !await _repository.AnyAsync(u => u.Email == email),
                PhoneAvailable = !await _repository.AnyAsync(u => u.MobileNumber == phone)
            };
        }

        private string GenerateOtp() => new Random().Next(1000, 9999).ToString();
    }
}
