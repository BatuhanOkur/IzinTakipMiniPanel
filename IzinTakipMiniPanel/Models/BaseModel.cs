using System.ComponentModel.DataAnnotations;

namespace IzinTakipMiniPanel.Models
{
    public abstract class BaseModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime CreateDate { get; set; } = DateTime.Now;

        public DateTime? UpdateDate { get; set; }
    }
}
