using System;
using System.Collections.Generic;
using System.Threading;

namespace SmartCampusSystem_PR281_Group_S_PM_C
{
    public class SimulationEngine
    {

        //list of the working campus facilities and generator random numbers for acitvity
        private List<CampusFacility> RunningFacilities;
        private Random RandomGenerator = new Random();


        // adding the thread that runs the simulation egine
        private Thread SimulationThread;

        // the PROPERTIES
        public int TimeOfDay { get; private set; }
        public int DayOfWeek { get; private set; }


        //look for another way to declare these maybe 8000 can be inside set  and change the variablename
        public int MillisecondsPerHour { get; set; } = 8000;
        public bool IsOnHold { get; set; } = false;  //is paused 
        public bool IsEngineRunning { get; set; } = false;

        public double ThermalWarningThreshold { get; set; } = 30.0;
        public double GridWarningThreshold { get; set; } = 1000.0;


        public delegate void GridWarning(string warning);
        public delegate void ThermalWarning(string facilityName, double temperature);

        public event GridWarning OnGridOverload;
        public event ThermalWarning OnThermalCritical;

        //add the constructors
        public SimulationEngine(List<CampusFacility> facilities, int startingTime)
        {
            RunningFacilities = facilities;
            TimeOfDay = startingTime;
            DayOfWeek = 1;  //made it 1 cz we want the simulation to start on monday

        }

        //creating a method that will start the thread
        public void Start()
        {
            if (IsEngineRunning)
                return;

            IsEngineRunning = true;
            IsOnHold = false;

            SimulationThread = new Thread(RunEngine)
            {
                IsBackground = true  //allows the thread to run in the background
            };

            SimulationThread.Start();   //allows the Simulation thread to start
        }

        public void Pause()
        {
            IsOnHold = true;
        }

        public void Resume()
        {
            IsOnHold = false;
        }

        public void Stop()
        {
            IsEngineRunning = false;

            if (SimulationThread != null && SimulationThread.IsAlive)
            {
                SimulationThread.Join();
            }
        }

        // Method that runs the simulation engine in a separate background thread
        private void RunEngine()
        {
            while (IsEngineRunning)
            {
                if (!IsOnHold)
                {
                    RunOneSimulationHour();
                }

                Thread.Sleep(MillisecondsPerHour);
            }
        }
        private void RunOneSimulationHour()
        {
            bool triggerOverload = false;
            bool triggerThermal = false;
            double currentTemp = 0;
            double totalPower = 0;
            double totalCampusNetworkLoad = 0;
            ServerRoom coreServer = null;

            lock (RunningFacilities) // Only one thread at a time can access this section
            {
                bool isServerOnline = false;
                

                // 1. Find the server and check its status before we update anything else
                foreach (CampusFacility facility in RunningFacilities)
                {
                    if (facility is ServerRoom sr)
                    {
                        coreServer = sr;
                        isServerOnline = sr.IsOnline;
                        break; // We found the server, no need to keep looping
                    }
                }

                // 2. Update Metrics & Apply Blackouts
                foreach (CampusFacility facility in RunningFacilities)
                {
                    // First, process the normal simulation update for this specific hour
                    facility.UpdateMetrics(TimeOfDay, DayOfWeek, RandomGenerator);

                    // THE CONSEQUENCE: If the server is offline, every other building loses network
                    if (!isServerOnline && !(facility is ServerRoom))
                    {
                        facility.NetworkLoad = 0.0; // Blackout!
                    }
                    else if (!(facility is ServerRoom))
                    {
                        // If the server IS online, tally up the active network load of the campus
                        totalCampusNetworkLoad += facility.NetworkLoad;
                    }

                    // Tally up total power draw for the grid overload check
                    totalPower += facility.GetCurrentPowerDraw();
                }

                if (coreServer != null && isServerOnline)
                {
                    // Set a safe "baseline" network load (e.g., 5000 Mbps). 
                    // Anything above this generates heat. Anything below allows the AC to cool it.
                    double safeLoadLimit = 5000.0;

                    // Calculate how much heat is added or removed THIS hour
                    double heatDelta = (totalCampusNetworkLoad - safeLoadLimit) / 1000.0;

                    // Add the change to the CURRENT temperature (Accumulation)
                    coreServer.Temperature += heatDelta;

                    // Environmental bounds: The AC keeps the room at a baseline of 20°C.
                    if (coreServer.Temperature < 20.0)
                    {
                        coreServer.Temperature = 20.0;
                    }

                    if (coreServer.Temperature >= ThermalWarningThreshold)
                    {
                        triggerThermal = true;
                        currentTemp = coreServer.Temperature;
                        IsOnHold = true; // PAUSE THE SIMULATION
                    }
                }

                // 4. Check for catastrophic Grid Overload
                if (totalPower > GridWarningThreshold)
                {
                    triggerOverload = true;
                    IsOnHold = true; // Signal the engine to pause
                }

            } // Lock is released here

            // 5. Trigger the event outside the lock to prevent thread deadlocks
            if (triggerOverload)
            {
                OnGridOverload?.Invoke($"GRID OVERLOAD! Total power consumption: {totalPower} kW");
            }

            if (triggerThermal)
            {
                OnThermalCritical?.Invoke(coreServer?.Name ?? "Campus Server", currentTemp);
            }

            // 6. Advance the clock if the simulation is not paused
            if (!IsOnHold)
            {
                TimeOfDay++;

                if (TimeOfDay >= 24)
                {
                    TimeOfDay = 0;
                    DayOfWeek++;

                    if (DayOfWeek > 6)
                    {
                        DayOfWeek = 0;
                    }
                }
            }
        }

        // Method to convert the integer day of the week to its corresponding name
        public string ReturnDayName(int dayOfWeek)
        {
            System.DayOfWeek day = (DayOfWeek)dayOfWeek;
            return day.ToString();
        }





    }
}
