using IzinTakipMiniPanel.DTOs;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace IzinTakipMiniPanel.ViewModels
{
    public class UserEditViewModel
    {
        public UserDto User { get; set; } = new(); // null'a karşı koruma
        public SelectList Departments { get; set; }
        public SelectList UserTypes { get; set; }
    }
}
