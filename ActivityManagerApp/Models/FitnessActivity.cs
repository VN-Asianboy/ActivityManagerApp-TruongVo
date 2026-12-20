using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ActivityManagerApp.Models
{
    /// <summary>
    /// Represents a fitness activity.
    /// Inherits common activity properties from the Activity base class and includes a location.
    /// </summary>
    public class FitnessActivity : Activity
    {
        /// <summary>
        /// Gets or sets the location where the fitness activity takes place.
        /// </summary>
        public string Location { get; set; } = string.Empty;
    }
}
