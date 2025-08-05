using IzinTakipMiniPanel.Models;

namespace IzinTakipMiniPanel.Interfaces.Repository
{
    public interface IGeneralConfigRepository : IGenericRepository<GeneralConfig>
    {
        Task<GeneralConfig> GetFirst();
    }
}
