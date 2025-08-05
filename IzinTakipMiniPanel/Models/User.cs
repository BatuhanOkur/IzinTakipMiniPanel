using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static IzinTakipMiniPanel.Constants.UserConstants;

namespace IzinTakipMiniPanel.Models
{
    [Table("Users")]
    public class User : BaseModel
    {

        [Required(ErrorMessage = "Ad zorunludur.")]
        [MaxLength(50)]
        public string Name { get; set; }

        [Required(ErrorMessage = "Soyad zorunludur.")]
        [MaxLength(50)]
        public string Surname { get; set; }

        [Required(ErrorMessage = "Email zorunludur.")]
        [EmailAddress]
        public string Mail { get; set; }

        [Required(ErrorMessage = "Şifre zorunludur.")]
        [DataType(DataType.Password)]
        [MinLength(8)]
        [MaxLength(50)]
        public string Password { get; set; }

        public int? DepartmentId { get; set; }

        [Required]
        public UserType UserType { get; set; }


        [ForeignKey("DepartmentId")]
        public Department Department { get; set; }
    }
}
