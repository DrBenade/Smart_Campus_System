using System;
using System.Collections.Generic;

namespace SmartCampusSystem_PR281_Group_S_PM_C
{
    // This class connects the live campus objects to the storage class.
    public class CampusStateManager
    {
        private readonly ISystemStateStorage storage;

        public CampusStateManager(ISystemStateStorage storage)
        {
            this.storage = storage ?? throw new ArgumentNullException("storage");
        }

        public void Save(List<CampusFacility> facilities, int simulationHour, int dayOfWeek, string filePath)
        {
            CampusSystemState state = CreateState(facilities, simulationHour, dayOfWeek);
            storage.Save(state, filePath);
        }

        public CampusSystemState Load(string filePath)
        {
            return storage.Load(filePath);
        }

        // Turns the live objects into simple data that can safely be written to JSON.
        private CampusSystemState CreateState(List<CampusFacility> facilities, int simulationHour, int dayOfWeek)
        {
            if (facilities == null)
            {
                throw new ArgumentNullException("facilities");
            }

            CampusSystemState state = new CampusSystemState
            {
                SimulationHour = simulationHour,
                DayOfWeek = dayOfWeek,
                SavedAt = DateTime.Now
            };

            foreach (CampusFacility facility in facilities)
            {
                state.Facilities.Add(CreateFacilityState(facility));
            }

            return state;
        }

        private FacilityState CreateFacilityState(CampusFacility facility)
        {
            FacilityState saved = new FacilityState
            {
                FacilityType = facility.GetType().Name,
                ID = facility.ID,
                Name = facility.Name,
                IsOnline = facility.IsOnline,
                NetworkLoad = facility.NetworkLoad,
                CurrentPowerDraw = facility.CurrentPowerDraw,
                MaxPowerDraw = facility.MaxPowerDraw,
                MinPowerDraw = facility.MinPowerDraw,
                MaxBandwidth = facility.MaxBandwidth
            };

            ServerRoom serverRoom = facility as ServerRoom;
            ComputerLab computerLab = facility as ComputerLab;
            ESportsArena eSportsArena = facility as ESportsArena;
            SmartLibrary smartLibrary = facility as SmartLibrary;
            CampusStadium stadium = facility as CampusStadium;
            ITFacility itFacility = facility as ITFacility;
            RecreationalFacility recreationalFacility = facility as RecreationalFacility;

            if (itFacility != null)
            {
                saved.Temperature = itFacility.Temperature;
            }

            if (computerLab != null)
            {
                saved.ActivePCs = computerLab.ActivePCs;
                saved.MaxPCs = computerLab.MaxPCs;
            }
            else if (eSportsArena != null)
            {
                saved.ActivePCs = eSportsArena.ActivePCs;
                saved.MaxPCs = eSportsArena.MaxPCs;
            }

            if (smartLibrary != null)
            {
                saved.ActiveWiFiUsers = smartLibrary.ActiveWiFiUsers;
            }

            if (recreationalFacility != null)
            {
                saved.EventActive = recreationalFacility.EventActive;
            }

            return saved;
        }

        public List<CampusFacility> RestoreFacilities(CampusSystemState state)
        {
            if (state == null || state.Facilities == null)
            {
                throw new InvalidSaveFileException("The saved campus state is empty.");
            }

            List<CampusFacility> facilities = new List<CampusFacility>();

            foreach (FacilityState saved in state.Facilities)
            {
                CampusFacility facility = CreateFacility(saved);
                ApplySavedValues(facility, saved);
                facilities.Add(facility);
            }

            return facilities;
        }

        // The facility type stored in the file decides which class gets created.
        private CampusFacility CreateFacility(FacilityState saved)
        {
            if (saved == null || string.IsNullOrWhiteSpace(saved.FacilityType))
            {
                throw new InvalidSaveFileException("A facility in the save file is missing its type.");
            }

            switch (saved.FacilityType)
            {
                case "ServerRoom":
                    return new ServerRoom(saved.ID, saved.Name);
                case "ComputerLab":
                    return new ComputerLab(saved.ID, saved.Name, saved.MaxPCs);
                case "ESportsArena":
                    return new ESportsArena(saved.ID, saved.Name, saved.MaxPCs);
                case "SmartLibrary":
                    return new SmartLibrary(saved.ID, saved.Name);
                case "CampusStadium":
                    return new CampusStadium(saved.ID, saved.Name);
                default:
                    throw new InvalidSaveFileException("Unknown facility type: " + saved.FacilityType);
            }
        }

        private void ApplySavedValues(CampusFacility facility, FacilityState saved)
        {
            facility.RestoreSavedState(saved.IsOnline, saved.CurrentPowerDraw, saved.NetworkLoad);

            ITFacility itFacility = facility as ITFacility;
            if (itFacility != null)
            {
                itFacility.RestoreTemperature(saved.Temperature);
            }

            ComputerLab computerLab = facility as ComputerLab;
            if (computerLab != null)
            {
                computerLab.RestoreUsage(saved.ActivePCs);
            }

            ESportsArena eSportsArena = facility as ESportsArena;
            if (eSportsArena != null)
            {
                eSportsArena.RestoreUsage(saved.ActivePCs);
            }

            SmartLibrary smartLibrary = facility as SmartLibrary;
            if (smartLibrary != null)
            {
                smartLibrary.RestoreUsage(saved.ActiveWiFiUsers);
            }

            RecreationalFacility recreationalFacility = facility as RecreationalFacility;
            if (recreationalFacility != null)
            {
                recreationalFacility.RestoreEventState(saved.EventActive);
            }
        }
    }
}
