using IzinTakipMiniPanel.Data;
using IzinTakipMiniPanel.Interfaces.Repository;
using IzinTakipMiniPanel.Models;

namespace IzinTakipMiniPanel.Repository
{
    public class PermissionRepository : GenericRepository<Permission>, IPermissionRepository
    {
        public PermissionRepository(AppDbContext context) : base(context)
        {
            
        }
    }
}
