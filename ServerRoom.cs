using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartCampusSystem_PR281_Group_S_PM_C
{

    public class ServerRoom : ITFacility
    {


        public ServerRoom(string _id, string _name) : base(_id, _name) 
        {
            MaxPowerDraw = 150.0; // kW
            MinPowerDraw = 50.0;  // Baseline idle power
            MaxBandwidth = 100.0; // Gbps
        }


        // Standard Update: Only handles the server's INTERNAL traffic 
        public override void UpdateMetrics(int timeOfDay, int dayOfWeek, Random rand)
        {
            if (!IsOnline)
            {
                NetworkLoad = 0;
                return;
            }

            double internalMultiplier = 0.1; // Baseline OS and idle server chatter

            // Nightly backups strictly between 1 AM and 4 AM
            if (timeOfDay >= 1 && timeOfDay <= 4) internalMultiplier = 0.95;

            double variance = rand.NextDouble() * 10 - 5;

            // Internal network load is calculated as a percentage of the maximum bandwidth, with some random variance to simulate fluctuating server activity.

            NetworkLoad = Math.Max(0, Math.Min(MaxBandwidth, (MaxBandwidth * internalMultiplier) + variance));

            CurrentPowerDraw = MinPowerDraw + (NetworkLoad * 0.8);

            CurrentPowerDraw = Math.Min(CurrentPowerDraw, MaxPowerDraw);
   
            Temperature = 18 + (CurrentPowerDraw * 0.1) + rand.Next(-2, 3);
        }

        // Server room processing campus traffic: This method is called after all other facilities have updated their metrics, and it takes the total campus network load as input.
        public void ProcessCampusTraffic(double totalCampusNetworkLoad, Random rand)
        {
            if (!IsOnline) return;

            // Add the rest of the university's traffic to this server
            NetworkLoad += totalCampusNetworkLoad;

            // Recalculate power and heat based on the massive combined load
            CurrentPowerDraw = 50 + (NetworkLoad * 0.8);
            Temperature = 18 + (CurrentPowerDraw * 0.1) + rand.Next(-2, 3);
        }
    }
}


