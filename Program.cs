using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartCampusSystem_PR281_Group_S_PM_C
{
    internal class Program
    {
        static void Main(string[] args)
        {


            // Test code for the SmartCampusSystem

            List<CampusFacility> campusFacilities = new List<CampusFacility>();

            ServerRoom campusServerRoom = new ServerRoom("1001", "CampusMainServer");

            ComputerLab labAlpha = new ComputerLab("2001", "LabAlpha", 40);
            ComputerLab labBeta = new ComputerLab("2002", "LabBeta", 50);
            ComputerLab labEcho = new ComputerLab("2003", "LabEcho", 20);
            ComputerLab labRomeo = new ComputerLab("2004", "LabRomeo", 30);
            ComputerLab labFoxtrot = new ComputerLab("2005", "LabFoxtrot", 40);

            SmartLibrary campusSmartLibrary = new SmartLibrary("3001", "SmartLibrary");

            ESportsArena eSportsArena = new ESportsArena("4001", "ESportsArenaZulu", 20);

            CampusStadium campusStadium = new CampusStadium("5001", "MainCampusStadium");

            campusFacilities.Add(campusServerRoom);
            campusFacilities.Add(labAlpha);
            campusFacilities.Add(labBeta);
            campusFacilities.Add(labEcho);
            campusFacilities.Add(labRomeo);
            campusFacilities.Add(labFoxtrot);
            campusFacilities.Add(campusSmartLibrary);
            campusFacilities.Add(eSportsArena);
            campusFacilities.Add(campusStadium);

            //This makes sure your facilities start online before the simulation begins.
            foreach (CampusFacility facility in campusFacilities)
            {
                facility.RestorePower();
            }
            SimulationEngine engine = new SimulationEngine(
              campusFacilities,7
    
              ); // the engine starts at 7

            engine.OnGridOverload += (warning) =>
            {
                Console.WriteLine(warning);
            };

            engine.OnThermalCritical += (facilityName, temperature) =>
            {
                Console.WriteLine(
                    $"THERMAL CRITICAL: {facilityName} temperature is {temperature} degrees"
                );
            };

            //Random rand = new Random();

            //foreach (CampusFacility facility in campusFacilities)
            //{
            //    facility.RestorePower();
            //}

            //for (int i = 0; i < 24; i++)
            //{
            //    Console.WriteLine($"Time: {i}, Day: 3");
            //    double totalNetworkLoad = 0;

            //    ServerRoom serverRoom = (ServerRoom)campusFacilities[0];


            //    foreach (CampusFacility facility in campusFacilities)
            //    {

            //        facility.UpdateMetrics(i, 3, rand);
            //        totalNetworkLoad += facility.NetworkLoad;
            //        serverRoom.ProcessCampusTraffic(totalNetworkLoad, rand);
            //        Console.WriteLine(facility.ToString());
            //        Console.WriteLine("");

            //    }

            //    Console.WriteLine($"Total Network Load: {totalNetworkLoad}");
            //    Console.WriteLine(serverRoom.ToString());
            //}

            engine.Start();



            Console.ReadKey();
            engine.Stop();
        }
    }
}
