using BackendMachineCode.DBContext;
using BackendMachineCode.Interface;
using BackendMachineCode.Models;
using Microsoft.EntityFrameworkCore;

namespace BackendMachineCode.Services
{
    public class CityService : ICity
    {
        private readonly UserContext _userContext;
        public CityService(UserContext userContext)
        {
            _userContext = userContext;
        }

        public  async Task<Response> GetAll(Guid StateId)
        {
            Response response = new Response();
            try
            {
                var cityData = await _userContext.City
                .Where(x => x.StateId == StateId)
                .Select(c => new CityDto
                {
                    Id = c.Id,
                    Name = c.Name
                })
                .ToListAsync();
                if(cityData.Any())
                {
                    response.Status = "Success";
                    response.Message = "City Reterive Successfully";
                    response.Data = cityData;
                }
                else
                {
                    response.Status = "Success";
                    response.Message = "No cities found for the given state.";
                    response.Data = new List<City>();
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
