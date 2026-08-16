using System;

namespace SmartCampusSystem_PR281_Group_S_PM_C
{

    public class ServerRoom : ITFacility
    {
        public ServerRoom(string _id, string _name) : base(_id, _name)
        {
            MaxPowerDraw = 150.0; // kW
            MinPowerDraw = 50.0;  // Baseline idle power
            MaxBandwidth = 100.0; // Gbps (Physical hardware limit)
        }

        // Standard Update: Only handles the server's INTERNAL traffic 
        public override void UpdateMetrics(int timeOfDay, int dayOfWeek, Random rand)
        {
            if (!IsOnline)
            {
                NetworkLoad = 0;
                return;
            }

            // Convert physical Gbps limit into Mbps for standard math across the campus
            double maxMbps = MaxBandwidth * 1000;

            double internalMultiplier = 0.1; // Baseline OS and idle server chatter

            // Nightly backups strictly between 1 AM and 4 AM
            if (timeOfDay >= 1 && timeOfDay <= 4) internalMultiplier = 0.95;

            // Variance to match Mbps scale (fluctuating by +/- 500 Mbps)
            double variance = rand.NextDouble() * 1000 - 500;

            // Internal network load calculated in Mbps
            NetworkLoad = Math.Max(0, Math.Min(maxMbps, (maxMbps * internalMultiplier) + variance));

            // Convert load back to Gbps solely for the power multiplier so it scales reasonably
            double loadInGbps = NetworkLoad / 1000;
            CurrentPowerDraw = MinPowerDraw + (loadInGbps * 0.8);

            // Cap the power draw to physical limits
            CurrentPowerDraw = Math.Min(CurrentPowerDraw, MaxPowerDraw);

            Temperature = 18 + (CurrentPowerDraw * 0.1) + rand.Next(-2, 3);
        }

        // Server room processing campus traffic
        public void ProcessCampusTraffic(double totalCampusNetworkLoad, Random rand)
        {
            if (!IsOnline) return;

            double maxMbps = MaxBandwidth * 1000;

            // Both values are safely in Mbps
            NetworkLoad += totalCampusNetworkLoad;

            // Cap the network load so the server doesn't exceed its physical hardware limit
            NetworkLoad = Math.Min(NetworkLoad, maxMbps);

            // Convert back to Gbps for power calculation
            double totalLoadInGbps = NetworkLoad / 1000;

            CurrentPowerDraw = MinPowerDraw + (totalLoadInGbps * 0.8);

            // Cap the newly calculated power draw! 
            CurrentPowerDraw = Math.Min(CurrentPowerDraw, MaxPowerDraw);

            // Calculate final heat based on capped, safe numbers
            Temperature = 18 + (CurrentPowerDraw * 0.1) + rand.Next(-2, 3);
        }
    }
}


