using System;
using System.Collections.Generic;
using System.Linq;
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


                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine("       SMART CAMPUS OPERATIONS");
                Console.WriteLine("========================================");
                Console.WriteLine($"[Simulation Speed: {engine.MillisecondsPerHour}ms / hour]");
                Console.WriteLine("1. View Live Dashboard");
                Console.WriteLine("2. View Detailed Facility Info");
                Console.WriteLine("3. Change Simulation Time Speed");
                Console.WriteLine("4. Manage Facilities (Control Panel)");
                Console.WriteLine("5. Add New Facility");
                Console.WriteLine("6. Remove a Facility");
                Console.WriteLine("7. Save System State");
                Console.WriteLine("8. Load System State");
                Console.WriteLine("9. Reset to Dummy Data");
                Console.WriteLine("10. Run Grid Stress Test");
                Console.WriteLine("11. Exit");
                Console.Write("\nSelect an option: ");


                bool emergencyHandled = false;
                while (!Console.KeyAvailable)
                {
                    if (CheckServerThermals() || CheckGridLoad())
                    {
                        emergencyHandled = true;
                        break;
                    }
                    Thread.Sleep(100); // Check for an emergency every 100ms
                }

                // If an emergency just finished, jump to the top of the loop to redraw the clean menu!
                if (emergencyHandled)
                {
                    continue;
                }

                // If we get here, the user pressed a key. Read it!
                string choice = Console.ReadLine();

                bool needsPause = true;

                try
                {


                    switch (choice)
                    {
                        case "1":
                            MonitorLiveSystem();
                            needsPause = false;
                            break;

                        case "2":
                            ViewFacilityDetails();
                            break;

                        case "3":
                            Console.Write("\nEnter new speed in milliseconds (e.g., 2000 for 2 seconds): ");
                            string speedInput = Console.ReadLine();
                            int newSpeed = validator.ValidateTimeSpeed(speedInput);
                            engine.MillisecondsPerHour = newSpeed;
                            Console.WriteLine($"\nSpeed updated to {newSpeed}ms per simulation hour.");
                            break;

                        case "4":
                            ManageFacilities(); 
                            break;

                        case "5":
                            AddFacilityFlow();
                            break;

                        case "6":
                            Console.Write("\nEnter the 4-digit ID of the facility to remove: ");
                            string idToRemove = validator.ValidateInputID(Console.ReadLine());

                            lock (activeFacilities)
                            {
                                CampusFacility facilityToRemove = activeFacilities.Find(f => f.ID == idToRemove);
                                if (facilityToRemove is ServerRoom)
                                {
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("\n[!] ACCESS DENIED: The core Campus Server cannot be deleted. It is critical infrastructure.");
                                    Console.ResetColor();
                                    Thread.Sleep(2000);
                                    return; // Kick them back to the menu
                                } 
                                else if (facilityToRemove != null)
                                {
                                    activeFacilities.Remove(facilityToRemove);
                                    Console.WriteLine($"\n{facilityToRemove.Name} has been permanently removed from the grid.");
                                }
                                else
                                {
                                    Console.WriteLine("\nFacility ID not found.");
                                }
                            }
                            break;

                        case "7":
                            lock (activeFacilities)
                            {
                                stateManager.Save(activeFacilities, engine.TimeOfDay, engine.DayOfWeek, "campus_state.json");
                            }
                            Console.WriteLine("\nSystem state safely saved to campus_state.json");
                            break;

                        case "8":
                            lock (activeFacilities)
                            {
                                CampusSystemState savedState = stateManager.Load("campus_state.json");
                                activeFacilities.Clear();
                                activeFacilities.AddRange(stateManager.RestoreFacilities(savedState));
                                Console.WriteLine($"\nSystem state loaded. Time restored to {savedState.SimulationHour}:00");
                            }
                            break;

                        case "9":
                            lock (activeFacilities)
                            {
                                activeFacilities.Clear();
                                activeFacilities.AddRange(CampusDataSeeder.GenerateDefaultCampus());
                                Console.WriteLine("\nSystem reset to default dummy data.");
                            }
                            break;

                        case "10":
                            RunGridStressTest();
                            needsPause = true;
                            break;

                        case "11":
                            isRunning = false;
                            engine.Stop();
                            break;

                        default:
                            Console.WriteLine("\nInvalid option. Please enter a number from 1 to 11.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"\n[ERROR]: {ex.Message}");
                    Console.ResetColor();
                }

                // Change this if statement to include needsPause!
                if (isRunning && needsPause)
                {
                    Console.WriteLine("\nPress ENTER to continue...");
                    Console.ReadLine();
                }
            }
        }

        private void MonitorLiveSystem()
        {
            // Tracks the last time we drew the screen
            int lastRenderedTime = -1;

            // Clear once when opening the dashboard
            Console.Clear();

            while (!Console.KeyAvailable )
            {
                // ONLY redraw the console if the background engine's time has changed
                if (engine.TimeOfDay != lastRenderedTime)
                {
                    Console.Clear();

                    Console.WriteLine("==================================================");
                    Console.WriteLine("       LIVE SYSTEM DASHBOARD");
                    Console.WriteLine("==================================================");
                    Console.WriteLine("Press ANY KEY to return to the main menu...\n");

                    Console.WriteLine($"Simulation Time: {engine.TimeOfDay:D2}:00 | Day: {engine.ReturnDayName(engine.DayOfWeek)}");
                    Console.WriteLine("--------------------------------------------------");

                    lock (activeFacilities)
                    {
                        foreach (var facility in activeFacilities)
                        {
                            Console.WriteLine($"{facility.Name,-20} ({facility.GetType().Name}) | Online: {facility.IsOnline}");
                            Console.WriteLine($"Power Draw: {facility.GetCurrentPowerDraw():F2} kW | Network Load: {facility.NetworkLoad:F2} Mbps");
                            Console.WriteLine("--------------------------------------------------");
                        }
                    }

                    // Update the tracker so it waits for the next hour to redraw
                    lastRenderedTime = engine.TimeOfDay;
                }

                // Sleep for just 100ms to keep the "Instant Exit" keypress highly responsive
                Thread.Sleep(100);


                if (CheckServerThermals() || CheckGridLoad())
                {
                    lastRenderedTime = -1;
                }

            }

            // Safely clear the key buffer so the keypress doesn't spill into the main menu
            while (Console.KeyAvailable)
            {
                Console.ReadKey(true);
            }
        }


        public void HandleGridOverload(string message)
        {


            // DELIBERATELY LEFT EMPTY!
            // The background engine will pause time silently. 
            // CheckGridLoad() in the UI thread now handles all interactive visuals.


            //Console.Clear();
            //Console.ForegroundColor = ConsoleColor.Red;
            //Console.WriteLine("========================================");
            //Console.WriteLine(message);
            //Console.WriteLine("========================================");
            //Console.ResetColor();

            //Console.WriteLine("\nEmergency Protocol Required. Grid > 1000kW.");
            //Console.WriteLine("1. Execute Automated Priority Load Shedding");
            //Console.WriteLine("2. Wait it out (Risk Total Blackout)");
            //Console.Write("Select action: ");

            //string choice = Console.ReadLine();

            //if (choice == "1")
            //{
            //    lock (activeFacilities)
            //    {
            //        foreach (var facility in activeFacilities)
            //        {
            //            if (facility is CampusStadium || facility.GetType().Name == "RecreationalFacility")
            //            {
            //                facility.CutPower();
            //                Console.WriteLine($"Power cut to: {facility.Name}");
            //            }
            //        }
            //    }

            //    Console.ForegroundColor = ConsoleColor.Green;
            //    Console.WriteLine("\nGrid Stabilized. Resuming Simulation...");
            //    Console.ResetColor();
            //    Thread.Sleep(2000);

            //    engine.IsOnHold = false;
            //}
            //else
            //{
            //    Console.WriteLine("Ignoring warning... Unpausing engine...");
            //    Thread.Sleep(1000);
            //    engine.IsOnHold = false;
            //}
        }

        private bool CheckServerThermals()
        {
            bool emergencyTriggered = false;
            ServerRoom coreServer = null;

            lock (activeFacilities)
            {
                foreach (var facility in activeFacilities)
                {
                    if (facility is ServerRoom sr)
                    {
                        coreServer = sr;
                        break;
                    }
                }
            }

            if (coreServer != null && coreServer.IsOnline)
            {
                // 1. Check for Critical Crash first (35 Degrees)
                if (coreServer.Temperature >= 35.0)
                {
                    HandleServerCrash(coreServer);
                    engine.ThermalWarningThreshold = 30.0; // Reset threshold for when it is turned back on
                    emergencyTriggered = true;
                }
                else if (coreServer.Temperature >= engine.ThermalWarningThreshold)
                {
                    bool issueResolved = ResolveOverheatEmergency(coreServer);

                    if (!issueResolved)
                    {
                        // Snooze the alarm until it gets 1 degree hotter
                        engine.ThermalWarningThreshold = coreServer.Temperature + 1.0;
                    }
                    else
                    {
                        // User fixed it, reset the alarm.
                        engine.ThermalWarningThreshold = 30.0;
                    }
                    emergencyTriggered = true;
                }
                // 3. Dynamic cooling reset
                else if (coreServer.Temperature < engine.ThermalWarningThreshold - 1.0)
                {
                    engine.ThermalWarningThreshold = Math.Max(30.0, coreServer.Temperature + 0.5);
                }
            }

            engine.IsOnHold = false;

            return emergencyTriggered;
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
            newFacility.RestorePower(); // Start the facility online

            lock (activeFacilities)
            {
                activeFacilities.Add(newFacility);
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\nSuccessfully added {name} to the active grid.");
            Console.ResetColor();
        }


        private void ViewFacilityDetails()
        {
            bool invalidInput = true;
            while (invalidInput)
            {
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine("       FACILITY DIRECTORY");
                Console.WriteLine("========================================");

                CampusFacility[] facilitiesSnapshot;

                // Lock the list briefly to take a safe copy, avoiding thread crashes
                lock (activeFacilities)
                {
                    if (activeFacilities.Count == 0)
                    {
                        Console.WriteLine("No active facilities on the grid.");
                        return;
                    }
                    facilitiesSnapshot = activeFacilities.ToArray();
                }

                // Display the list
                for (int i = 0; i < facilitiesSnapshot.Length; i++)
                {
                    Console.WriteLine($"{i + 1}. {facilitiesSnapshot[i].Name} (ID: {facilitiesSnapshot[i].ID})");
                }

                Console.Write("\nEnter the number of the facility to inspect (or 0 to cancel): ");
                string input = Console.ReadLine();

                if
                    (
                    int.TryParse(input, out int choice) &&
                    choice > 0 &&
                    choice <= facilitiesSnapshot.Length
                    )
                {
                    invalidInput = false;

                    CampusFacility selected = facilitiesSnapshot[choice - 1];

                    int lastRenderedTime = -1;

                    while (!Console.KeyAvailable)
                    {
                        if (engine.TimeOfDay != lastRenderedTime)
                        {
                            Console.Clear();

                            Console.WriteLine("--------------------------------------------------");
                            Console.WriteLine("Press ANY KEY to return to the main menu...\n");
                            Console.WriteLine($"Simulation Time: {engine.TimeOfDay:D2}:00 | Day: {engine.ReturnDayName(engine.DayOfWeek)}");
                            Console.WriteLine("--------------------------------------------------\n");
                            Console.WriteLine("========================================");
                            Console.WriteLine($" DETAILED INFO: {selected.Name.ToUpper()}");
                            Console.WriteLine("========================================");

                            // Base Metrics available to ALL facilities
                            Console.WriteLine($"ID:           {selected.ID}");
                            Console.WriteLine($"Type:         {selected.GetType().Name}");
                            Console.WriteLine($"Status:       {(selected.IsOnline ? "Online" : "Offline")}");
                            Console.WriteLine($"Power Draw:   {selected.GetCurrentPowerDraw():F2} kW");
                            Console.WriteLine($"Network Load: {selected.NetworkLoad:F2} Mbps");

                            // Specific Metrics based on the child class type
                            Console.ForegroundColor = ConsoleColor.Magenta;
                            Console.WriteLine("\n--- Specific Diagnostics ---");

                            if (selected is ServerRoom itFacility)
                            {
                                Console.WriteLine($"Temperature:  {itFacility.Temperature:F1} °C");
                            }

                            if (selected is ComputerLab lab)
                            {
                                Console.WriteLine($"Active PCs:   {lab.ActivePCs} / {lab.MaxPCs}");
                            }
                            else if (selected is ESportsArena arena)
                            {
                                Console.WriteLine($"Active PCs:   {arena.ActivePCs} / {arena.MaxPCs}");
                            }
                            else if (selected is SmartLibrary library)
                            {
                                Console.WriteLine($"Active WiFi Users: {library.ActiveWiFiUsers}");
                            }
                            else if (selected is RecreationalFacility recFacility)
                            {
                                Console.WriteLine($"Live Event Active: {(recFacility.EventActive ? "YES" : "NO")}");
                            }
                            Console.ResetColor();

                        }
                        // Update the tracker so it waits for the next hour to redraw
                        lastRenderedTime = engine.TimeOfDay;
                    }

                    // Sleep for just 100ms to keep the "Instant Exit" keypress highly responsive
                    Thread.Sleep(100);

                    if (CheckServerThermals() || CheckGridLoad())
                    {
                        lastRenderedTime = -1;
                    }
                }



                else if (choice == 0)
                {
                    invalidInput = false;

                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\n[!] Invalid selection.");
                    Console.ResetColor();
                }



            }
        }

        private bool ResolveOverheatEmergency(ServerRoom server)
        {
            engine.IsOnHold = true; // 1. PAUSE THE SIMULATION ENGINE

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("======================================================================");
            Console.WriteLine("         CRITICAL WARNING: SERVER OVERHEAT DETECTED");
            Console.WriteLine("======================================================================");
            Console.ResetColor();

            Console.WriteLine($"\n[!] {server.Name} has reached {server.Temperature:F1}°C!");
            Console.WriteLine("Hardware damage imminent. You must bottleneck a network source to reduce load.\n");

            // 2. Find all active facilities that are NOT the server
            List<CampusFacility> targets = new List<CampusFacility>();
            lock (activeFacilities)
            {
                foreach (var f in activeFacilities)
                {
                    if (f != server && f.IsOnline)
                    {
                        targets.Add(f);
                    }
                }
            }

            if (targets.Count == 0)
            {
                Console.WriteLine("No other active facilities to throttle. Activating emergency server shutdown.");
                server.CutPower();
                server.Temperature = 20.0;
                Console.WriteLine("\nPress ENTER to resume live simulation...");
                Console.ReadLine();
                engine.IsOnHold = false;
                return true;
            }

            bool wasResolved = false;

            // 3. Display interactive target list
            Console.WriteLine("--- ACTIVE NETWORK SOURCES ---");
            for (int i = 0; i < targets.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {targets[i].Name,-20} | Load: {targets[i].NetworkLoad,7:F2} Mbps | Current Throttle: {targets[i].NetworkThrottlePercentage}%");
            }

            // 4. Let the user decide who to bottleneck
            Console.Write("\nSelect the facility number to bottleneck (or 0 to ignore): ");
            if (int.TryParse(Console.ReadLine(), out int choice) && choice > 0 && choice <= targets.Count)
            {
                var target = targets[choice - 1];
                Console.Write($"Enter throttle percentage for {target.Name} (1-100): ");

                if (double.TryParse(Console.ReadLine(), out double throttle) && throttle >= 0 && throttle <= 100)
                {
                    target.NetworkThrottlePercentage = throttle;

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"\n[+] {target.Name} network bandwidth successfully throttled by {throttle}%.");

                    // 5. Artificial cooling flush so we don't instantly trigger the warning again!
                    Console.WriteLine("[+] Emergency liquid cooling flushed through server.");
                    server.Temperature -= 5.0;
                    Console.ResetColor();

                    wasResolved = true;
                }
                else
                {
                    Console.WriteLine("\n[!] Invalid percentage. Throttling failed.");
                }
            }
            else
            {
                Console.WriteLine("\n[!] Emergency override bypassed. Warning: Server may crash.");
            }

            Console.WriteLine("\nPress ENTER to resume live simulation...");
            Console.ReadLine();

            // Safely clear key buffer
            while (Console.KeyAvailable) Console.ReadKey(true);

            return wasResolved;
        }

        private void ManageFacilities()
        {
            Console.Clear();
            Console.WriteLine("==================================================");
            Console.WriteLine("             FACILITY CONTROL PANEL");
            Console.WriteLine("==================================================");

            List<CampusFacility> snapshot = new List<CampusFacility>();

            // 1. Thread-safe snapshot of current facilities
            lock (activeFacilities)
            {
                if (activeFacilities.Count == 0)
                {
                    Console.WriteLine("No active facilities to manage.");
                    Console.WriteLine("Press ENTER to return...");
                    Console.ReadLine();
                    return;
                }
                snapshot = activeFacilities.ToList();
            }

            // 2. Display selection list
            for (int i = 0; i < snapshot.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {snapshot[i].Name,-20} | Online: {snapshot[i].IsOnline,-5} | Throttle: {snapshot[i].NetworkThrottlePercentage}%");
            }

            Console.Write("\nSelect a facility to manage (or 0 to cancel): ");
            if (!int.TryParse(Console.ReadLine(), out int choice) || choice <= 0 || choice > snapshot.Count)
            {
                return; // Cancel or invalid choice
            }

            CampusFacility target = snapshot[choice - 1];

            // 3. Enter the Sub-Menu for the selected facility
            bool managing = true;
            while (managing)
            {
                Console.Clear();
                Console.WriteLine("==================================================");
                Console.WriteLine($"       MANAGING: {target.Name.ToUpper()} ({target.GetType().Name})");
                Console.WriteLine("==================================================");

                // Universal Options (Available to ALL facilities)
                Console.WriteLine($"1. Toggle Power Status   (Current: {(target.IsOnline ? "ON" : "OFF")})");
                Console.WriteLine($"2. Set Network Throttle  (Current: {target.NetworkThrottlePercentage}%)");

                // Polymorphic Options (Unique to specific child classes)
                if (target is CampusStadium stadium)
                {
                    Console.WriteLine($"3. Toggle Live Event     (Current: {(stadium.EventActive ? "ACTIVE" : "INACTIVE")})");
                }
                else if (target is ServerRoom server)
                {
                    Console.WriteLine($"3. Flush Coolant System  (Current Temp: {server.Temperature:F1}°C)");
                }

                Console.WriteLine("0. Return to Main Menu");
                Console.Write("\nSelect action: ");

                string action = Console.ReadLine();
                switch (action)
                {
                    case "1":
                        
                        if (target.IsOnline)
                        {
                            target.CutPower();
                        }
                        else
                        {
                            target.RestorePower();
                        }
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"\n[+] {target.Name} power status changed to: {(target.IsOnline ? "ON" : "OFF")}");
                        Console.ResetColor();
                        Thread.Sleep(1200);
                        break;

                    case "2":
                        Console.Write("\nEnter new throttle percentage (0 = Unthrottled, 100 = Fully Blocked): ");
                        if (double.TryParse(Console.ReadLine(), out double throttle) && throttle >= 0 && throttle <= 100)
                        {
                            target.NetworkThrottlePercentage = throttle;
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine($"\n[+] {target.Name} network throttle adjusted to {throttle}%.");
                            Console.ResetColor();
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\n[!] Invalid percentage. Must be between 0 and 100.");
                            Console.ResetColor();
                        }
                        Thread.Sleep(1200);
                        break;

                    case "3":
                        // Safely apply polymorphic actions
                        if (target is CampusStadium targetStadium)
                        {
                            targetStadium.EventActive = !targetStadium.EventActive;
                            Console.ForegroundColor = ConsoleColor.Magenta;
                            Console.WriteLine($"\n[!] Stadium Event status changed to: {(targetStadium.EventActive ? "ACTIVE" : "INACTIVE")}");
                            Console.ResetColor();
                        }
                        else if (target is ServerRoom targetServerRoom)
                        {
                            targetServerRoom.Temperature = 20.0; // Reset to baseline
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.WriteLine("\n[+] Emergency Coolant Flushed. Server temperature reset to 20.0°C.");
                            Console.ResetColor();
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\n[!] Invalid selection.");
                            Console.ResetColor();
                        }
                        Thread.Sleep(1200);
                        break;

                    case "0":
                        managing = false;
                        break;

                    default:
                        break;
                }
            }
        }


        private void HandleServerCrash(ServerRoom server)
        {
            engine.IsOnHold = true; // Pause time

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("======================================================================");
            Console.WriteLine("          CATASTROPHIC FAILURE: SERVER THERMAL RUNAWAY");
            Console.WriteLine("======================================================================");
            Console.ResetColor();

            Console.WriteLine($"\n[X] {server.Name} reached critical threshold ({server.Temperature:F1}°C)!");
            Console.WriteLine("[X] Hardware protection triggered. The server has forcibly powered down.");
            Console.WriteLine("[X] ALL CAMPUS NETWORK CONNECTIVITY HAS BEEN LOST.\n");

            // Auto-shutoff the server
            server.CutPower();
            server.Temperature = 20.0; // Resets to ambient room temp since it is off

            Console.WriteLine("You must manually restart the server from the Control Panel.");
            Console.WriteLine("\nPress ENTER to acknowledge and return to the live dashboard...");
            Console.ReadLine();

            while (Console.KeyAvailable) Console.ReadKey(true);
            engine.IsOnHold = false; // Resume time
        }

        public void HandleThermalCritical(string facilityName, double temp)
        {

            // DELIBERATELY LEFT EMPTY!
            // The background engine will pause time silently. 
            // The UI thread will now handle all visuals.

            //Console.ForegroundColor = ConsoleColor.Yellow;
            //Console.WriteLine($"\n[BACKGROUND ALERT]: {facilityName} is overheating at {temp:F1}°C!");
            //Console.WriteLine("Simulation paused. Open the Live Dashboard (Option 1) to resolve the emergency.");
            //Console.ResetColor();
        }


        private void RunGridStressTest()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("==================================================");
            Console.WriteLine("           [DEV TOOL] GRID STRESS TEST");
            Console.WriteLine("==================================================");
            Console.ResetColor();

            // 1. ADD THE USER PROMPT
            Console.Write("\nEnter the number of Active Stadiums to spawn (e.g., 1 to 5): ");

            if (!int.TryParse(Console.ReadLine(), out int numStadiums) || numStadiums <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n[!] Invalid input. Stress test aborted.");
                Console.ResetColor();
                return;
            }

            Console.WriteLine($"\nInjecting {numStadiums} artificial heavy loads into the campus grid...");

            lock (activeFacilities)
            {
                // 2. CHANGE THE LOOP LIMIT TO USE numStadiums
                for (int i = 1; i <= numStadiums; i++)
                {
                    // Create stadiums with guaranteed unique IDs (e.g., 9901, 9902)
                    CampusStadium stadium = new CampusStadium($"99{i:D2}", $"Test Stadium Alpha-{i}");

                    // Force a live event to trigger maximum power and network draw
                    stadium.RestorePower();
                    stadium.StartEvent();

                    activeFacilities.Add(stadium);
                    Console.WriteLine($"[+] {stadium.Name} spun up and generating traffic.");
                }
            }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n[!] STRESS TEST DEPLOYED.");
            Console.WriteLine("[!] The simulation engine will process the new loads on the next hour.");
            Console.ResetColor();
        }

        private bool CheckGridLoad()
        {
            bool emergencyTriggered = false;
            double totalPower = 0;

            lock (activeFacilities)
            {
                foreach (var facility in activeFacilities)
                {
                    if (facility.IsOnline)
                    {
                        totalPower += facility.GetCurrentPowerDraw();
                    }
                }
            }

            // 1. Check for Catastrophic Total Blackout (> 1200 kW)
            if (totalPower >= 1200.0)
            {
                HandleTotalBlackout();
                engine.GridWarningThreshold = 1000.0;
                emergencyTriggered = true;
            }
            // 2. Standard Overload Warning (>= 1000 kW)
            else if (totalPower >= engine.GridWarningThreshold)
            {
                bool issueResolved = ResolveGridEmergency(totalPower);

                if (!issueResolved)
                {
                    // Snooze the alarm until the grid draws an extra 50 kW
                    engine.GridWarningThreshold = totalPower + 50.0;
                }
                else
                {
                    // User successfully shed load, reset to baseline
                    engine.GridWarningThreshold = 1000.0;
                }

                engine.IsOnHold = false; // UNPAUSE AFTER THRESHOLD IS SET
                emergencyTriggered = true;
            }
            // 3. Dynamic Threshold Reset
            else if (totalPower < engine.GridWarningThreshold - 50.0)
            {
                engine.GridWarningThreshold = Math.Max(1000.0, totalPower + 10.0);
            }

            return emergencyTriggered;
        }

        private bool ResolveGridEmergency(double totalPower)
        {
            engine.IsOnHold = true; // Pause time

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("======================================================================");
            Console.WriteLine("           CRITICAL WARNING: GRID OVERLOAD DETECTED");
            Console.WriteLine("======================================================================");
            Console.ResetColor();

            Console.WriteLine($"\n[!] Total Campus Power Draw is critically high: {totalPower:F1} kW!");
            Console.WriteLine("Grid failure imminent. You must physically cut power to a facility to shed load.\n");

            List<CampusFacility> targets = new List<CampusFacility>();
            lock (activeFacilities)
            {
                foreach (var f in activeFacilities)
                {
                    if (f.IsOnline) targets.Add(f);
                }
            }

            if (targets.Count == 0) return true;

            bool wasResolved = false;

            // Display interactive target list
            Console.WriteLine("--- ACTIVE POWER SOURCES ---");
            for (int i = 0; i < targets.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {targets[i].Name,-20} | Draw: {targets[i].GetCurrentPowerDraw(),7:F2} kW | Type: {targets[i].GetType().Name}");
            }

            // Let the user act
            Console.Write("\nSelect the facility number to CUT POWER to (or 0 to ignore): ");
            if (int.TryParse(Console.ReadLine(), out int choice) && choice > 0 && choice <= targets.Count)
            {
                var target = targets[choice - 1];
                target.CutPower(); // Shut down the facility completely

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n[+] {target.Name} has been forcibly taken offline. Load shed successfully.");
                Console.ResetColor();
                wasResolved = true;
            }
            else
            {
                Console.WriteLine("\n[!] Emergency override bypassed. Warning: Total blackout imminent.");
            }

            Console.WriteLine("\nPress ENTER to resume live simulation...");
            Console.ReadLine();

            while (Console.KeyAvailable) Console.ReadKey(true); // Clear buffer
            return wasResolved;
        }

        private void HandleTotalBlackout()
        {
            engine.IsOnHold = true;
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("======================================================================");
            Console.WriteLine("          CATASTROPHIC FAILURE: TOTAL GRID BLACKOUT");
            Console.WriteLine("======================================================================");
            Console.ResetColor();

            Console.WriteLine("\n[X] The campus power grid exceeded physical limitations (1200 kW).");
            Console.WriteLine("[X] Main breakers have tripped to prevent fires. ALL FACILITIES ARE OFFLINE.\n");

            lock (activeFacilities)
            {
                foreach (var facility in activeFacilities)
                {
                    if (facility.IsOnline) facility.CutPower();
                }
            }

            Console.WriteLine("You must manually restart each facility from the Control Panel (Option 4).");
            Console.WriteLine("\nPress ENTER to acknowledge and return...");
            Console.ReadLine();
            while (Console.KeyAvailable) Console.ReadKey(true);
            engine.IsOnHold = false;
        }

    }
}