using BackendMachineCode.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BackendMachineCode.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class CityController : ControllerBase
    {
        private readonly ICity _city;
        public CityController(ICity city)
        {
            _city = city;
        }
        [HttpGet("{stateId}")]
        public async Task<IActionResult> Get(Guid stateId)
        {
            var response = await _city.GetAll(stateId);
            return Ok(response);
        }

    }
}
