using HMS.Data.ApplicationContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace HMS.Services.Seeding
{
    public class PermissionGenerator
    {
        private readonly HMSDbContext _context;
        public PermissionGenerator(HMSDbContext context)
        {
            _context = context;
        }
        public static List<string> GeneratePermissionsList(string module)
        {
            return new List<string>()
            {
                $"Permissions.{module}.View",
                $"Permissions.{module}.Create",
                $"Permissions.{module}.Edit",
                $"Permissions.{module}.Delete"
            };
        }

        public List<string> GenerateAllPermissions()
        {
            var allPermissions = new List<string>();

            var entities = _context.Model.GetEntityTypes()
                .Where(e => e.ClrType.Namespace != null &&
                           !e.ClrType.Namespace.StartsWith("Microsoft.AspNetCore.Identity"))
                .Select(e => e.ClrType.Name)
                .ToList();

            foreach (var entity in entities)
                allPermissions.AddRange(GeneratePermissionsList(entity));
            allPermissions.AddRange(
                new List<string> { 
                    "Permission.Reports.View",
                    "Permission.User.View",
                    "Permission.User.Create",
                    "Permission.User.Edit",
                    "Permission.User.Delete",
                    "Permission.Role.View",
                    "Permission.Role.Edit",
                    "Permission.Role.Delete",
                    "Permission.Role.Create"
                }
                );
            return allPermissions;
        }
    }


}
