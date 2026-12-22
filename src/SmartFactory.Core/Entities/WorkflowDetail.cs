using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SmartFactory.Core.Entities
{
    public class WorkflowDetail
    {
        public long Id { get; set; }
        public required string Description { get; set; }
        public required int WorkflowId { get; set; }
        public required int WorkstationId { get; set; }
        public required byte OrderInLine { get; set; }
        public required int CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}