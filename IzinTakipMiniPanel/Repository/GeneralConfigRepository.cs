using IzinTakipMiniPanel.Data;
using IzinTakipMiniPanel.Interfaces.Repository;
using IzinTakipMiniPanel.Models;
using Microsoft.EntityFrameworkCore;

namespace IzinTakipMiniPanel.Repository
{
    public class GeneralConfigRepository : GenericRepository<GeneralConfig>, IGeneralConfigRepository
    {
        
        public GeneralConfigRepository(AppDbContext context) : base(context)
        {            ;
        }

        public async Task<GeneralConfig> GetFirst()
        {
            return await dbSet.FirstOrDefaultAsync();
        }
    }
}
