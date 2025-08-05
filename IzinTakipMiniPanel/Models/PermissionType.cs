using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IzinTakipMiniPanel.Models
{
    [Table("PermissionType")]
    public class PermissionType : BaseModel
    {

        [Required(ErrorMessage = "İzin tip adı zorunludur.")]
        [MaxLength(50)]
        public string TypeName { get; set; }  

        public bool WillBeDayCheck { get; set; }
    }
}
