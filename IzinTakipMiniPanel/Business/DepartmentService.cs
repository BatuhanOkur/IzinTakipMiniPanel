using IzinTakipMiniPanel.DTOs;
using IzinTakipMiniPanel.Interfaces.Repository;
using IzinTakipMiniPanel.Interfaces.Services;
using IzinTakipMiniPanel.Models;
using System.Security;
using System.Security.Cryptography;
using System.Text;

namespace IzinTakipMiniPanel.Business
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository departmentRepository;

        public DepartmentService(IDepartmentRepository departmentRepository)
        {
            this.departmentRepository = departmentRepository;
        }

        public async Task<int> AddDepartmentAsync(DepartmentDto departmentDto)
        {
            if (departmentDto == null)
                throw new ArgumentNullException(nameof(departmentDto));

            var department = new Department
            {
                DepartmentName = departmentDto.DepartmentName
            };

            return await departmentRepository.AddAndReturnIdAsync(department);
        }

        public async Task DeleteDepartmentAsync(int id)
        {
            var department = await departmentRepository.GetByIdAsync(id);
            if (department == null)
                throw new KeyNotFoundException($"Departman bulunamadı: ID {id}");

            await departmentRepository.DeleteAsync(department);
        }

        public async Task<DepartmentDto> GetDepartmentAsync(int id)
        {
            var department = await departmentRepository.GetByIdAsync(id);
            if (department == null) return null;

            return new DepartmentDto
            {
                Id = department.Id,
                DepartmentName= department.DepartmentName,
            };
        }

        public async Task<List<DepartmentDto>> GetDepartmentsAsync()
        {
            var departments = await departmentRepository.GetAllAsync();
            return departments.Select(s => new DepartmentDto
            {
                Id = s.Id,  
                DepartmentName = s.DepartmentName,
            }).ToList();
        }

        public async Task UpdateDepartmentAsync(DepartmentDto departmentDto)
        {
            var department = await departmentRepository.GetByIdAsync(departmentDto.Id);
            if (department == null)
                throw new KeyNotFoundException($"Departman bulunamadı: ID {departmentDto.Id}");

            department.DepartmentName = departmentDto.DepartmentName;
            department.UpdateDate = DateTime.Now;

            await departmentRepository.UpdateAsync(department);
        }

        public async Task<bool> IsDepartmentNameExistsAsync(string name)
        {
            var list = await departmentRepository.GetByConditionAsync(x => x.DepartmentName == name);
            return list.Any();
        }
    }
}
