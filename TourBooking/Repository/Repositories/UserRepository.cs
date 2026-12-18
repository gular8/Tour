using Domain.Models;
using Repository.Repositories.IRepositories;

namespace Repository.Repositories
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        public UserRepository() : base(new Data.AppDbContext())
        {
        }
    }
}