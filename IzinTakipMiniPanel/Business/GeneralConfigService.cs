using IzinTakipMiniPanel.DTOs;
using IzinTakipMiniPanel.Interfaces.Repository;
using IzinTakipMiniPanel.Interfaces.Services;
using IzinTakipMiniPanel.Models;
using IzinTakipMiniPanel.Repository;
using Microsoft.EntityFrameworkCore;
using System.Security;
using System.Security.Cryptography;
using System.Text;

namespace IzinTakipMiniPanel.Business
{
    public class GeneralConfigService : IGeneralConfigService
    {
        private readonly IGeneralConfigRepository generalConfigRepository;

        public GeneralConfigService(IGeneralConfigRepository generalConfigRepository)
        {
            this.generalConfigRepository = generalConfigRepository;
        }


        public async Task<GeneralConfigDto> GetFirstConfigAsync()
        {
            var generalConfig = await generalConfigRepository.GetFirst();
            if(generalConfig == null)
            {
                return new GeneralConfigDto
                {
                    MaxPermissionDayPerYear = -1
                };
            }
            
            return new GeneralConfigDto
            {
                MaxPermissionDayPerYear = generalConfig.MaxPermissionDayPerYear,
            };

        }

        public async Task SaveOrUpdateAsync(GeneralConfigDto dto)
        {
            var existing = await generalConfigRepository.GetFirst();

            if (existing == null)
            {
                var entity = new GeneralConfig
                {
                    MaxPermissionDayPerYear = dto.MaxPermissionDayPerYear
                };

                await generalConfigRepository.AddAsync(entity);
            }
            else
            {
                existing.MaxPermissionDayPerYear = dto.MaxPermissionDayPerYear;
                await generalConfigRepository.UpdateAsync(existing);
            }
        }
    }
}
