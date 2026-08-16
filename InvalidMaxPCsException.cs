using System;

namespace SmartCampusSystem_PR281_Group_S_PM_C
{
    internal class InvalidMaxPCsException : Exception
    {
        public InvalidMaxPCsException()
        {

        }
        public InvalidMaxPCsException(string message) : base(message)
        {

        }
    }
}
