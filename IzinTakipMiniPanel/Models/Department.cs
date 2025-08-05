using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IzinTakipMiniPanel.Models
{
    [Table("Department")]
    public class Department : BaseModel
    {
        [Required(ErrorMessage = "Departman adı zorunludur.")]
        [MaxLength(100)]
        public string DepartmentName { get; set; } 
    }
}
