using CSLib.Lib;
using Microsoft.AspNetCore.Mvc;
using WebApi.Public.ResponseDtos;
using WebApi.Public.Services;

namespace WebApi.Public.Controllers
{
    [ApiController]
    public class MakersController : ControllerBase
    {
        private readonly ILogger<MakersController> _logger;
        private readonly MakersService _service;

        public MakersController(MakersService service, ILogger<MakersController> logger)
        {
            _logger = logger;
            _service = service;
        }

        [HttpGet("/public/v1/makers")]
        public async Task<IActionResult> Get()
        {
            IEnumerable<CodeRes> makers = await _service.Get();
            return StatusCode(HttpStatus.OK, makers);
        }
    }
}
