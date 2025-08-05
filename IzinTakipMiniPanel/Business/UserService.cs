using IzinTakipMiniPanel.DTOs;
using IzinTakipMiniPanel.Interfaces.Repository;
using IzinTakipMiniPanel.Interfaces.Services;
using IzinTakipMiniPanel.Models;
using System.Security;
using System.Security.Cryptography;
using System.Text;

namespace IzinTakipMiniPanel.Business
{
    public class UserService : IUserService
    {
        private readonly IUserRepository userRepository;

        public UserService(IUserRepository userRepository)
        {
            this.userRepository = userRepository;
        }

        public async Task<int> AddUserAsync(UserDto userDto)
        {
            if (userDto == null)
                throw new ArgumentNullException(nameof(userDto));

            var user = new User
            {
                Name = userDto.Name,
                Surname = userDto.Surname,
                DepartmentId = userDto.DepartmentId,
                Mail = userDto.Mail,
                Password = HashPassword(userDto.Password),
                UserType = userDto.UserType
            };

            return await userRepository.AddAndReturnIdAsync(user);
        }

        public async Task DeleteUserAsync(int id)
        {
            var user = await userRepository.GetByIdAsync(id);
            if (user == null)
                throw new KeyNotFoundException($"Kullanıcı bulunamadı: ID {id}");

            await userRepository.DeleteAsync(user);
        }

        public async Task<UserDto> GetUserAsync(int id)
        {
            var user = await userRepository.GetByIdAsync(id);
            if (user == null) return null;

            return new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Surname = user.Surname,
                DepartmentId = user.DepartmentId,
                Mail = user.Mail,
                Password = user.Password,
                UserType = user.UserType
            };
        }

        public async Task<List<UserDto>> GetUsersAsync()
        {
            var users = await userRepository.GetAllAsync();
            return users.Select(s => new UserDto
            {
                Id = s.Id,
                Name = s.Name,
                Surname = s.Surname,
                DepartmentId = s.DepartmentId,
                Mail = s.Mail,
                Password = s.Password,
                UserType = s.UserType,
                CreateDate = s.CreateDate,
                UpdateDate = s.UpdateDate
            }).ToList();
        }

        public async Task UpdateUserAsync(UserDto userDto)
        {
            var user = await userRepository.GetByIdAsync(userDto.Id);
            if (user == null)
                throw new KeyNotFoundException($"Kullanıcı bulunamadı: ID {userDto.Id}");

            user.Name = userDto.Name;
            user.Surname = userDto.Surname;
            user.DepartmentId = userDto.DepartmentId;
            user.Mail = userDto.Mail;
            user.Password = userDto.Password;
            user.UpdateDate = DateTime.Now;

            await userRepository.UpdateAsync(user);
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password);
                var hash = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }

        public async Task<UserDto> Login(string mail, string password)
        {
            List<User> userList = await userRepository.GetByConditionAsync(x => x.Mail == mail && x.Password == HashPassword(password));
            if(userList.Count == 0) return null;
            
            return new UserDto()
            {
                Id = userList[0].Id,
                Mail = mail,
                Password = HashPassword(password),
                Name = userList[0].Name,
                Surname = userList[0].Surname,
                DepartmentId = userList[0].DepartmentId,
                UserType = userList[0].UserType,
                CreateDate = userList[0].CreateDate,
                UpdateDate = userList[0].UpdateDate
            };
        }

        public async Task Register(UserRegisterDto dto)
        {
            await AddUserAsync(new UserDto()
            {
                Name = dto.Name,
                Surname = dto.Surname,
                Mail = dto.Mail,
                Password = dto.Password,
                UserType = Constants.UserConstants.UserType.Normal
            });
        }

        public async Task<UserDto> GetUserAsync(string mail)
        {
            List<User> userList = await userRepository.GetByConditionAsync(x => x.Mail == mail);
            if (userList.Count == 0) return null;

            return new UserDto()
            {
                Id = userList[0].Id,
                Mail = mail,
                Password = userList[0].Password,
                Name = userList[0].Name,
                Surname = userList[0].Surname,
                DepartmentId = userList[0].DepartmentId,
                UserType = userList[0].UserType,
                CreateDate = userList[0].CreateDate,
                UpdateDate = userList[0].UpdateDate
            };
        }
    }
    
}
