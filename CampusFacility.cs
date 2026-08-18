using System;


// System.Text.Json.Serialization will be used for saving and reading data for the system 



namespace SmartCampusSystem_PR281_Group_S_PM_C
{
    public abstract class CampusFacility : IMonitorable, IPowerConsumer
    {
        // Encapsulation: Public properties with proper access modifiers

        private string id;
        private string name;
        private bool isOnline;

        public double NetworkLoad { get; set; }

        public double CurrentPowerDraw { get; protected set; }

        // Private backing fields
        private double maxPowerDraw;
        private double minPowerDraw;
        private double maxBandwidth;

        public double NetworkThrottlePercentage { get; set; } = 0.0;

        // Strict validation for power draw and bandwidth values to ensure they are non-negative and logically consistent
        public double MaxPowerDraw
        {
            get => maxPowerDraw;
            protected set // Protected set so only child classes (like ServerRoom) can define their limits
            {
                if (value < 0)
                    throw new ArgumentException("Maximum power draw cannot be negative.");
                maxPowerDraw = value;
            }
        }

        public double MinPowerDraw
        {
            get => minPowerDraw;
            protected set
            {
                if (value < 0)
                    throw new ArgumentException("Minimum power draw cannot be negative.");
                if (value > MaxPowerDraw && MaxPowerDraw > 0)
                    throw new ArgumentException("Minimum power draw cannot exceed Maximum power draw.");
                minPowerDraw = value;
            }
        }

        public double MaxBandwidth
        {
            get => maxBandwidth;
            protected set
            {
                if (value < 0)
                    throw new ArgumentException("Maximum bandwidth cannot be negative.");
                maxBandwidth = value;
            }
        }


        public string ID { get => id; protected set => id = value; }
        public string Name { get => name; protected set => name = value; }
        public bool IsOnline { get => isOnline; protected set => isOnline = value; }


        // Base Constructor
        public CampusFacility(string _id, string _name)
        {
            FacilityInputValidation validator = new FacilityInputValidation();
            try
            {
                ID = validator.ValidateInputID(_id);
                Name = validator.ValidateInputName(_name);

            }
            catch (InvalidIDException ex)
            {
                Console.WriteLine("ERROR: " + ex.Message);
            }
            catch (InvalidNameException ex)
            {
                Console.WriteLine("ERROR: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Unexpected error: " + ex.Message);
            }

        }

        public bool IsWeekday(int dayOfWeek)
        {
            // Values that corrispond to days of the week: 0 = Sunday, 1 = Monday, 5 = Friday
            return (dayOfWeek >= 1 && dayOfWeek <= 5);
        }



        // All child classes must define their own smart randomization based on these parameters, as each facility has different usage patterns and power draw characteristics
        public abstract void UpdateMetrics(int timeOfDay, int dayOfWeek, Random rand);

        // Virtual method to provide default behavior but can be overridden
        public virtual double GetCurrentPowerDraw()
        {
            // If the power is cut, it draws 0kW regardless of internal metrics
            return IsOnline ? CurrentPowerDraw : 0;
        }

        public virtual void RestorePower()
        {
            IsOnline = true;
            CurrentPowerDraw = MinPowerDraw; // Start with baseline power draw
        }



        public virtual void CutPower()
        {
            IsOnline = false;
            CurrentPowerDraw = 0;
        }

        public override string ToString()
        {
            string output = $"Facility ID: {ID}, Name: {Name}, Online: {IsOnline}, Current Power Draw: {CurrentPowerDraw} kW, Network Load: {NetworkLoad} Mbps";
            return output;
        }

        // Used when a saved system state is loaded.
        public void RestoreSavedState(bool online, double powerDraw, double networkLoad)
        {
            IsOnline = online;
            CurrentPowerDraw = powerDraw;
            NetworkLoad = networkLoad;
        }





    }
}
