using IzinTakipMiniPanel.DTOs;

namespace IzinTakipMiniPanel.Interfaces.Services
{
    public interface IPermissionTypeService
    {
        Task<List<PermissionTypeDto>> GetPermissionTypesAsync();
        Task<PermissionTypeDto> GetPermissionTypeAsync(int id);
        Task<int> AddPermissionTypeAsync(PermissionTypeDto permissionTypeDto);
        Task UpdatePermissionTypeAsync(PermissionTypeDto permissionTypeDto);
        Task DeletePermissionTypeAsync(int id);
    }
}
