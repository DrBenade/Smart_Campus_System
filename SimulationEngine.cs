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
            double totalNetworkLoad = 0;
            double totalPower = 0;

            lock (RunningFacilities) //lock means Only one thread at a time can access this section
            {
                // 1. Update Metrics & Network
                //updates every facility
                foreach (CampusFacility facility in RunningFacilities)
                {
                    facility.UpdateMetrics(
                        TimeOfDay,
                        DayOfWeek,
                        RandomGenerator
                    );
                }
                


                //it calculates total campus network traffic
                foreach (CampusFacility facility in RunningFacilities)
                {
                    if (!(facility is ServerRoom))
                    {
                        totalNetworkLoad += facility.NetworkLoad;
                    }
                }
                //sends traffic to server room


                foreach (CampusFacility facility in RunningFacilities)
                {
                    if (facility is ServerRoom serverRoom)
                    {
                        serverRoom.ProcessCampusTraffic(
                            totalNetworkLoad,
                            RandomGenerator
                        );
                    }
                }

                // 2. Calculate total power draw and check for overload


                foreach (CampusFacility facility in RunningFacilities)
                {
                    totalPower += facility.GetCurrentPowerDraw();
                }

                if (totalPower > 1000)
                {
                    triggerOverload = true;
                    IsOnHold = true; // Signal the UI to stop rendering!
                }

                // 3. Check Thermal Warnings and trigger events if necessary

                foreach (CampusFacility facility in RunningFacilities)
                {
                    if (facility is ServerRoom serverRoom)
                    {
                        if (serverRoom.Temperature > 28)
                        {
                            OnThermalCritical?.Invoke(
                                serverRoom.Name,
                                serverRoom.Temperature
                            );
                        }
                    }
                }
            }// Lock is released here

            // 4. Trigger the event outside the lock 
            if (triggerOverload)
            {
                OnGridOverload?.Invoke($"GRID OVERLOAD! Total power consumption: {totalPower} kW");
            }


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
