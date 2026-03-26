using System.ComponentModel.DataAnnotations.Schema;

namespace myProject.Models
{
    public class SerialNumber
    {
        public int Id { get; set; }
        public required string Name { get; set; } = null!;
        public required int ItemId { get; set; } 
        [ForeignKey("ItemId")]

        public Item Item { get; set; } = null!;
    }
}