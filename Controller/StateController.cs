using BackendMachineCode.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BackendMachineCode.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class StateController : ControllerBase
    {
        private readonly IState _state;
        public StateController(IState state)
        {
            _state = state;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var response=await _state.GetAll();
            return Ok(response);
        }
    }
}
