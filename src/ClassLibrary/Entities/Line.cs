using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ClassLibrary.Enum;

namespace ClassLibrary.Entities
{
    public class Line
    {
        public int Id { get; set; }
        public required string Code { get; set; }
        public required string Name { get; set; }
        public int AreaId { get; set; }
        public LineStatus Status { get; set; }
        public byte[] RowVersion { get; set; } = [];
        public bool IsDelete { get; set; } = false;
        public int CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public bool CanTransitionTo(LineStatus next) => (Status, next) switch
        {
            (LineStatus.Created, LineStatus.Active) => true,
            (LineStatus.Active, LineStatus.Maintenance) => true,
            (LineStatus.Maintenance, LineStatus.Active) => true,
            (LineStatus.Active, LineStatus.Locked) => true,
            (LineStatus.Maintenance, LineStatus.Locked) => true,
            (LineStatus.Locked, LineStatus.Active) => true,
            _ => false
        };
    };
}