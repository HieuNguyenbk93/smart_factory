using ClassLibrary.Enum;

namespace ClassLibrary.Entities
{
    public class Workflow
    {
        public int Id { get; set; }
        public required string Code { get; set; }
        public required string Name { get; set; }
        public WorkflowStatus Status { get; set; }
        public int LineId { get; set; }
        public bool IsDelete { get; set; } = false;
        public int CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}