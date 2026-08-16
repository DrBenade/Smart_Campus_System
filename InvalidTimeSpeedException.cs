using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartCampusSystem_PR281_Group_S_PM_C
{
    internal class InvalidTimeSpeedException : Exception
    {
        public InvalidTimeSpeedException() 
        {
        
        }

        public InvalidTimeSpeedException(string message) : base(message)
        {

        }
    }
}
