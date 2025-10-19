using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace KT.DAL.Models;

public partial class User
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = null!;
    public string Icnumber { get; set; } = null!;
    public string MobileNumber { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string? PhoneOtpCode { get; set; }
    public string? EmailOtpCode { get; set; }

    [DefaultValue(false)]
    public bool IsPhoneOtpVerified { get; set; }

    [DefaultValue(false)]
    public bool IsEmailOtpVerified { get; set; }
    public bool IsPolicyAcknowledged { get; set; }
    public bool EnableBiometric { get; set; }
    public DateTime? PhoneOtpGeneratedAt { get; set; }
    public DateTime? EmailOtpGeneratedAt { get; set; }
    public string? Pin { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsSignupCompleted { get; set; }
}
