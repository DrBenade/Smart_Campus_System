using System;


// System.Text.Json.Serialization will be used for saving and reading data for the system 
using System.Text.Json.Serialization;



namespace SmartCampusSystem_PR281_Group_S_PM_C
{
    // These attributes solve the expect Polymorphic JSON Deserialization bug identified in planning 
    [JsonDerivedType(typeof(ServerRoom), typeDiscriminator: "ServerRoom")]
    [JsonDerivedType(typeof(ComputerLab), typeDiscriminator: "ComputerLab")]
    [JsonDerivedType(typeof(ESportsArena), typeDiscriminator: "EsportsArena")]
    [JsonDerivedType(typeof(CampusStadium), typeDiscriminator: "CampusStadium")]
    [JsonDerivedType(typeof(SmartLibrary), typeDiscriminator: "SmartLibrary")]

    public abstract class CampusFacility : IMonitorable, IPowerConsumer
    {
        // Encapsulation: Public properties with proper access modifiers

        private string id;
        private string name;
        private bool isOnline;

        public double NetworkLoad { get; protected set; }

        public double CurrentPowerDraw { get; protected set; }

        // Private backing fields
        private double maxPowerDraw;
        private double minPowerDraw;
        private double maxBandwidth;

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

        public string ID
        {
            get => id;
            set
            {
                string idInputValue = value.Trim();

                if (idInputValue.Length == 0)
                {
                    throw new ArgumentException("ID can not be empty.");
                }
                else if (!(int.TryParse(idInputValue, out _)))
                {
                    throw new ArgumentException("ID must only contain numbers");
                }
                else if (!(idInputValue.Length == 4))
                {
                    throw new ArgumentException("ID must be 4 numbers long.");
                }
                else
                {
                    id = idInputValue;
                }
            }
        }
        public string Name
        {
            get => name;
            set
            {
                string nameInputValue = value.Trim();

                if (nameInputValue.Length == 0)
                {
                    throw new ArgumentException("Name can not be empty.");
                }
                else if (nameInputValue.Length > 20)
                {
                    throw new ArgumentException("Name can not be longer than 20 characters.");
                }
                else
                    name = nameInputValue;
            }
        }
        public bool IsOnline
        {
            get => isOnline;
            set
            {
                isOnline = value;
            }
        }


        // Base Constructor
        public CampusFacility(string _id, string _name)
        {
            ID = _id;
            Name = _name;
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

        public virtual void CutPower()
        {
            IsOnline = false;
            CurrentPowerDraw = 0;
        }
    }
}
