# Smart Campus IT & Infrastructure Monitor

## System Overview
The Smart Campus IT & Infrastructure Monitor is a real-time, console-based C# application that simulates, monitors, and manages power consumption and network bandwidth across various university facilities. The system features an automated background simulation clock that dynamically shifts workloads based on the time of day, handles user-triggered manual overrides, and includes an automated safety protocol to prevent campus grid failures. 

## How to Run the Application
1. Open the solution (`.sln`) in Visual Studio.
2. Build the project to ensure all NuGet packages (if any) and dependencies are restored.
3. Run the application. 
4. Navigate the system using the on-screen console menu. You can view the live dashboard, add or remove facilities, manually trigger spikes, or adjust the simulation speed.

## Key Design Decisions

* **OOP Architecture:** To maximize Object-Oriented Programming (OOP) design, the system uses a deeply layered class hierarchy rather than a flat structure. `CampusFacility` serves as the abstract base class, branching into intermediate classes (`ITFacility`, `RecreationalFacility`), which further branch into concrete classes like `ServerRoom`, `ComputerLab`, and `CampusStadium`.
* **Interfaces:** The system relies on strict contracts using the `IMonitorable` and `IPowerConsumer` interfaces. This guarantees that the background thread can safely interact with any facility to update metrics or check power draws without knowing the specific concrete class.
* **Domain-Specific Rule (Campus Grid Safety Protocol):** The system enforces a strict domain rule. The campus has a global power limit (e.g., 500kW) and server rooms have a thermal limit of 28°C. If the grid exceeds 90% capacity, the system automatically sheds load by cutting power to low-priority `RecreationalFacilities` to keep critical `ServerRooms` online. If a server runs too hot, its network bandwidth is automatically throttled by 50%.
* **Exception Handling:** Robust `try-catch` blocks are implemented in the UI, and custom exceptions like `GridCapacityExceededException` are thrown to handle logical domain errors, such as a user attempting to add a facility when the grid is maxed out.

## Data Persistence & File I/O (Bonus Feature)
To prevent installation issues during presentations, this system strictly avoids SQL. Instead, live facility data is stored in memory using C# `List` collections. When the application closes or saves, it utilizes File I/O and `System.Text.Json` to serialize the system state to a `.json` file. 

**Important JSON Design Decision:** Because we serialize a list of abstract `CampusFacility` objects, standard deserialization would crash. We solved this by implementing `[JsonDerivedType]` attributes at the top of our base class, explicitly instructing the JSON reader on how to rebuild specific child classes like `ServerRoom` or `ComputerLab`.

## Explanation of Multithreading and Events

**The Simulation Engine (Background Thread):**
The core of the simulation runs on an independent background thread, completely separate from the main user menu. This `SimulationEngine` acts as a clock (where a customizable real-world delay equals one simulation hour). As time ticks forward, the thread dynamically adjusts the "bounds" of randomized data for each facility. For example, `CampusStadium` causes a massive power spike for evening events, while `ServerRoom` network bandwidth maxes out at 02:00 for nightly backups.

**Thread Synchronization (Locks):**
Because the background thread constantly loops to update facility metrics while the main UI thread might simultaneously attempt to add or remove facilities, we utilized `lock()` statements around our active facility lists. This synchronization prevents cross-thread collisions and `CollectionModifiedException` crashes, ensuring thread safety.

**Custom Events & Delegates:**
The background thread continuously monitors the grid. If the power limit is breached or a server overheats, the background thread safely triggers custom events (`OnGridOverload` and `OnThermalCritical`) using delegates. The main thread subscribes to these events; when fired, the UI intercepts them, safely pauses the simulation, and flashes a critical warning to the user, forcing them into an Emergency Override Menu to resolve the overload.
