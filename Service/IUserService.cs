using DTO;
using Entity;
using Entity.Models;

namespace Service
{
    public interface IUserService
    {
        Task<IEnumerable<User>> Get();
        Task<User> Get(int id);
        Task<User> Post(UserloginDTO UserloginDTO);
        Task<User> Post(User user);
        Task<bool> Put(int id, User userToUpdate);
    }
}