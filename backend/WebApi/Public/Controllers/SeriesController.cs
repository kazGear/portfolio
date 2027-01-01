using CSLib.Lib;
using Microsoft.AspNetCore.Mvc;
using WebApi.Public.RequestDtos;
using WebApi.Public.ResponseDtos;
using WebApi.Public.Services;

namespace WebApi.Public.Controllers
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
        public async Task<IActionResult> Get([FromQuery] SeriesReq req)
        {
            IEnumerable<CodeRes> colors = await _service.Get(req);
            return StatusCode(HttpStatus.OK, colors);
        }
    }
}
