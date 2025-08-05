using IzinTakipMiniPanel.Data;
using IzinTakipMiniPanel.Interfaces.Repository;
using IzinTakipMiniPanel.Models;

namespace IzinTakipMiniPanel.Repository
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context)
        {
        }
    }
}
