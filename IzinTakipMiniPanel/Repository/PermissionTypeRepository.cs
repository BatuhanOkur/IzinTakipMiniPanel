using IzinTakipMiniPanel.Data;
using IzinTakipMiniPanel.Interfaces.Repository;
using IzinTakipMiniPanel.Models;

namespace IzinTakipMiniPanel.Repository
{
    public class PermissionTypeRepository : GenericRepository<PermissionType>, IPermissionTypeRepository
    {
        public PermissionTypeRepository(AppDbContext context) : base(context)
        {
            
        }
    }
}
