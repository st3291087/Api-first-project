using Entity;
using Entity.Models;
using DTO;
namespace Repository
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> Get();
        Task<User> Get(int id);
        Task<User> Post(UserloginDTO UserloginDTO);
        Task<User> Post(User user);
        Task<bool> Put(int id, User userToUpdate);
    }
}