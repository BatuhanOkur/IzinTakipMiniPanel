using Humanizer;
using IzinTakipMiniPanel.DTOs;
using IzinTakipMiniPanel.Interfaces.Repository;
using IzinTakipMiniPanel.Interfaces.Services;
using IzinTakipMiniPanel.Models;
using System.Linq;
using System.Security;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Text;

namespace IzinTakipMiniPanel.Business
{
    public class PermissionService : IPermissionService
    {
        private readonly IPermissionRepository permissionRepository;

        public PermissionService(IPermissionRepository permissionRepository, IGeneralConfigService generalConfigService)
        {
            this.permissionRepository = permissionRepository;
        }

        public async Task<int> AddPermissionAsync(PermissionDto permissionDto)
        {
            if (permissionDto == null)
                throw new ArgumentNullException(nameof(permissionDto));

            var permission = new Permission
            {
                UserId = permissionDto.UserId,
                PermissionTypeId = permissionDto.PermissionTypeId,
                StartDate = permissionDto.StartDate,
                EndDate = permissionDto.EndDate,
                isConfirmed = false
            };

            return await permissionRepository.AddAndReturnIdAsync(permission);
        }

        public async Task DeletePermissionAsync(int id)
        {
            var permission = await permissionRepository.GetByIdAsync(id);
            if (permission == null)
                throw new KeyNotFoundException($"İzin kaydı bulunamadı: ID {id}");

            await permissionRepository.DeleteAsync(permission);
        }        

        public async Task<List<PermissionDto>> GetPermissionsAsync()
        {
            var permissions = await permissionRepository.GetAllAsync();
            return permissions.Select(s => new PermissionDto
            {
                Id=s.Id,
                UserId = s.UserId,
                PermissionTypeId = s.PermissionTypeId,
                StartDate = s.StartDate,
                EndDate = s.EndDate,
                isConfirmed = s.isConfirmed,
                CreateDate = s.CreateDate,
                UpdateDate = s.UpdateDate,
            }).ToList();
        }

        public async Task UpdatePermissionAsync(PermissionDto permissionDto)
        {
            var permission = await permissionRepository.GetByIdAsync(permissionDto.Id);
            if (permission == null)
                throw new KeyNotFoundException($"İzin kaydı bulunamadı: ID {permissionDto.Id}");

            permission.UserId = permissionDto.UserId;
            permission.PermissionTypeId = permissionDto.PermissionTypeId;
            permission.StartDate = permissionDto.StartDate;
            permission.EndDate = permissionDto.EndDate;
            permission.isConfirmed = permissionDto.isConfirmed;
            permission.UpdateDate = DateTime.Now;


            await permissionRepository.UpdateAsync(permission);
        }
        public async Task<PermissionDto> GetPermissionAsync(int id)
        {
            var permission = await permissionRepository.GetByIdAsync(id);
            if (permission == null) return null;

            return new PermissionDto
            {
                Id = permission.Id,
                UserId = permission.UserId,
                PermissionTypeId = permission.PermissionTypeId,
                StartDate = permission.StartDate,
                EndDate = permission.EndDate,
                isConfirmed = permission.isConfirmed,
                CreateDate = permission.CreateDate,
                UpdateDate = permission.UpdateDate,
            };
        }

        public async Task<List<PermissionDto>> GetPermissionsAsync(int userId)
        {
            var permissions = await permissionRepository.GetByConditionAsync(x => x.UserId == userId);

            return permissions.Select(s => new PermissionDto
            {
                Id = s.Id,
                UserId = s.UserId,
                PermissionTypeId = s.PermissionTypeId,
                StartDate = s.StartDate,
                EndDate = s.EndDate,
                isConfirmed = s.isConfirmed,
                CreateDate = s.CreateDate,
                UpdateDate = s.UpdateDate,
            }).ToList();

        }

        public async Task<List<PermissionDto>> GetPermissionsAsync(int userId, bool confirmed)
        {
            var permissions = await permissionRepository.GetByConditionAsync(x => x.UserId == userId && x.isConfirmed == confirmed);

            return permissions.Select(s => new PermissionDto
            {
                Id = s.Id,
                UserId = s.UserId,
                PermissionTypeId = s.PermissionTypeId,
                StartDate = s.StartDate,
                EndDate = s.EndDate,
                isConfirmed = s.isConfirmed,
                CreateDate = s.CreateDate,
                UpdateDate = s.UpdateDate,
            }).ToList();

        }

        public async Task<List<PermissionDto>> GetPermissionsAsync(bool confirmed)
        {
            var permissions = await permissionRepository.GetByConditionAsync(x => x.isConfirmed == confirmed);

            return permissions.Select(s => new PermissionDto
            {
                Id = s.Id,
                UserId = s.UserId,
                PermissionTypeId = s.PermissionTypeId,
                StartDate = s.StartDate,
                EndDate = s.EndDate,
                isConfirmed = s.isConfirmed,
                CreateDate = s.CreateDate,
                UpdateDate = s.UpdateDate,
            }).ToList();

        }


        public int CalculateWorkDay(DateTime start, DateTime end)
        {
            int workDay = 0;
            for (var dt = start.Date; dt <= end.Date; dt = dt.AddDays(1))
            {
                if (dt.DayOfWeek != DayOfWeek.Saturday && dt.DayOfWeek != DayOfWeek.Sunday)
                    workDay++;
            }
            return workDay;
        }

        public async Task<int> GetTotalPermissionDaysByUserIdAsync(int userId, int year)
        {
            var permissions = await permissionRepository.GetByConditionAsync(x =>
                x.UserId == userId &&
                x.StartDate.Year == year &&
                x.isConfirmed);

            int totalDays = permissions.Sum(p =>
                (p.EndDate.Date - p.StartDate.Date).Days + 1);

            return totalDays;
        }
        
        public async Task<List<PermissionDto>> GetFilteredPermissionsAsync(string filterField, string searchTerm)
        {
            if(searchTerm == null)
            {
                var permissions = await permissionRepository.GetByConditionAsync(x => !x.isConfirmed);

                return permissions.Select(s => new PermissionDto
                {
                    Id = s.Id,
                    UserId = s.UserId,
                    PermissionTypeId = s.PermissionTypeId,
                    StartDate = s.StartDate,
                    EndDate = s.EndDate,
                    isConfirmed = s.isConfirmed,
                    CreateDate = s.CreateDate,
                    UpdateDate = s.UpdateDate,
                }).ToList();
            }

            if (filterField == "User")
            {
                return await GetPermissionsFromUserAsync(searchTerm);
            }
            else if (filterField == "Department")
            {
                return await GetPermissionsFromDeptAsync(searchTerm);
            }
            else if (filterField == "PermissionType")
            {
                return await GetPermissionsFromPermissionTypeAsync(searchTerm);
            }
            else if (filterField == "StartDate")
            {
                return await GetPermissionsFromStartAsync(searchTerm);
            }
            else if (filterField == "EndDate")
            {
                return await GetPermissionsFromStartAsync(searchTerm);
            }
            else 
            {
                var permissions = await permissionRepository.GetByConditionAsync(x => !x.isConfirmed);

                return permissions.Select(s => new PermissionDto
                {
                    Id = s.Id,
                    UserId = s.UserId,
                    PermissionTypeId = s.PermissionTypeId,
                    StartDate = s.StartDate,
                    EndDate = s.EndDate,
                    isConfirmed = s.isConfirmed,
                    CreateDate = s.CreateDate,
                    UpdateDate = s.UpdateDate,
                }).ToList();
            }
        }


        public async Task<List<PermissionDto>> GetPermissionsFromUserAsync(string userName)
        {
            var permissions = await permissionRepository.GetByConditionAsync(x => (x.User.Name + " " + x.User.Surname).Contains(userName) && !x.isConfirmed);

            return permissions.Select(s => new PermissionDto
            {
                Id = s.Id,
                UserId = s.UserId,
                PermissionTypeId = s.PermissionTypeId,
                StartDate = s.StartDate,
                EndDate = s.EndDate,
                isConfirmed = s.isConfirmed,
                CreateDate = s.CreateDate,
                UpdateDate = s.UpdateDate,
            }).ToList();
        }

        public async Task<List<PermissionDto>> GetPermissionsFromDeptAsync(string departmentName)
        {

            var permissions = await permissionRepository.GetByConditionAsync(x => x.User.Department.DepartmentName.Contains(departmentName) && !x.isConfirmed);

            return permissions.Select(s => new PermissionDto
            {
                Id = s.Id,
                UserId = s.UserId,
                PermissionTypeId = s.PermissionTypeId,
                StartDate = s.StartDate,
                EndDate = s.EndDate,
                isConfirmed = s.isConfirmed,
                CreateDate = s.CreateDate,
                UpdateDate = s.UpdateDate,
            }).ToList();
        }

        public async Task<List<PermissionDto>> GetPermissionsFromPermissionTypeAsync(string type)
        {

            var permissions = await permissionRepository.GetByConditionAsync(x => x.PermissionType.TypeName.Contains(type) && !x.isConfirmed);

            return permissions.Select(s => new PermissionDto
            {
                Id = s.Id,
                UserId = s.UserId,
                PermissionTypeId = s.PermissionTypeId,
                StartDate = s.StartDate,
                EndDate = s.EndDate,
                isConfirmed = s.isConfirmed,
                CreateDate = s.CreateDate,
                UpdateDate = s.UpdateDate,
            }).ToList();
        }


        public async Task<List<PermissionDto>> GetPermissionsFromStartAsync(string date)
        {
            DateTime dateTime;

            if(DateTime.TryParse(date, out dateTime))
            {
                var permissions = await permissionRepository.GetByConditionAsync(x => x.StartDate == Convert.ToDateTime(date) && !x.isConfirmed);

                return permissions.Select(s => new PermissionDto
                {
                    Id = s.Id,
                    UserId = s.UserId,
                    PermissionTypeId = s.PermissionTypeId,
                    StartDate = s.StartDate,
                    EndDate = s.EndDate,
                    isConfirmed = s.isConfirmed,
                    CreateDate = s.CreateDate,
                    UpdateDate = s.UpdateDate,
                }).ToList();
            }
            else
            {
                var permissions = await permissionRepository.GetByConditionAsync(x => !x.isConfirmed);
                return permissions.Select(s => new PermissionDto
                {
                    Id = s.Id,
                    UserId = s.UserId,
                    PermissionTypeId = s.PermissionTypeId,
                    StartDate = s.StartDate,
                    EndDate = s.EndDate,
                    isConfirmed = s.isConfirmed,
                    CreateDate = s.CreateDate,
                    UpdateDate = s.UpdateDate,
                }).ToList();
            }
        }

        public async Task<List<PermissionDto>> GetPermissionsFromEndAsync(string date)
        {

            DateTime dateTime;

            if (DateTime.TryParse(date, out dateTime))
            {
                var permissions = await permissionRepository.GetByConditionAsync(x => x.EndDate == Convert.ToDateTime(date) && !x.isConfirmed);

                return permissions.Select(s => new PermissionDto
                {
                    Id = s.Id,
                    UserId = s.UserId,
                    PermissionTypeId = s.PermissionTypeId,
                    StartDate = s.StartDate,
                    EndDate = s.EndDate,
                    isConfirmed = s.isConfirmed,
                    CreateDate = s.CreateDate,
                    UpdateDate = s.UpdateDate,
                }).ToList();
            }
            else
            {
                var permissions = await permissionRepository.GetByConditionAsync(x => !x.isConfirmed);
                return permissions.Select(s => new PermissionDto
                {
                    Id = s.Id,
                    UserId = s.UserId,
                    PermissionTypeId = s.PermissionTypeId,
                    StartDate = s.StartDate,
                    EndDate = s.EndDate,
                    isConfirmed = s.isConfirmed,
                    CreateDate = s.CreateDate,
                    UpdateDate = s.UpdateDate,
                }).ToList();
            }
        }

    }
}
