using System.ComponentModel.DataAnnotations.Schema;

namespace IzinTakipMiniPanel.Models
{
    [Table("GeneralConfig")]
    public class GeneralConfig : BaseModel
    {
        public int MaxPermissionDayPerYear { get; set; } = 14;
    }
}
