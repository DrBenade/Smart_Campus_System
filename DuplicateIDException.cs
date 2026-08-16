using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartCampusSystem_PR281_Group_S_PM_C
{
    internal class DuplicateIDException : Exception
    {
        public DuplicateIDException()
        {

        }

        public DuplicateIDException(string message) : base(message)
        {

        }

    }
}
