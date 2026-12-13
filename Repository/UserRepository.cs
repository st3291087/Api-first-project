using DTO;
using Entity;
using Entity.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Text.Json;



namespace Repository
{
    public class UserRepository : IUserRepository
    {
       
        Project_APIContext _dbContext;
        public UserRepository(Project_APIContext dbContext)
        {
            _dbContext=dbContext;
        }
        //public Project_APIContext Get()
        //{
        //    return _dbContext;
        //}
        public async Task<IEnumerable<User>> Get()
        {

            return await _dbContext.Users.ToListAsync();
        }

        public async Task<User> Get(int id)
        {

            return await _dbContext.Users.FindAsync(id);
        }

        public async Task<User> Post(User user)
        {
            await _dbContext.Users.AddAsync(user);
            await _dbContext.SaveChangesAsync();
            return user;
        }

        public async Task<User> Post(UserloginDTO UserloginDTO)
        {
            return await _dbContext.Users.Where(user => user.Email == UserloginDTO.Email && user.Password == UserloginDTO.Password).FirstOrDefaultAsync();
            

        }
        public async Task<bool> Put(int id, User userToUpdate)
        {
            User? existingUser = await _dbContext.Users.FindAsync(id);
            if (existingUser == null)
                return false;

            userToUpdate.Id = id;
            _dbContext.Entry(existingUser).CurrentValues.SetValues(userToUpdate);
            await _dbContext.SaveChangesAsync();
            return true;
        }

    }
}
