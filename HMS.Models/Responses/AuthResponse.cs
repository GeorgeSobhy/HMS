using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;
namespace HMS.Models.Responses;

public class AuthResponse : BaseResponse
{
    public string? Username { get; set; }
    public List<string>? Roles { get; set; }
    public string? Token { get; set; }
    public DateTime? ExpiresOn { get; set; }

    [JsonIgnore]
    public string? RefreshToken { get; set; }

    public DateTime RefreshTokenExpiration { get; set; }
}
