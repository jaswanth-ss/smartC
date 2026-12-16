using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace smartC.Domain.Commands
{
    public sealed record SetTemperatureCommand(
        int Temperature
    ) : AcCommand; 
}