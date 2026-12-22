using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SmartFactory.Core.Enums;

namespace SmartFactory.Core.DTO
{
    public record CreateLineRequest
    {
        public required string Code { get; init; }
        public required string Name { get; init; }
    }

    public record LineDto
    {
        public required int Id { get; init; }
        public required string Code { get; init; }
        public required string Name { get; init; }
        public required int AreaId { get; init; }
        public required LineStatus Status { get; init; }
        public required byte[] RowVersion { get; init; }
        public required DateTime CreatedAt { get; init; }
        public DateTime? UpdatedAt { get; init; }
    }
}