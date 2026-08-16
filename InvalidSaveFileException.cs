using System;

namespace SmartCampusSystem_PR281_Group_S_PM_C
{
    public class InvalidSaveFileException : Exception
    {
        public InvalidSaveFileException(string message) : base(message)
        {
        }

        public InvalidSaveFileException(string message, Exception innerException)
            : base(message, innerException)
        {
        }


    }
}
