using BackendMachineCode.Interface;
using BackendMachineCode.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BackendMachineCode.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUser _user;
        public UserController(IUser user)
        {
            _user = user;
        }
        [HttpGet]
        public async Task<IActionResult> Get()
        {
        var response=await _user.GetAll();
            return Ok(response);

        }
        [HttpPost]
        public async Task<IActionResult> Create(insertUserDto user)
        {
            var response = await _user.Create(user);
            return Ok(response);

        }
    }
}
