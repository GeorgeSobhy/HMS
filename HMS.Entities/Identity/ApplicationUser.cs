using Microsoft.AspNetCore.Identity;
using NetTopologySuite.Geometries;
using System.ComponentModel.DataAnnotations;
using HMS.Entities.Entities;

namespace HMS.Entities.Identity
{
    public class ApplicationUser : IdentityUser
    {
        public bool IsActive { get; set; }
        public string? FirstName { get; set; }
        public string? SecondName { get; set; }
        public ICollection<AppBooking> Booking { get; set; } = [];
        public List<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    }
    
}
