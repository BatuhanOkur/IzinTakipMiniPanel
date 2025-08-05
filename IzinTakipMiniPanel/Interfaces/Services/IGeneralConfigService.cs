using IzinTakipMiniPanel.DTOs;

namespace IzinTakipMiniPanel.Interfaces.Services
{
    public interface IGeneralConfigService
    {
        Task SaveOrUpdateAsync(GeneralConfigDto generalConfigDto);
        Task<GeneralConfigDto> GetFirstConfigAsync();
    }
}
