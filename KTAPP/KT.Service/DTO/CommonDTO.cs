using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KT.DAL.DTO
{
    public class ResendOtpDto
    {
        [Required(ErrorMessage = "IC Number is required")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "IC Number must be exactly 10 digits")]
        public string ICNumber { get; set; }

        [Required(ErrorMessage = "Type is required")]
        [RegularExpression(@"^(email|phone)$", ErrorMessage = "Type must be either 'email' or 'phone'")]
        public string Type { get; set; }
    }

    public class ApiResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public object Data { get; set; }
    }
}
