namespace myProject.Models
{
    public class Item
    {
        public int Id { get; set; }
        public required string Name { get; set; } = null!;
        public required decimal Price { get; set; }
        public required int Quantity { get; set; }

        public int? SerialNumberId { get; set; }
        public SerialNumber? SerialNumber { get; set; } = null!;
    }
}

