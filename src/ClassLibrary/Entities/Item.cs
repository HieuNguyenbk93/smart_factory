using ClassLibrary.Enum;

namespace ClassLibrary.Entities
{
    public class Item
    {
        public long Id { get; set; }
        public required string Code { get; set; }
        public required string Name { get; set; }
        public ItemType Type { get; set; }
        public bool IsDelete { get; set; } = false;
        public int CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}