using AutoMapper;
using BackendMachineCode.DBContext;
using BackendMachineCode.Interface;

using BackendMachineCode.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.AccessControl;

namespace BackendMachineCode.Services
{
    public class UserServices : IUser
    {
        private readonly UserContext _userContext;
        private readonly IMapper _mapper;

        public UserServices(UserContext userContext,IMapper mapper)
        {
            _userContext = userContext;
            _mapper = mapper;
        }
        public async Task<Response> Create(insertUserDto user)
        {
            Response response= new Response();
            try
            {
                var mappedData=_mapper.Map<User>(user);
                var userData = await _userContext.User.AddAsync(mappedData);
                await _userContext.SaveChangesAsync();
                response.Status = "Success";
                response.Message = "User Addedd Successfully";

            }
            catch (Exception ex)
            {
                response.Status = "Failed";
                response.Message = ex.Message;
            }
            return response;
            
        }

        public async Task<Response> GetAll()
        {
            Response response = new Response();
            try
            {
                var userData = await _userContext.User
                    .Include(u => u.State)
                    .Include(u => u.City)
                    .ToListAsync();

                if (userData.Any())
                {
                    response.Status = "Success";
                    response.Message = "User retrieved successfully";
                    response.Data = userData.Select(x => new UserDto
                    {
                        Name = x.Name,
                        Email = x.Email,
                        PhotoPath = x.PhotoPath,
                        Gender = x.Gender,
                        StateName = x.State?.Name ?? "",
                        CityName = x.City?.Name ?? "" 
                    }).ToList();
                }
                else
                {
                    response.Status = "Success";
                    response.Message = "No User Found";
                    response.Data = new List<UserDto>();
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
