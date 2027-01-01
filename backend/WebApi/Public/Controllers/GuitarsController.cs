using CSLib.Lib;
using Microsoft.AspNetCore.Mvc;
using WebApi.Public.RequestDtos;
using WebApi.Public.ResponseDtos;
using WebApi.Public.Services;

namespace WebApi.Public.Controllers
{
    [ApiController]
    public class GuitarsController : ControllerBase
    {
        private readonly ILogger<GuitarsController> _logger;
        private readonly GuitarsService _service;

        public GuitarsController(GuitarsService service, ILogger<GuitarsController> logger)
        {
            _logger = logger;
            _service = service;
        }

        [HttpGet("/public/v1/guitars")]
        public async Task<IActionResult> Get([FromQuery] GuitarsReq req)
        {
            GuitarsRes guitars = await _service.Get(req);
            return StatusCode(HttpStatus.OK, guitars);
        }
    }
}
