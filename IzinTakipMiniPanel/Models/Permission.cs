using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IzinTakipMiniPanel.Models
{
    [Table("Permission")]
    public class Permission : BaseModel
    {
        [Required(ErrorMessage = "Kullanıcı zorunludur.")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "İzin tipi zorunludur.")]
        public int PermissionTypeId { get; set; }

        [Required(ErrorMessage = "Başlangıç tarihi zorunludur.")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "Bitiş tarihi zorunludur.")]
        public DateTime EndDate { get; set; }

        public bool isConfirmed { get; set; } = false;

        [ForeignKey("UserId")]
        public User User { get; set; }

        [ForeignKey("PermissionTypeId")]
        public PermissionType PermissionType { get; set; }

    }
}
