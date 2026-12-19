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
        public virtual ICollection<ApplicationUserLocation> Locations { get; set; } = new List<ApplicationUserLocation>();
        public List<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    }
    public class ApplicationUserLocation
    {
        [Key]
        public int Id { get; set; }
        public string? CountryName { get; set; }
        public string? CityName { get; set; }
        public string? RegionName { get; set; }
        public string? StreetName { get; set; }
        public string? HouseNumber { get; set; }
        public string? Landmark { get; set; }
        public string? AltPhoneNumber { get; set; }
        public Point? Location { get; set; } = null!;
    }
}
