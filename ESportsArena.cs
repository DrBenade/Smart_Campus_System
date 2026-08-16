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

        public int MaxPCs { get => maxPCs; set => maxPCs = value; }



        public ESportsArena(string _id, string _name, int _maxPcs) : base(_id, _name)
        {
            FacilityInputValidation validator = new FacilityInputValidation();
            try
            {
                MaxPCs = validator.ValidateInputMaxPCs(_maxPcs.ToString(), "ESportsArena");
                MaxPowerDraw = 45.0; // kW
                MinPowerDraw = 10.0;  // Baseline idle power
                MaxBandwidth = 2.0; // Gbps

            }
            catch (InvalidMaxPCsException ex)
            {
                Console.WriteLine("ERROR: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Unexpected error: " + ex.Message);
            }

        }

        // Restores the number of active PCs from a saved state.
        public void RestoreUsage(int activePCs)
        {
            ActivePCs = Math.Max(0, Math.Min(MaxPCs, activePCs));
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



