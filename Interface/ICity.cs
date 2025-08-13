using BackendMachineCode.Models;

namespace BackendMachineCode.Interface
{
    public interface ICity
    {
        Task<Response> GetAll(Guid Id);
    }
}
