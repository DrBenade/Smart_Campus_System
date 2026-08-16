using System;
using System.Collections.Generic;
using System.Threading;

namespace SmartCampusSystem_PR281_Group_S_PM_C
{

    class Program
    {
        private const string SaveFile = "campus_state.json";

        static void Main(string[] args)
        {
            Console.WriteLine("Booting Smart Campus System...");

            // 1. Initialize Developer B's State Management System
            ISystemStateStorage storage = new JsonSystemStateStorage();
            CampusStateManager stateManager = new CampusStateManager(storage);

            List<CampusFacility> activeFacilities;
            int startingHour = 7;
            int startingDay = 1;

            // 2. Try to load saved state, fallback to default if missing or corrupt
            try
            {
                CampusSystemState savedState = stateManager.Load(SaveFile);
                activeFacilities = stateManager.RestoreFacilities(savedState);
                startingHour = savedState.SimulationHour;
                startingDay = savedState.DayOfWeek;

                Console.WriteLine($"System state loaded successfully. Last saved: {savedState.SavedAt}");
            }
            catch (InvalidSaveFileException ex)
            {
                Console.WriteLine($"Save file not found or invalid ({ex.Message}). Generating default campus data...");
                activeFacilities = CreateDefaultCampus();
            }

            // 3. Initialize Developer C's Multithreaded Engine
            SimulationEngine engine = new SimulationEngine(activeFacilities, startingHour);
            engine.Start();

            Thread.Sleep(50); // Brief pause to allow the thread to spin up

            // 4. Initialize Developer D's UI Manager 
            // (We pass the raw list now, since Developer B's manager doesn't hold the list in memory permanently)
            UIManager uiManager = new UIManager(engine, activeFacilities);

            engine.OnGridOverload += uiManager.HandleGridOverload;
            engine.OnThermalCritical += uiManager.HandleThermalCritical;

            // 5. Hand over control to the Front-End Loop
            uiManager.RunMainMenu();

            // --- PHASE 5: THE GRACEFUL SHUTDOWN ---
            Console.WriteLine("\nInitiating graceful shutdown...");

            // Stop Developer C's Thread
            engine.Stop();

            // Save using Developer B's State Manager
            try
            {
                stateManager.Save(activeFacilities, engine.TimeOfDay, engine.DayOfWeek, SaveFile);
                Console.WriteLine($"State successfully saved to {SaveFile}. Goodbye!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to save state during shutdown: {ex.Message}");
            }

            Environment.Exit(0);
        }

        // Retained from Developer B's original work to act as our fallback data!
        private static List<CampusFacility> CreateDefaultCampus()
        {
            List<CampusFacility> facilities = new List<CampusFacility>
            {
                new ServerRoom("1001", "CampusServer"),
                new ComputerLab("2001", "LabAlpha", 40),
                new ComputerLab("2002", "LabBeta", 50),
                new ComputerLab("2003", "LabEcho", 20),
                new ComputerLab("2004", "LabRomeo", 30),
                new ComputerLab("2005", "LabFoxtrot", 40),
                new SmartLibrary("3001", "SmartLibrary"),
                new ESportsArena("4001", "ESportsArena", 20),
                new CampusStadium("5001", "CampusStadium")
            };

            foreach (var fac in facilities)
            {
                fac.RestorePower();
            }
            return facilities;
        }
    }
}
