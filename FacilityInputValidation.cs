using System;
using System.Collections.Generic;

namespace SmartCampusSystem_PR281_Group_S_PM_C
{
    internal class FacilityInputValidation
    {
        public string ValidateInputID(string _id)
        {
            if (String.IsNullOrWhiteSpace(_id))
            {
                throw new InvalidIDException("ID can not be empty.");
            }
            
            _id = _id.Trim();
            
            if (_id.Length != 4)
            {
                throw new InvalidIDException("ID must be exactly 4 digits long.");
            }
            else if (!(int.TryParse(_id, out _)))
            {
                throw new InvalidIDException("ID can not contain non-numeric characters.");
            }
            return _id;
        }

        public string ValidateInputName(string _name)
        {
            if (String.IsNullOrWhiteSpace(_name))
            {
                throw new InvalidNameException("Name can not be empty.");
            }

            _name = _name.Trim();
            
            if (_name.Length > 50)
            {
                throw new InvalidNameException("Name can not be longer than 50 characters.");
            }
            else
            {
                return _name;
            }
        }

        public int ValidateInputMaxPCs(string _maxPcsString, string _facilityType)
        {
            if (String.IsNullOrWhiteSpace(_maxPcsString))
            {
                throw new InvalidMaxPCsException("Max PCs can not be empty.");
            }
            else if (_facilityType != "ComputerLab" && _facilityType != "ESportsArena")
            {
                throw new InvalidMaxPCsException("Invalid facility type.");
            }
            else if (!int.TryParse(_maxPcsString, out int _maxPcs))
            {
                throw new InvalidMaxPCsException("Max PCs must be a valid integer.");
            }
            else if (_maxPcs < 0)
            {
                throw new InvalidMaxPCsException("Max PCs can not be negative.");
            }
            else if (_facilityType == "ComputerLab" && _maxPcs > 50)
            {
                throw new InvalidMaxPCsException("Max PCs for Computer Lab can not exceed 50.");
            }
            else if (_facilityType == "ESportsArena" && _maxPcs > 20)
            {
                throw new InvalidMaxPCsException("Max PCs for ESports Arena can not exceed 20.");
            }
            else
            {
                return _maxPcs;
            }
        }


        /// DUPLICATE ID CHECK 
        public string ValidateUniqueID(string _id, List<CampusFacility> activeFacilities)
        {
            // First, make sure it passes the basic format rules
            string validFormatId = ValidateInputID(_id);

            // Then, check if it already exists in the live system
            foreach (var facility in activeFacilities)
            {
                if (facility.ID == validFormatId)
                {
                    throw new DuplicateIDException($"A facility with ID '{validFormatId}' already exists in the system.");
                }
            }

            return validFormatId;
        }

        public int ValidateMenuSelection(string _choice, int _minOption, int _maxOption)
        {
            if (String.IsNullOrWhiteSpace(_choice))
            {
                throw new InvalidMenuSelectionException("Menu choice can not be empty.");
            }
            else if (!int.TryParse(_choice, out _))
            {
                throw new InvalidMenuSelectionException("Menu choice must be a number.");
            }
            
            int numericChoice = int.Parse(_choice);

            if (numericChoice < _minOption || numericChoice > _maxOption)
            {
                throw new InvalidMenuSelectionException($"Please select a valid option between {_minOption} and {_maxOption}.");
            }

            return numericChoice;
        }

        public int ValidateTimeSpeed(string _speedString)
        {
            if (String.IsNullOrWhiteSpace(_speedString))
            {
                throw new InvalidTimeSpeedException("Simulation speed can not be empty.");
            }
            else if (!int.TryParse(_speedString, out int _))
            {
                throw new InvalidTimeSpeedException("Speed must be a valid number (milliseconds).");
            }

            int speed = int.Parse(_speedString);

            // Prevent from making it too fast (crashes console) or too slow (boring)
            if (speed < 500 || speed > 20000)
            {
                throw new InvalidTimeSpeedException("Speed must be between 500ms and 20000ms per hour.");
            }

            return speed;
        }

        public int ValidateFacilityChoice(string _choiceString)
        {
            if (String.IsNullOrWhiteSpace(_choiceString))
            {
                throw new InvalidFacilityTypeException("Choice can not be empty.");
            }
            else if (!int.TryParse(_choiceString, out int _))
            {
                throw new InvalidFacilityTypeException("Choice must be a number.");
            }

            int choice = int.Parse(_choiceString);
            
            if (choice < 1 || choice > 3)
            {
                throw new InvalidFacilityTypeException("Please select a valid facility type (1-3).");
            }
            return choice;
        }




    }
}
