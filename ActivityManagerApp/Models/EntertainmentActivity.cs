using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ActivityManagerApp.Models
{
    /// <summary>
    /// Represents an entertainment activity.
    /// Inherits common activity properties from the Activity base class and includes a minimum participant requirement.
    /// </summary>
    public class EntertainmentActivity : Activity
    {
        /// <summary>
        /// Gets or sets the minimum number of participants requiredfor the entertainment activity.
        /// </summary>
        public int MinParticipants { get; set; }
    }
}
