using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SmartCampusSystem_PR281_Group_S_PM_C
{
    public static class CampusDataSeeder
    {
        // This method replaces the one that was crammed into Program.cs
        public static List<CampusFacility> GenerateDefaultCampus()
        {
            List<CampusFacility> facilities = new List<CampusFacility>
            {
                new ServerRoom("1001", "CampusServer"),
                new ComputerLab("2001", "LabAlpha", 40),
                new ComputerLab("2002", "LabBeta", 50),
                new ComputerLab("2003", "LabEcho", 20),
                new ComputerLab("2004", "LabRomeo", 30),
                new ComputerLab("2005", "LabFoxtrot", 40),
                new SmartLibrary("3001", "SmartLibrary"),
                new ESportsArena("4001", "ESportsArena", 20),
                new CampusStadium("5001", "CampusStadium")
            };

            // Ensure all seeded facilities start with power
            foreach (CampusFacility fac in facilities)
            {
                fac.RestorePower();
            }

            return facilities;
        }
    }
}
