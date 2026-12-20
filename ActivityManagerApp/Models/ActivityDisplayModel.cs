using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ActivityManagerApp.Models
{
    /// <summary>
    /// Represents a combined display model for fitness and entertainment activities in the application.
    /// Provides a common structure for displaying different activity types in the DataGridView.
    /// </summary>
    public class ActivityDisplayModel
    {
        /// <summary>
        /// Gets or sets the type of activity, either Fitness or Entertainment.
        /// </summary>
        public string ActivityType { get; set; } = string.Empty;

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

        /// <summary>
        /// Gets or sets the location of a fitness activity.
        /// This property is not applicable to entertainment activities.
        /// </summary>
        public string Location { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the minimum number of participants required for an entertainment activity.
        /// This property is not applicable to fitness activities.
        /// </summary>
        public int? MinParticipants { get; set; }
    }
}
