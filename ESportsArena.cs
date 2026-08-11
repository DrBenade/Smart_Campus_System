using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartCampusSystem_PR281_Group_S_PM_C
{
    public class ESportsArena : ITFacility
    {
        public int ActivePCs { get; private set; }
        private int maxPCs;

        public int MaxPCs
        {
            get { return maxPCs; }

            // Implemented validation for the max PC integer value 
            set
            {
                if (value > 20)
                {
                    throw new ArgumentException("Maximum PCs per ESports Arena is 20.");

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

        public ESportsArena(string _id, string _name, int _maxPcs) : base(_id, _name)
        {
            this.MaxPCs = _maxPcs;
            MaxPowerDraw = 45.0; // kW
            MinPowerDraw = 10.0;  // Baseline idle power
            MaxBandwidth = 2.0; // Gbps
        }

        public override void UpdateMetrics(int timeOfDay, int dayOfWeek, Random rand)
        {
            if (!IsOnline) return;

            double baseMultiplier = 0.1;

            // Esports peaks in the evening
            if (timeOfDay >= 18 && timeOfDay <= 23)
            {
                baseMultiplier = 0.9; 
            }

            int variance = rand.Next(-3, 4);

            ActivePCs = (int)Math.Max(0, Math.Min(MaxPCs, (MaxPCs * baseMultiplier) + variance));

            // High performance rigs draw more power (1.5kW per PC)
            CurrentPowerDraw = (ActivePCs * 1.5) + MinPowerDraw;
            CurrentPowerDraw = Math.Min(CurrentPowerDraw, MaxPowerDraw); // Safety clamp

            NetworkLoad = Math.Min(MaxBandwidth * 1000, ActivePCs * 50.0);
        }
    }
}



