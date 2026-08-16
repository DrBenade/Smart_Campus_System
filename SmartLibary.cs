using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartCampusSystem_PR281_Group_S_PM_C
{

    public class SmartLibrary : RecreationalFacility
    {
        public int ActiveWiFiUsers { get; private set; }
        private readonly int maxUsers = 500;

        public SmartLibrary(string _id, string _name) : base(_id, _name) 
        {
            MaxPowerDraw = 45.0; // kW
            MinPowerDraw = 10.0;  // Baseline idle power
            MaxBandwidth = 5.0; // Gbps
        }

        // Restores the number of connected Wi-Fi users from a saved state.
        public void RestoreUsage(int activeUsers)
        {
            ActiveWiFiUsers = Math.Max(0, Math.Min(maxUsers, activeUsers));
        }

        public override void UpdateMetrics(int timeOfDay, int dayOfWeek, Random rand)
        {
            if (!IsOnline) return;

            double baseMultiplier = 0.2; // Always some baseline students

            if (IsWeekday(dayOfWeek))
            {
                // Peaks during mid-day and late evening study sessions
                if ((timeOfDay >= 10 && timeOfDay <= 15) || (timeOfDay >= 19 && timeOfDay <= 23))
                {
                    baseMultiplier = 0.85;
                }
                else if (timeOfDay >= 1 && timeOfDay <= 6)
                {
                    baseMultiplier = 0.0; // Closed deep in the night
                }
            }
            else // Weekends have more students during the day and less at night
            {
                if (timeOfDay >= 10 && timeOfDay <= 18)
                {
                    baseMultiplier = 0.85;
                }
                else if (timeOfDay >= 19 && timeOfDay <= 23)
                {
                    baseMultiplier = 0.4;

                }
                else if (timeOfDay >= 1 && timeOfDay <= 6)
                {
                    baseMultiplier = 0.0; // Closed deep in the night
                }

            }

            int variance = rand.Next(-20, 21);

            ActiveWiFiUsers = (int)Math.Max(0, Math.Min(maxUsers, (maxUsers * baseMultiplier) + variance));

            // 0.05kW per active user added to the baseline MinPowerDraw
            CurrentPowerDraw = MinPowerDraw + (ActiveWiFiUsers * 0.05);
            CurrentPowerDraw = Math.Min(CurrentPowerDraw, MaxPowerDraw);

            // 5Mbps per active WiFi user, clamped to the library's max Gbps connection
            NetworkLoad = Math.Min(MaxBandwidth * 1000, ActiveWiFiUsers * 5.0);
        }
    }
}

