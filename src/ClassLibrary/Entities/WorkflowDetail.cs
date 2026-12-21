using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ClassLibrary.Entities
{
    public class WorkflowDetail
    {
        public long Id { get; set; }
        public required string Description { get; set; }
        public int WorkflowId { get; set; }
        public int WorkstationId { get; set; }
        public byte OrderInLine { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}