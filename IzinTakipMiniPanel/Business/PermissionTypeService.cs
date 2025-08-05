using IzinTakipMiniPanel.DTOs;
using IzinTakipMiniPanel.Interfaces.Repository;
using IzinTakipMiniPanel.Interfaces.Services;
using IzinTakipMiniPanel.Models;
using System.Security;
using System.Security.Cryptography;
using System.Text;

namespace IzinTakipMiniPanel.Business
{
    public class PermissionTypeService : IPermissionTypeService
    {
        private readonly IPermissionTypeRepository permissionTypeRepository;

        public PermissionTypeService(IPermissionTypeRepository permissionTypeRepository)
        {
            this.permissionTypeRepository = permissionTypeRepository;
        }

        public async Task<int> AddPermissionTypeAsync(PermissionTypeDto permissionTypeDto)
        {
            if (permissionTypeDto == null)
                throw new ArgumentNullException(nameof(permissionTypeDto));

            var permissionType = new PermissionType
            {
                TypeName = permissionTypeDto.TypeName,
                WillBeDayCheck = permissionTypeDto.WillBeDayCheck,
            };

            return await permissionTypeRepository.AddAndReturnIdAsync(permissionType);
        }

        public async Task DeletePermissionTypeAsync(int id)
        {
            var permissionType = await permissionTypeRepository.GetByIdAsync(id);
            if (permissionType == null)
                throw new KeyNotFoundException($"İzin tipi bulunamadı: ID {id}");

            await permissionTypeRepository.DeleteAsync(permissionType);
        }


        public async Task<PermissionTypeDto> GetPermissionTypeAsync(int id)
        {
            var permissionType = await permissionTypeRepository.GetByIdAsync(id);
            if (permissionType == null) return null;

            return new PermissionTypeDto
            {
                Id = permissionType.Id,
                TypeName = permissionType.TypeName,
                WillBeDayCheck = permissionType.WillBeDayCheck
            };
        }

        public async  Task<List<PermissionTypeDto>> GetPermissionTypesAsync()
        {
            var permissionTypes = await permissionTypeRepository.GetAllAsync();
            return permissionTypes.Select(s => new PermissionTypeDto
            {
                Id= s.Id,
                TypeName = s.TypeName,
                WillBeDayCheck = s.WillBeDayCheck
            }).ToList();
        }

        public async Task UpdatePermissionTypeAsync(PermissionTypeDto permissionTypeDto)
        {
            var permissionType = await permissionTypeRepository.GetByIdAsync(permissionTypeDto.Id);
            if (permissionType == null)
                throw new KeyNotFoundException($"İzin tipi bulunamadı: ID {permissionTypeDto.Id}");

            permissionType.TypeName = permissionTypeDto.TypeName;
            permissionType.WillBeDayCheck = permissionTypeDto.WillBeDayCheck;
            permissionType.UpdateDate = DateTime.Now;

            await permissionTypeRepository.UpdateAsync(permissionType);
        }

    }
}
