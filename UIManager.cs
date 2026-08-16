using System;
using System.Collections.Generic;
using System.Threading;
using System;
using System.Collections.Generic;
using System.Threading;

namespace SmartCampusSystem_PR281_Group_S_PM_C
{
    public class UIManager
    {
        private SimulationEngine engine;
        private List<CampusFacility> activeFacilities;
        private CampusStateManager stateManager;

        private FacilityInputValidation validator = new FacilityInputValidation();
        private UIInputHandler inputHandler = new UIInputHandler();

        public UIManager(SimulationEngine engine, List<CampusFacility> activeFacilities, CampusStateManager stateManager)
        {
            this.engine = engine;
            this.activeFacilities = activeFacilities;
            this.stateManager = stateManager;
        }

        public void RunMainMenu()
        {
            bool isRunning = true;
            while (isRunning)
            {
                Thread.Sleep(100);

                if (engine.IsOnHold) continue;

                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine("       SMART CAMPUS OPERATIONS");
                Console.WriteLine("========================================");
                Console.WriteLine($"[Simulation Speed: {engine.MillisecondsPerHour}ms / hour]");
                Console.WriteLine("1. View Live Dashboard (Read)");
                Console.WriteLine("2. Change Simulation Time Speed (Update)");
                Console.WriteLine("3. Add New Facility (Create)");
                Console.WriteLine("4. Remove a Facility (Delete)");
                Console.WriteLine("5. Save System State");
                Console.WriteLine("6. Load System State");
                Console.WriteLine("7. Reset to Dummy Data");
                Console.WriteLine("8. Exit");
                Console.Write("\nSelect an option: ");

                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            MonitorLiveSystem();
                            break;

                        case "2":
                            Console.Write("\nEnter new speed in milliseconds (e.g., 2000 for 2 seconds): ");
                            string speedInput = Console.ReadLine();
                            int newSpeed = validator.ValidateTimeSpeed(speedInput);
                            engine.MillisecondsPerHour = newSpeed;
                            Console.WriteLine($"\nSpeed updated to {newSpeed}ms per simulation hour.");
                            break;

                        case "3":
                            AddFacilityFlow();
                            break;

                        case "4":
                            Console.Write("\nEnter the 4-digit ID of the facility to remove: ");
                            string idToRemove = validator.ValidateInputID(Console.ReadLine());

                            lock (activeFacilities)
                            {
                                var facility = activeFacilities.Find(f => f.ID == idToRemove);
                                if (facility != null)
                                {
                                    activeFacilities.Remove(facility);
                                    Console.WriteLine($"\n{facility.Name} has been permanently removed from the grid.");
                                }
                                else
                                {
                                    Console.WriteLine("\nFacility ID not found.");
                                }
                            }
                            break;

                        case "5":
                            lock (activeFacilities)
                            {
                                stateManager.Save(activeFacilities, engine.TimeOfDay, engine.DayOfWeek, "campus_state.json");
                            }
                            Console.WriteLine("\nSystem state safely saved to campus_state.json");
                            break;

                        case "6":
                            lock (activeFacilities)
                            {
                                CampusSystemState savedState = stateManager.Load("campus_state.json");
                                activeFacilities.Clear();
                                activeFacilities.AddRange(stateManager.RestoreFacilities(savedState));
                                Console.WriteLine($"\nSystem state loaded. Time restored to {savedState.SimulationHour}:00");
                            }
                            break;

                        case "7":
                            lock (activeFacilities)
                            {
                                activeFacilities.Clear();
                                activeFacilities.AddRange(CampusDataSeeder.GenerateDefaultCampus());
                                Console.WriteLine("\nSystem reset to default dummy data.");
                            }
                            break;

                        case "8":
                            isRunning = false;
                            engine.Stop();
                            break;

                        default:
                            Console.WriteLine("\nInvalid option. Please enter a number from 1 to 8.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"\n[ERROR]: {ex.Message}");
                    Console.ResetColor();
                }

                if (isRunning)
                {
                    Console.WriteLine("\nPress ENTER to continue...");
                    Console.ReadLine();
                }
            }
        }

        private void MonitorLiveSystem()
        {

            while (!Console.KeyAvailable && !engine.IsOnHold)
            {
                Console.Clear();
                Console.WriteLine("--- LIVE SYSTEM DASHBOARD ---");
                Console.WriteLine("Press ANY KEY to return to the main menu...\n");

                Console.SetCursorPosition(0, 3);

                Console.WriteLine($"Simulation Time: {engine.TimeOfDay}:00 | Day of Week: {engine.ReturnDayName(engine.DayOfWeek)} ({engine.DayOfWeek})      \n");

                lock (activeFacilities)
                {
                    foreach (var facility in activeFacilities)
                    {
                        Console.WriteLine($"{facility.Name} ({facility.GetType().Name}) | Online: {facility.IsOnline}      ");
                        Console.WriteLine($"Power Draw: {facility.GetCurrentPowerDraw():F2} kW | Network Load: {facility.NetworkLoad:F2} Mbps      ");
                        Console.WriteLine("--------------------------------------------------");
                    }
                }
                Thread.Sleep(engine.MillisecondsPerHour);
            }

            if (Console.KeyAvailable)
            {
                Console.ReadKey(true);
            }
        }

        public void HandleGridOverload(string message)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("========================================");
            Console.WriteLine(message);
            Console.WriteLine("========================================");
            Console.ResetColor();

            Console.WriteLine("\nEmergency Protocol Required. Grid > 1000kW.");
            Console.WriteLine("1. Execute Automated Priority Load Shedding");
            Console.WriteLine("2. Wait it out (Risk Total Blackout)");
            Console.Write("Select action: ");

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                lock (activeFacilities)
                {
                    foreach (var facility in activeFacilities)
                    {
                        if (facility is CampusStadium || facility.GetType().Name == "RecreationalFacility")
                        {
                            facility.CutPower();
                            Console.WriteLine($"Power cut to: {facility.Name}");
                        }
                    }
                }

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\nGrid Stabilized. Resuming Simulation...");
                Console.ResetColor();
                Thread.Sleep(2000);

                engine.IsOnHold = false;
            }
            else
            {
                Console.WriteLine("Ignoring warning... Unpausing engine...");
                Thread.Sleep(1000);
                engine.IsOnHold = false;
            }
        }

        public void HandleThermalCritical(string facilityName, double temp)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\nWARNING: {facilityName} is overheating at {temp:F1}°C! Auto-throttling network.");
            Console.ResetColor();
            Thread.Sleep(1500);
        }

        private void AddFacilityFlow()
        {
            Console.WriteLine("\n--- ADD NEW FACILITY ---");
            Console.WriteLine("1. Computer Lab");
            Console.WriteLine("2. Esports Arena");
            Console.WriteLine("3. Smart Library");

            int typeChoice = inputHandler.PromptForFacilityType();
            string id = inputHandler.PromptForValidAndUniqueID(activeFacilities);
            string name = inputHandler.PromptForValidName();

            CampusFacility newFacility = null;

            if (typeChoice == 1)
            {
                int maxPcs = inputHandler.PromptForValidMaxPCs("ComputerLab");
                newFacility = new ComputerLab(id, name, maxPcs);
            }
            else if (typeChoice == 2)
            {
                int maxPcs = inputHandler.PromptForValidMaxPCs("ESportsArena");
                newFacility = new ESportsArena(id, name, maxPcs);
            }
            else if (typeChoice == 3)
            {
                newFacility = new SmartLibrary(id, name);
            }

            lock (activeFacilities)
            {
                activeFacilities.Add(newFacility);
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\nSuccessfully added {name} to the active grid.");
            Console.ResetColor();
        }
    }
}