using AutoMapper;
using BackendMachineCode.Models;

namespace BackendMachineCode.Mapper
{
    public class UserMapper : Profile
    {
        public UserMapper() {

            CreateMap<User, insertUserDto>().ReverseMap();
        }
    }
}
