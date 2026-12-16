using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using smartC.Domain.Enums;

namespace smartC.Domain.Entities
{
    public class AppSetting
    {
        public int Id { get; set; } = 1;

        public OperatingMode OperatingMode { get; set; } = OperatingMode.Simulation;
    }
}