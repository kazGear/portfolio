using CSLib.Lib;
using Microsoft.AspNetCore.Mvc;
using WebApi.Public.ResponseDtos;
using WebApi.Public.Services;

namespace WebApi.Public.Controllers
{
    [ApiController]
    public class BodyMaterialsController : ControllerBase
    {
        private readonly ILogger<BodyMaterialsController> _logger;
        private readonly BodyMaterialsService _service;

        public BodyMaterialsController(BodyMaterialsService service, ILogger<BodyMaterialsController> logger)
        {
            _logger = logger;
            _service = service;
        }

        [HttpGet("/public/v1/bodyMaterials")]
        public async Task<IActionResult> Get()
        {
            IEnumerable<CodeRes> bodyMaterials = await _service.Get();
            return StatusCode(HttpStatus.OK, bodyMaterials);
        }
    }
}
