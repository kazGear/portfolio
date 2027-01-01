using CSLib.Lib;
using Microsoft.AspNetCore.Mvc;
using PublicApi.ResponseDtos;
using PublicApi.Services;

namespace PublicApi.Controllers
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
            IEnumerable<CodeResponse> bodyMaterials = await _service.Get();
            return StatusCode(HttpStatus.OK, bodyMaterials);
        }
    }
}
