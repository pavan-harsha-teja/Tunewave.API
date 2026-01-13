using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tunewave.API.DTOs;
using Tunewave.API.Helpers;

namespace Tunewave.API.Controllers
{
    [ApiController]
    [Route("api/file")]
    [Authorize]
    public class FileController : ControllerBase
    {
        private readonly IFileUploadHelper _fileUploadHelper;

        public FileController(IFileUploadHelper fileUploadHelper)
        {
            _fileUploadHelper = fileUploadHelper;
        }

        [HttpPost("upload-pan")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadPan([FromForm] PanUploadRequest request)
        {
            if (request.File == null || request.File.Length == 0)
                return BadRequest("PAN file is required");

            try
            {
                var path = await _fileUploadHelper.SavePanCardAsync(request.File);

                return Ok(new
                {
                    message = "PAN uploaded successfully",
                    filePath = path
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "File upload failed",
                    details = ex.Message
                });
            }
        }
    }
}
