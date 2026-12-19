using System;
using System.Collections.Generic;
using System.Text;

namespace HMS.Models.Requests.Auth
{
    public class RevokeTokenRequest
    {
        public string? Token { get; set; }
    }
}
