# Smart_Campus_System

## File I/O Bonus Feature

The system can save the current campus state to a JSON file and load it again later.

### How it works

- `ISystemStateStorage` defines the save/load behaviour.
- `JsonSystemStateStorage` handles the JSON file.
- `CampusStateManager` converts the live campus objects into saved data and rebuilds them when loading.
- `CampusSystemState` stores the simulation time and all facilities.
- `FacilityState` stores the values needed for each facility.
- `InvalidSaveFileException` is used when the save file is missing or invalid.

The save file is called `campus_state.json` and is created in the same folder as the program.

### Menu options

1. Show facilities
2. Simulate one hour
3. Save system state
4. Load system state
5. Exit

The saved facility type is used when loading so that a `ServerRoom` is recreated as a `ServerRoom`, a `ComputerLab` as a `ComputerLab`, and so on.
