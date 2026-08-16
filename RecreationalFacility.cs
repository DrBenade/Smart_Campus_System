using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartCampusSystem_PR281_Group_S_PM_C
{
    public abstract class RecreationalFacility : CampusFacility
    {
        public bool EventActive { get; protected set; }

        public RecreationalFacility(string _id, string _name) : base(_id, _name) { }

        public void RestoreEventState(bool eventActive)
        {
            EventActive = eventActive;
        }


    }
}
