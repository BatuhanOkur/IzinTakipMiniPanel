using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace IzinTakipMiniPanel.DTOs
{
    public class UserLoginDto : BaseDto
    {
        [Required(ErrorMessage = "Mail zorunludur.")]
        public string Mail { get; set; }

        [Required(ErrorMessage = "Şifre zorunludur.")]
        public string Password { get; set; }
    }
}
