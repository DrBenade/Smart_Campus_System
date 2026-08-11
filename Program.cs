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
            ServerRoom campusServerRoom = new ServerRoom("1001", "CampusMainServer");

            
            
            ComputerLab labAlpha = new ComputerLab("2001", "LabAlpha", -5);

            ComputerLab labBeta = new ComputerLab("2002", "LabBeta", 50);

            ComputerLab labEcho = new ComputerLab("2003", "LabEcho", 20);

            ComputerLab labRomeo = new ComputerLab("2004", "LabRomeo", 30);

            ComputerLab labFoxtrot = new ComputerLab("2005", "LabFoxtrot", 40);



            SmartLibrary campusSmartLibrary = new SmartLibrary("3001", "SmartLibrary");


            ESportsArena eSportsArena = new ESportsArena("4001", "ESportsArenaZulu", 20);

            CampusStadium campusStadium = new CampusStadium("5001", "MainCampusStadium");

        }
    }
}
