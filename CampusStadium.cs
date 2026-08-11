using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartCampusSystem_PR281_Group_S_PM_C
{

    public class CampusStadium : RecreationalFacility
    {
        public CampusStadium(string _id, string _name) : base(_id, _name) 
        {
            MaxPowerDraw = 300.0; // kW
            MinPowerDraw = 5.0;  // Baseline idle power
            MaxBandwidth = 10.0; // Gbps
        }



        public override void UpdateMetrics(int timeOfDay, int dayOfWeek, Random rand)
        {
            if (!IsOnline) return;

            // Stadium events happen after 5 PM (17:00). Massive power spike. 
            if (timeOfDay >= 17 && timeOfDay <= 22)
            {
                EventActive = true;
                CurrentPowerDraw = Math.Min(MaxPowerDraw, 200 + rand.Next(0, 51));
                NetworkLoad = Math.Min(MaxBandwidth * 1000, 5000 + rand.Next(0, 3001));

            }
            else
            {
                EventActive = false;
                CurrentPowerDraw = MinPowerDraw; // Baseline maintenance power
                NetworkLoad = 0; // No network load when no event
            }
        }
    }
}

