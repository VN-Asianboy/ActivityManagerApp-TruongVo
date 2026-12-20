using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ActivityManagerApp.Models
{
    /// <summary>
    /// Represents the base class for all activity types.
    /// Contains the common properties shared by fitness
    /// and entertainment activities.
    /// </summary>
    public abstract class Activity
    {
        /// <summary>
        /// Gets or sets the scheduled date and time of the activity.
        /// </summary>
        public DateTime DateStartTime { get; set; }

        /// <summary>
        /// Gets or sets the title or name of the activity.
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the participation cost of the activity.
        /// </summary>
        public decimal Cost { get; set; }
    }
}
