using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace smartC.Domain.Models
{
    public record CommandResult(
        string Status,
        string Message,
        AcState? DeviceState
    );
}