using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/// Interface to allow facilities to update themselves based on the time in the simulation 


namespace SmartCampusSystem_PR281_Group_S_PM_C
{
    
        public interface IMonitorable
    {
        // Allows a facility to update its own metrics based on the time in the simulation
        void UpdateMetrics(int timeOfDay, int dayOfWeek, Random randomVal);

    }
    
}
