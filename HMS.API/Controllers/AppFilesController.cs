using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HMS.Services.AppFileHandler;
using HMS.Settings.Enums;

namespace HMS.API.Controllers
{
    [Route("api/v{version:apiVersion}/files")]
    public class AppFilesController : MyCustomControllerBase
    {
        private readonly IAppFileService _appFileService;

        public AppFilesController(IAppFileService appFileService)
        {
            _appFileService = appFileService;
        }

        [HttpGet("{objectType}/{objectId:int}")]
        [AllowAnonymous]
        public async Task<IActionResult> Get(
            AppFileType objectType,
            int objectId)
        {
            var file = await _appFileService.GetFileAsync(
                objectType,
                objectId);

            if (file == null)
                return NotFound();
            Response.Headers.CacheControl = "public,max-age=86400";
            return File(
                file.Bytes,
                file.ContentType,
                file.FileName);
        }
    }
}

