using IzinTakipMiniPanel.DTOs;

namespace IzinTakipMiniPanel.Interfaces.Services
{
    public interface IUserService
    {
        Task<List<UserDto>> GetUsersAsync();
        Task<UserDto> GetUserAsync(int id);
        Task<int> AddUserAsync(UserDto userDto);
        Task UpdateUserAsync(UserDto userDto);
        Task DeleteUserAsync(int id);
        Task<UserDto> Login(string mail, string password);
        Task Register(UserRegisterDto dto);

        Task<UserDto> GetUserAsync(string mail);
    }
}
