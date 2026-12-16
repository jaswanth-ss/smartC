using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using smartC.Domain.Enums;

namespace smartC.Domain.Commands
{
    public sealed record SetFanSpeedCommand(
        FanSpeed Speed
    ) : AcCommand;
}