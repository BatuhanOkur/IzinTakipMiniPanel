using System.ComponentModel.DataAnnotations;

namespace IzinTakipMiniPanel.DTOs
{
    public abstract class BaseDto
    {
        public int Id { get; set; }

        public DateTime CreateDate { get; set; } = DateTime.Now;

        public DateTime? UpdateDate { get; set; }
    }
}
