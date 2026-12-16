using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace smartC.Domain.Entities
{
    public class Device
    {
        public Guid Id {get; init; } = Guid.NewGuid();
        public required string Name {get; set; }
        public Guid? ConnectionId {get; set; }
        public string? DeviceID {get; set; }
        public DateTimeOffset CreatedAtUtc {get; init; } = DateTimeOffset.UtcNow;
    }
}