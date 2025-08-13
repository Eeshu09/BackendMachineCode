using BackendMachineCode.Models;

namespace BackendMachineCode.Interface
{
    public interface IState
    {
        Task<Response> GetAll();
    }
}
