using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HMS.Settings.Enums;

namespace HMS.Admin.API.Controllers

{
    [ApiController]
    [ApiVersion("0.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Authorize(Roles = nameof(DefaultRoles.SuperAdmin))]
    public abstract class MyCustomControllerBase : ControllerBase
    {
    }
}