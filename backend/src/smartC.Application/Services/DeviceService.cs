using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using smartC.Application.Interfaces.Providers;
using smartC.Domain.Commands;
using smartC.Domain.Models;

namespace smartC.Application.Services
{
    public class DeviceService
    {
        private readonly IAcProvider _acProvider;
        public DeviceService(IAcProvider acProvider)
        {
            _acProvider = acProvider;
        }
        
        public Task<AcState> GetStatusAsync(CancellationToken cancellationToken = default)
        {
            return _acProvider.GetStatusAsync(cancellationToken);
        }

        public Task<CommandResult> ExecuteCommandAsync(AcCommand command, CancellationToken cancellationToken = default)
        {
            ValidateCommand(command);
            return _acProvider.ExecuteCommandAsync(command, cancellationToken);
        }

        private static void ValidateCommand(AcCommand command)
        {
            switch (command)
            {
                case SetTemperatureCommand temperatureCommand: 
                    if(temperatureCommand.Temperature is < 16 or > 30)
                    {
                        throw new ArgumentOutOfRangeException(nameof(temperatureCommand.Temperature), "Temperature must be between 16 and 30 C.");
                    }
                    break;
                
                case SetFanSpeedCommand fanSpeedCommand:
                    if (!Enum.IsDefined(fanSpeedCommand.Speed))
                    {
                        throw new ArgumentException("Invalid fan speed.");
                    }
                    break;

                case SetModeCommand modeCommand:
                    if (!Enum.IsDefined(modeCommand.Mode))
                    {
                        throw new ArgumentException("Invalid mode.");
                    }
                    break;

                case SetPowerCommand powerCommand:
                    break;

                default:
                    throw new ArgumentException("UnSupported AC Command.");
            }
        }
    }
}