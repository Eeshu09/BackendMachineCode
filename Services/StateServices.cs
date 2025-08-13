using BackendMachineCode.DBContext;
using BackendMachineCode.Interface;
using BackendMachineCode.Models;
using Microsoft.EntityFrameworkCore;

namespace BackendMachineCode.Services
{
    public class StateServices : IState
    {
        private readonly UserContext _userContext;
        public StateServices(UserContext userContext)
        {
            _userContext = userContext;
        }

        public async Task<Response> GetAll()
        {
            Response response = new Response();
            try
            {
                var stateData = await _userContext.State.ToListAsync();
                if (stateData.Any())
                {
                    response.Status = "Success";
                    response.Message = "State Reterive Successfully";
                    response.Data = stateData;
                }
                else
                {
                    response.Status = "Success";
                    response.Message = "No state found ";
                    response.Data = new List<State>();
                }

            }
            catch (Exception ex)
            {
                response.Status = "Failed";
                response.Message = ex.Message;
            }
            return response;

        }
    }
}
