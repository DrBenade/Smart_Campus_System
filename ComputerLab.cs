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

        public int MaxPCs { get => maxPCs; set => maxPCs = value; }



        public ComputerLab(string _id, string _name, int _maxPcs) : base(_id, _name) 
        {
            // Will throw an error if validation fails
            
            FacilityInputValidation validator = new FacilityInputValidation();

            try
            {
                MaxPCs = validator.ValidateInputMaxPCs(_maxPcs.ToString(), "ComputerLab");
                MaxPowerDraw = 35.0; // kW
                MinPowerDraw = 5.0;  // Baseline idle power
                MaxBandwidth = 1.0; // Gbps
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

        // Use of polymorphism, overriding the abstract method 
        // Restores the number of active PCs from a saved state.
        public void RestoreUsage(int activePCs)
        {
            ActivePCs = Math.Max(0, Math.Min(MaxPCs, activePCs));
        }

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

