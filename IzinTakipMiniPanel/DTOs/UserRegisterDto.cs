using System.ComponentModel.DataAnnotations;
using static IzinTakipMiniPanel.Constants.UserConstants;

namespace IzinTakipMiniPanel.DTOs
{
    public class UserRegisterDto : BaseDto
    {
        [Required(ErrorMessage = "Ad zorunludur.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Soyad zorunludur.")]
        public string Surname { get; set; }

        [Required(ErrorMessage = "Mail zorunludur.")]
        public string Mail { get; set; }

        [Required(ErrorMessage = "Şifre zorunludur.")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Kullanıcı tipi zorunludur.")]
        public UserType UserType { get; set; }
    }
}
