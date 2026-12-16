using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using smartC.Domain.Commands;
using smartC.Domain.Models;

namespace smartC.Application.Interfaces.Providers
{
    public interface IAcProvider
    {
        Task<AcState> GetStatusAsync(CancellationToken cancellationToken = default); 
        Task<CommandResult> ExecuteCommandAsync(AcCommand command, CancellationToken cancellationToken = default);
    }
}