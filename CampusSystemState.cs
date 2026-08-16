using System;
using System.Collections.Generic;

namespace SmartCampusSystem_PR281_Group_S_PM_C
{
    // Represents everything we need to save about the running system.
    public class CampusSystemState
    {
        public int SimulationHour { get; set; }
        public int DayOfWeek { get; set; }
        public DateTime SavedAt { get; set; }
        public List<FacilityState> Facilities { get; set; }

        public CampusSystemState()
        {
            Facilities = new List<FacilityState>();
        }
    }
}
