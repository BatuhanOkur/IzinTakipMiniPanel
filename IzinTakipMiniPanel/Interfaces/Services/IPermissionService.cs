using IzinTakipMiniPanel.DTOs;

namespace IzinTakipMiniPanel.Interfaces.Services
{
    public interface IPermissionService
    {
        Task<List<PermissionDto>> GetPermissionsAsync();
        Task<List<PermissionDto>> GetPermissionsAsync(bool confirmed);
        Task<List<PermissionDto>> GetPermissionsAsync(int userId);
        Task<List<PermissionDto>> GetPermissionsAsync(int userId, bool confirmed);
        Task<PermissionDto> GetPermissionAsync(int id);
        Task<int> AddPermissionAsync(PermissionDto permissionDto);
        Task UpdatePermissionAsync(PermissionDto permissionDto);
        Task DeletePermissionAsync(int id);

        Task<int> GetTotalPermissionDaysByUserIdAsync(int userId, int year);
        int CalculateWorkDay(DateTime start, DateTime end);

        Task<List<PermissionDto>> GetPermissionsFromUserAsync(string userName);
        Task<List<PermissionDto>> GetPermissionsFromDeptAsync(string departmentName);
        Task<List<PermissionDto>> GetPermissionsFromPermissionTypeAsync(string type);
        Task<List<PermissionDto>> GetPermissionsFromStartAsync(string date);
        Task<List<PermissionDto>> GetPermissionsFromEndAsync(string date);
        Task<List<PermissionDto>> GetFilteredPermissionsAsync(string filterField, string searchTerm);
    }
}
