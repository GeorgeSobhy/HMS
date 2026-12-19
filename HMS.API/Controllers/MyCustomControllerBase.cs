using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HMS.API.Controllers
{
    [ApiController]
    [ApiVersion("0.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [AllowAnonymous]
    public abstract class MyCustomControllerBase : ControllerBase
    {
    }
}