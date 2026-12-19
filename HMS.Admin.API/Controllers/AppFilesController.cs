using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HMS.Services.AppFileHandler;
using HMS.Settings.Enums;

namespace HMS.Admin.API.Controllers
{
    [Route("api/v{version:apiVersion}/Files")]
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
            int objectId, CancellationToken cancellationToken)
        {
            var file = await _appFileService.GetFileAsync(
                objectType,
                objectId);

            if (file == null)
                return NotFound();
            return File(
                file.Bytes,
                file.ContentType,
                file.FileName);
        }
    }
}

