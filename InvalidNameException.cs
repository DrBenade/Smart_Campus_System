using System;

namespace SmartCampusSystem_PR281_Group_S_PM_C
{
    internal class InvalidNameException : Exception
    {
        public InvalidNameException()
        {

        }

        public InvalidNameException(string message) : base(message)
        {

        }
    }
}
