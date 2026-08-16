using System;

namespace SmartCampusSystem_PR281_Group_S_PM_C
{
    // Any class that implements this interface can be used to save and load the system.
    public interface ISystemStateStorage
    {
        void Save(CampusSystemState state, string filePath);
        CampusSystemState Load(string filePath);
    }
}
