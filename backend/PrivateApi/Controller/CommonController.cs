using Repository.Common;
using CSLib.Lib;
using Microsoft.AspNetCore.Mvc;

namespace PrivateApi.Controller
{
    [ApiController]
    public class CommonController : ControllerBase
    {
        private readonly CommonRepository _repository;

        public CommonController(CommonRepository repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// 画像ファイルアップロード
        /// </summary>
        [HttpPut("api/common/imgUpload")]
        public async Task<IActionResult> UploadImage([FromForm] IFormFile? image,
                                                     [FromForm] string? loginId
        ) {
            if (image == null || image.Length == 0)
                return StatusCode(HttpStatus.BadRequest, Message.Create("No file uploaded."));

            if (string.IsNullOrEmpty(loginId))
                return StatusCode(HttpStatus.BadRequest);

            // 画像のバイナリ化
            using (MemoryStream ms = new MemoryStream())
            {
                await image.CopyToAsync(ms);
                byte[] imageByte = ms.ToArray();
                string imageBASE64 = Convert.ToBase64String(imageByte);

                await _repository.UpdateImage(loginId, imageBASE64);
            }
            return StatusCode(HttpStatus.OK, Message.Create("Image upload success."));
        }

        [HttpGet("api/common/FetchElementCode")]
        public async Task<IActionResult> FetchElementCode()
        {
            IEnumerable<CodeRow> result = await _repository.FetchElementCode();
            return StatusCode(HttpStatus.OK, result);
        }
    }
}
