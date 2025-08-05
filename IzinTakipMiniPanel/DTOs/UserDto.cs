using System.ComponentModel.DataAnnotations;
using static IzinTakipMiniPanel.Constants.UserConstants;

namespace IzinTakipMiniPanel.DTOs
{
    public class UserDto : BaseDto
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Mail { get; set; }
        public string Password { get; set; }

        public int? DepartmentId { get; set; }

        public UserType UserType { get; set; }
    }
}
