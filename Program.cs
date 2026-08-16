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

            // 1. Initialize Data and Storage
            List<CampusFacility> campusFacilities = CampusDataSeeder.GenerateDefaultCampus();
            CampusStateManager stateManager = new CampusStateManager(new JsonSystemStateStorage());

            // 2. Instantiate the Background Engine
            SimulationEngine engine = new SimulationEngine(campusFacilities, 8);

            // 3. Instantiate the UI Manager
            UIManager ui = new UIManager(engine, campusFacilities, stateManager);

            // 4. Subscribe the UI to the Engine's events
            engine.OnGridOverload += ui.HandleGridOverload;
            engine.OnThermalCritical += ui.HandleThermalCritical;

            // 5. Start the background simulation thread
            engine.Start();

            // 6. Launch the Main Menu on the primary thread
            ui.RunMainMenu();

            // 7. Graceful Shutdown (Triggers when user selects "Exit" in the UI)
            Console.WriteLine("System successfully shut down.");
        }
    }
}
