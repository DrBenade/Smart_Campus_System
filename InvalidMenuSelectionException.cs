using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartCampusSystem_PR281_Group_S_PM_C
{
    public class InvalidMenuSelectionException : Exception
    {
        public InvalidMenuSelectionException()
        {

        }

        public InvalidMenuSelectionException(string message) : base(message)
        {

        }


    }
}
