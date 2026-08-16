using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartCampusSystem_PR281_Group_S_PM_C
{
    public class UIInputHandler
    {
        private FacilityInputValidation validator = new FacilityInputValidation();

        public string PromptForValidID()
        {
            while (true)
            {
                Console.Write("Enter new Facility ID (4 digits): ");
                string input = Console.ReadLine();
                try
                {
                    return validator.ValidateInputID(input);
                }
                catch (InvalidIDException ex)
                {
                    DisplayError(ex.Message);
                }
            }
        }

        public int PromptForFacilityType()
        {
            while (true)
            {
                Console.Write("Select facility type (1-3): ");
                try
                {
                    return validator.ValidateFacilityChoice(Console.ReadLine());
                }
                catch (Exception ex) // Catches InvalidFacilityTypeException
                {
                    DisplayError(ex.Message);
                }
            }
        }

        public string PromptForValidAndUniqueID(List<CampusFacility> activeFacilities)
        {
            while (true)
            {
                Console.Write("Enter new Facility ID (4 digits): ");
                try
                {
                    return validator.ValidateUniqueID(Console.ReadLine(), activeFacilities);
                }
                catch (Exception ex) when (ex is InvalidIDException || ex is DuplicateIDException)
                {
                    DisplayError(ex.Message);
                }
            }
        }

        public string PromptForValidName()
        {
            while (true)
            {
                Console.Write("Enter new Facility Name: ");
                string input = Console.ReadLine();
                try
                {
                    return validator.ValidateInputName(input);
                }
                catch (InvalidNameException ex)
                {
                    DisplayError(ex.Message);
                }
            }
        }

        public int PromptForValidMaxPCs(string facilityType)
        {
            while (true)
            {
                Console.Write($"Enter Maximum PCs for this {facilityType}: ");
                string input = Console.ReadLine();
                try
                {
                    return validator.ValidateInputMaxPCs(input, facilityType);
                }
                catch (InvalidMaxPCsException ex)
                {
                    DisplayError(ex.Message);
                }
            }
        }

        private void DisplayError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[!] Invalid Input: {message} Please try again.\n");
            Console.ResetColor();
        }
    }
}