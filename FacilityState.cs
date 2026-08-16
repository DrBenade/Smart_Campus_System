using System;

namespace SmartCampusSystem_PR281_Group_S_PM_C
{
    // This class only stores the values that need to be saved.
    // It keeps the file format separate from the actual facility classes.
    public class FacilityState
    {
        public string FacilityType { get; set; }
        public string ID { get; set; }
        public string Name { get; set; }
        public bool IsOnline { get; set; }
        public double NetworkLoad { get; set; }
        public double CurrentPowerDraw { get; set; }
        public double MaxPowerDraw { get; set; }
        public double MinPowerDraw { get; set; }
        public double MaxBandwidth { get; set; }   

        // Values used by IT facilities
        public double Temperature { get; set; }
        public int ActivePCs { get; set; }
        public int MaxPCs { get; set; }

        // Values used by the library and stadium
        public int ActiveWiFiUsers { get; set; }
        public bool EventActive { get; set; }
    }
}
