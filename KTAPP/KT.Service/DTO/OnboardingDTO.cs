using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KT.DAL.DTO
{
    public class SignInDto
    {
        [Required(ErrorMessage = "IC Number is required")]
        [RegularExpression(@"^\d{12}$", ErrorMessage = "IC Number must be exactly 12 digits")]
        public string ICNumber { get; set; }
    }
    public class BasicInfoDto
    {
        [Required(ErrorMessage = "User name is required")]
        [StringLength(100, ErrorMessage = "User name can't be longer than 100 characters")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "IC Number is required")]
        [RegularExpression(@"^\d{12}$", ErrorMessage = "IC Number must be exactly 10 digits")]
        public string ICNumber { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        [StringLength(150, ErrorMessage = "Email can't be longer than 150 characters")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [Phone(ErrorMessage = "Invalid phone number")]
        [StringLength(20, ErrorMessage = "Phone number can't be longer than 11 characters")]
        public string Phone { get; set; }
    }

    public class OtpMobileVerficationDto
    {
        public string Mobile { get; set; }
        public string Code { get; set; }
    }

    public class OtpEmailVerficationDto
    {
        public string Email { get; set; } 
        public string Code { get; set; }
    }

    public class PrivacyAckDto
    {
        [Required(ErrorMessage = "IC Number is required")]
        [RegularExpression(@"^\d{12}$", ErrorMessage = "IC Number must be exactly 12 digits")]
        public string ICNumber { get; set; }
        public bool Acknowledged { get; set; }
    }

    public class SetPinDto
    {
        [Required(ErrorMessage = "IC Number is required")]
        [RegularExpression(@"^\d{12}$", ErrorMessage = "IC Number must be exactly 12 digits")]
        public string ICNumber { get; set; }

        [Required(ErrorMessage = "PIN is required")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "PIN must be exactly 6 digits")]
        public string PIN { get; set; }
    }

    public class BiometricDto
    {
        [Required(ErrorMessage = "IC Number is required")]
        [RegularExpression(@"^\d{12}$", ErrorMessage = "IC Number must be exactly 12 digits")]
        public string ICNumber { get; set; }
        public bool Enabled { get; set; }
    }

    public class CompleteSignupDto
    {
        [Required(ErrorMessage = "IC Number is required")]
        [RegularExpression(@"^\d{12}$", ErrorMessage = "IC Number must be exactly 12 digits")]
        public string ICNumber { get; set; }
    }

    public class AvailabilityResponse
    {
        public bool IcAvailable { get; set; }
        public bool EmailAvailable { get; set; }
        public bool PhoneAvailable { get; set; }
    }
}
