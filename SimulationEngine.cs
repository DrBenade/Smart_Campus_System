using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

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
        public int TheCurrentTime { get; private set; } 
        public int TheDayOfTheWeek { get; private set; } 
      

        //look for another way to declare these maybe 8000 can be inside set  and change the variablename
        public int MillisecondsPerHour { get; set; } = 8000;  
        public bool IsOnHold { get; set; } = false;  //is paused 
        public bool IsEngineRunning { get; set; } = false; 

        
        public delegate void GridWarning(string warning);
        public delegate void ThermalWarning(string facilityName, double temperature);

        public event GridWarning OnGridOverload;   
        public event ThermalWarning OnThermalCritical;   

        //add the constructorS
        public SimulationEngine(List<CampusFacility> facilities, int startingTime)
        {
            RunningFacilities = facilities; 
            TheCurrentTime = startingTime; 
            TheDayOfTheWeek = 1;  //made it 1 cz we want the simulation to start on monday

        }
        //creating a method that will start the thread
        public void Start()
        {
            if (IsEngineRunning)
                return;

            IsEngineRunning = true;
            IsOnHold = false;

            SimulationThread = new Thread(RunEngine);
            SimulationThread.IsBackground = true;  //allows the thread to run in the background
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
        //method that is gonna run in the backgroud RunEngine()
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
            lock (RunningFacilities) //lock means Only one thread at a time can access this section
            {
                //updates eery facility
                foreach (CampusFacility facility in RunningFacilities)
                {
                    facility.UpdateMetrics(
                        TheCurrentTime,
                        TheDayOfTheWeek,
                        RandomGenerator
                    );
                }
                double totalNetworkLoad = 0;
                //it calculate total campus network traffic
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
                //calculates the total power
                double totalPower = 0;

                foreach (CampusFacility facility in RunningFacilities)
                {
                    totalPower += facility.GetCurrentPowerDraw();
                }
                
                if (totalPower > 500)
                {
                    OnGridOverload?.Invoke(
                        $"GRID OVERLOAD! Total power consumption: {totalPower} kW"  
                    );
                }
                //checks the server room temperature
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
            }
            
            TheCurrentTime++;

            if (TheCurrentTime >= 24)
            {
                TheCurrentTime = 0;
                TheDayOfTheWeek++;

                if (TheDayOfTheWeek > 6)
                {
                    TheDayOfTheWeek = 0;
                }
            }
        }

    }
}
