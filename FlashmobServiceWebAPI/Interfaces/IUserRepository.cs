using FlashmobServiceWebAPI.Models;

namespace FlashmobServiceWebAPI.Interfaces
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User> GetByEmailAsync(string email);
    }
}