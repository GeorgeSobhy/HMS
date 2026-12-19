using System;
using System.Collections.Generic;
using System.Text;

namespace HMS.Models.Requests.Auth
{
    public class RegisterRequest
    {
        public string UserName { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string ConfirmPassword { get; set; } = null!;
    }
}
