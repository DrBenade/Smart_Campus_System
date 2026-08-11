using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
            else if (_id.Trim().Length != 4)
            {
                throw new InvalidIDException("ID must be exactly 4 digits long.");
            }
            else if (!(int.TryParse(_id, out _)))
            {
                throw new InvalidIDException("ID can not contain non-numeric characters.");
            }
            else if (_id.Trim().Length > 4)
            {
                throw new InvalidIDException("ID can not be longer than 4 digits.");
            }
            return _id;
        }

        public string ValidateInputName(string _name)
        {
            if (String.IsNullOrWhiteSpace(_name))
            {
                throw new InvalidNameException("Name can not be empty.");
            }
            else if (_name.Trim().Length > 20)
            {
                throw new InvalidNameException("Name can not be longer than 20 characters.");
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

    }
}
