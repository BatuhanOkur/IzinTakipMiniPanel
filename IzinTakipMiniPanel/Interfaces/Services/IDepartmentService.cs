using IzinTakipMiniPanel.DTOs;

namespace IzinTakipMiniPanel.Interfaces.Services
{
    public interface IDepartmentService
    {
        Task<List<DepartmentDto>> GetDepartmentsAsync();
        Task<DepartmentDto> GetDepartmentAsync(int id);
        Task<int> AddDepartmentAsync(DepartmentDto departmentDto);
        Task UpdateDepartmentAsync(DepartmentDto departmentDto);
        Task DeleteDepartmentAsync(int id);

        Task<bool> IsDepartmentNameExistsAsync(string name);
    }
}
