using YANAgrigorieva_kt_42_22.Models;
using System.ComponentModel.DataAnnotations.Schema;
namespace YANAgrigorieva_kt_42_22.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ICollection<Teacher> Teachers { get; set; } = new List<Teacher>();
        public Teacher? Head { get; set; }

        [ForeignKey(nameof(Head))]
        public int? HeadId { get; set; }

    }
}