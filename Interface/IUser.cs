using BackendMachineCode.Models;

namespace BackendMachineCode.Interface
{
    public interface IUser
    {
        Task<Response> GetAll();
        Task<Response> Create(insertUserDto user);
    }
}
