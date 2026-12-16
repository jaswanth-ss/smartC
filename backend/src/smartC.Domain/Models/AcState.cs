using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using smartC.Domain.Enums;

namespace smartC.Domain.Models
{
    public record AcState
    {
        public required Guid DeviceId { get; init; }
        public required bool IsPoweredOn { get; init; }
        public required int Temperature { get; init; }
        public double? RoomTemperature { get; init; }
        public required AcMode Mode { get; init; }
        public FanSpeed FanSpeed { get; init; }
        public OperatingMode OperatingMode { get; init;}
        public DateTimeOffset LastUpdatedAtUtc { get; init; }
    }
}