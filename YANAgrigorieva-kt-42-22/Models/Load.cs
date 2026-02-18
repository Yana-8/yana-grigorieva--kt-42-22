using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace YANAgrigorieva_kt_42_22.Models
{
    public class Load
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int TeacherId { get; set; }

        [Required]
        public int DisciplineId { get; set; }

        public int Hours { get; set; }

        // ← Сделайте навигационные свойства необязательными
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public virtual Teacher? Teacher { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public virtual Discipline? Discipline { get; set; }
    }
}