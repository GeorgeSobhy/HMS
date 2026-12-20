using Microsoft.AspNetCore.Identity;
using HMS.Data.ApplicationContext;
using HMS.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using HMS.Settings.Enums;

namespace HMS.Services.Seeding
{
    public class SeedingDefaultUsers
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly PermissionGenerator permissionGenerator;
        private readonly HMSDbContext _context;
        public SeedingDefaultUsers(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, PermissionGenerator permissionGenerator, HMSDbContext context)
        {
            this.userManager = userManager;
            this.roleManager = roleManager;
            this.permissionGenerator = permissionGenerator;
            _context = context;
        }
        public async Task SeedBasicUserAsync()
        {
            var defaultUser = new ApplicationUser
            {
                UserName = "01234567890",
                PhoneNumber = "01234567890",
                FirstName = "Default",
                SecondName = "Customer",
                IsActive = true
            };

            var user = await userManager.FindByNameAsync(defaultUser.UserName);

            if (user == null)
            {
                await userManager.CreateAsync(defaultUser, "P@ssword123");
                await userManager.AddToRoleAsync(defaultUser, DefaultRoles.Customer.ToString());
            }
        }
        public async Task SeedEmployeeAsync()
        {
            var defaultUser = new ApplicationUser
            {
                UserName = "01085788996",
                PhoneNumber = "01085788996",
                FirstName = "Ali",
                SecondName = "Zien",
                IsActive = true
            };

            var user = await userManager.FindByNameAsync(defaultUser.UserName);

            if (user == null)
            {
                await userManager.CreateAsync(defaultUser, "P@ssword123");
                await userManager.AddToRoleAsync(defaultUser, DefaultRoles.Employee.ToString());
            }
        }

        public async Task SeedSuperAdminUserAsync()
        {
            var defaultUser = new ApplicationUser
            {
                UserName = "01025727885",
                PhoneNumber = "01025727885",
                FirstName = "Super",
                SecondName = "Admin",
                IsActive = true
            };

            var user = await userManager.FindByNameAsync(defaultUser.UserName);

            if (user == null)
            {
                await userManager.CreateAsync(defaultUser, "P@ssword123");
                var result = await userManager.AddToRolesAsync(defaultUser, new List<string> { DefaultRoles.SuperAdmin.ToString() });
                await SeedClaimsForAdminRole();

            }

        }

        public async Task SeedClaimsForAdminRole()
        {
            var adminRole = await roleManager.FindByNameAsync(DefaultRoles.SuperAdmin.ToString());
            if (adminRole == null) return;

            var permissions = permissionGenerator.GenerateAllPermissions();
            foreach (var permission in permissions)
                await AddPermissionClaims(adminRole, permission);
        }

      

        public async Task AddPermissionClaims(IdentityRole role, string permission)
        {
            var allClaims = await roleManager.GetClaimsAsync(role);
            if (!allClaims.Any(c => c.Type == "Permission" && c.Value == permission))
                await roleManager.AddClaimAsync(role, new Claim("Permission", permission));

        }
    }
}
