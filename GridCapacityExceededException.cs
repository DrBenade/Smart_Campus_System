using System;

namespace SmartCampusSystem_PR281_Group_S_PM_C
{
    public class GridCapacityExceededException : Exception
    {
        public GridCapacityExceededException(string facilityName)
            : base($"CRITICAL ERROR: Cannot power on {facilityName}. Campus grid at maximum capacity!")
        {
        }
    }
}
