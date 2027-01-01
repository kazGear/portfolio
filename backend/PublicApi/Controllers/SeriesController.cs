using CSLib.Lib;
using Microsoft.AspNetCore.Mvc;
using PublicApi.RequestDtos;
using PublicApi.ResponseDtos;
using PublicApi.Services;

namespace PublicApi.Controllers
{
    [ApiController]
    public class SeriesController : ControllerBase
    {
        private readonly ILogger<SeriesController> _logger;
        private readonly SeriesService _service;

        public SeriesController(SeriesService service, ILogger<SeriesController> logger)
        {
            _logger = logger;
            _service = service;
        }

        [HttpGet("/public/v1/series")]
        public async Task<IActionResult> Get([FromQuery] SeriesRequest req)
        {
            IEnumerable<CodeResponse> colors = await _service.Get(req);
            return StatusCode(HttpStatus.OK, colors);
        }
    }
}
