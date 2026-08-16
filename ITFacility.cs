using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartCampusSystem_PR281_Group_S_PM_C
{
    public abstract class ITFacility : CampusFacility
    {
        public double Temperature { get; protected set; }

        // Pass ID and Name up to the base constructor
        public ITFacility(string id, string name) : base(id, name) { }

        // Used by the save/load system to restore the last known server temperature.
        public void RestoreTemperature(double temperature)
        {
            Temperature = temperature;
        }
    }
}
