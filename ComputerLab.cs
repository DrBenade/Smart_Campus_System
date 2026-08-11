using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartCampusSystem_PR281_Group_S_PM_C
{

    public class ComputerLab : ITFacility
    {
        public int ActivePCs { get; private set; }

        private int maxPCs;
        
        public int MaxPCs
        {
            get { return maxPCs;  }
            
            // Implemented validation for the max PC integer value 
            set
            {
                if (value > 50)
                {
                    throw new ArgumentException("Maximum PCs per Computer Lab is 50.");

                }
                else if (value <= 0)
                {
                    throw new ArgumentException("Amount of PCs must be greater than 0.");
                }
                else
                {
                    maxPCs = value;
                }

            }
        }


        public ComputerLab(string _id, string _name, int _maxPcs) : base(_id, _name) 
        {
            // Will throw an error if validation fails
            MaxPCs = _maxPcs;
            MaxPowerDraw = 35.0; // kW
            MinPowerDraw = 5.0;  // Baseline idle power
            MaxBandwidth = 1.0; // Gbps
        }

        // Use of polymorphism, overriding the abstract method 
        public override void UpdateMetrics(int timeOfDay, int dayOfWeek, Random rand)
        {
            if (!IsOnline) return;

            double baseMultiplier = 0.0;

            // Labs are closed over weekends
            if (IsWeekday(dayOfWeek))
            {

                // Smart Time Matrix Logic
                if (timeOfDay >= 8 && timeOfDay <= 16) baseMultiplier = 0.8; // Peak classes between 8:00 am and 16:00 pm
                else if (timeOfDay > 16 && timeOfDay <= 22) baseMultiplier = 0.3; // Late study after 16:00 pm and 22:00 pm
                else baseMultiplier = 0.0; // Computer labs closed

            } else { return; }

            // Calculate with random variance (-5 to +5)
            int variance = rand.Next(-5, 6);

            // Clamp to ensure no negative PCs and no PCs over Max Capacity
            ActivePCs = (int)Math.Max(0, Math.Min(MaxPCs, (MaxPCs * baseMultiplier) + variance));

            // 0.5kW per active PC, plus 5kW baseline for lights/AC
            CurrentPowerDraw = MinPowerDraw + (ActivePCs * 0.5);
            CurrentPowerDraw = Math.Min(CurrentPowerDraw, MaxPowerDraw); // Safety clamp

            // Network load is calculated as 10 Mbps per active PC, but cannot exceed the maximum bandwidth of the lab
            NetworkLoad = Math.Min(MaxBandwidth * 1000, ActivePCs * 10.0);
        }
    }
}

