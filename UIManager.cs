using System;
using System.Collections.Generic;
using System.Threading;

namespace SmartCampusSystem_PR281_Group_S_PM_C
{
    public class UIManager
    {
        private SimulationEngine engine;
        private List<CampusFacility> activeFacilities;

        // Dependency Injection updated to take the raw list
        public UIManager(SimulationEngine engine, List<CampusFacility> activeFacilities)
        {
            this.engine = engine;
            this.activeFacilities = activeFacilities;
        }

        public void RunMainMenu()
        {
            bool isRunning = true;
            while (isRunning)
            {
                Thread.Sleep(100);

                if (engine.IsOnHold) continue;

                Console.Clear();
                Console.WriteLine("=== SMART CAMPUS INFRASTRUCTURE HUB ===");
                Console.WriteLine("1. View Live Dashboard (Monitor Mode)");
                Console.WriteLine("2. Add New Computer Lab (CRUD)");
                Console.WriteLine("3. Trigger Manual Esports Event (Data Spike Test)");
                Console.WriteLine("4. Save and Exit");
                Console.Write("Select an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        MonitorLiveSystem();
                        break;

                    case "2":
                        try
                        {
                            Console.WriteLine("\n--- ADD NEW FACILITY ---");
                            Console.Write("Enter new Facility ID (4 digits): ");
                            string id = Console.ReadLine();

                            Console.Write("Enter new Facility Name: ");
                            string name = Console.ReadLine();

                            Console.Write("Enter Maximum PCs for this Lab: ");
                            int maxPcs = int.Parse(Console.ReadLine());

                            // We now lock directly on the shared active list
                            lock (activeFacilities)
                            {
                                double currentTotalPower = 0;
                                foreach (var fac in activeFacilities)
                                {
                                    currentTotalPower += fac.GetCurrentPowerDraw();
                                }

                                if (currentTotalPower + 35.0 > 500.0)
                                {
                                    throw new GridCapacityExceededException(name);
                                }

                                activeFacilities.Add(new ComputerLab(id, name, maxPcs));
                            }

                            Console.WriteLine($"\nSuccessfully added {name}. Press any key...");
                            Console.ReadKey();
                        }
                        catch (GridCapacityExceededException ex)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\n" + ex.Message);
                            Console.ResetColor();
                            Console.WriteLine("Press any key to return to menu...");
                            Console.ReadKey();
                        }
                        catch (Exception ex)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\nERROR: " + ex.Message);
                            Console.ResetColor();
                            Console.WriteLine("Press any key to return...");
                            Console.ReadKey();
                        }
                        break;

                    case "3":
                        lock (activeFacilities)
                        {
                            activeFacilities.Add(new ESportsArena("9999", "Surprise Tournament Arena", 50));
                        }
                        Console.WriteLine("\nSurprise Tournament Initiated! Grid load spiking...");
                        Thread.Sleep(2000);
                        break;

                    case "4":
                        isRunning = false;
                        break;
                }
            }
        }

        private void MonitorLiveSystem()
        {
            Console.Clear();
            Console.WriteLine("--- LIVE SYSTEM DASHBOARD ---");
            Console.WriteLine("Press ANY KEY to return to the main menu...\n");

            while (!Console.KeyAvailable)
            {
                Console.SetCursorPosition(0, 3);

                Console.WriteLine($"Simulation Time: {engine.TimeOfDay}:00 | Day of Week: {engine.DayOfWeek}      \n");

                lock (activeFacilities)
                {
                    foreach (var facility in activeFacilities)
                    {
                        Console.WriteLine($"{facility.Name} ({facility.GetType().Name}) | Online: {facility.IsOnline}      ");
                        Console.WriteLine($"Power Draw: {facility.GetCurrentPowerDraw():F2} kW | Network Load: {facility.NetworkLoad:F2} Mbps      ");
                        Console.WriteLine("--------------------------------------------------");
                    }
                }
                Thread.Sleep(1000);
            }
            Console.ReadKey(true);
        }

        public void HandleGridOverload(string message)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("========================================");
            Console.WriteLine(message);
            Console.WriteLine("========================================");
            Console.ResetColor();

            Console.WriteLine("\nEmergency Protocol Required. Grid > 500kW.");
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
    }
}