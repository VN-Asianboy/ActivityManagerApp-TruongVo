
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using ActivityManagerApp.Models;
using FileHelpers;

namespace ActivityManagerApp.DataAccess
{
    /// <summary>
    /// Represents an entertainment activity record in the CSV file.
    /// Defines the CSV field structure and data conversion format used by the FileHelpers library.
    /// </summary>
    [DelimitedRecord(",")]
    public class EntertainmentCsvRecord
    {
        /// <summary>
        /// Gets or sets the scheduled date and time of the activity.
        /// </summary>
        [FieldConverter(ConverterKind.Date, "d/M/yyyy H:mm")]
        public DateTime DateStartTime;

        /// <summary>
        /// Gets or sets the title of the entertainment activity.
        /// </summary>
        public string Title;

        /// <summary>
        /// Gets or sets the participation cost of the activity.
        /// </summary>
        public decimal Cost;

        /// <summary>
        /// Gets or sets the minimum number of participants required.
        /// </summary>
        public int MinParticipants;
    }

    /// <summary>
    /// Manages reading, writing and adding entertainment activity records using a CSV file and the FileHelpers library.
    /// </summary>
    public class EntertainmentCsvManager
    {
        private readonly string filePath;

        /// <summary>
        /// Initializes the entertainment CSV manager with the specified file path.
        /// </summary>
        /// <param name="filePath">
        /// The path to the entertainment activities CSV file.
        /// </param>
        public EntertainmentCsvManager(string filePath)
        {
            this.filePath = filePath;
        }

        /// <summary>
        /// Reads entertainment activity records from the CSV file and converts them into EntertainmentActivity objects.
        /// </summary>
        /// <returns>
        /// A list of entertainment activities read from the CSV file.
        /// Returns an empty list if the file contains no activity records.
        /// </returns>
        public List<EntertainmentActivity> ReadActivities()
        {
            string[] lines = File.ReadAllLines(filePath);
            if (lines.Length <= 1) return new List<EntertainmentActivity>();

            var engine = new FileHelperEngine<EntertainmentCsvRecord>();

            string[] dataLines = new string[lines.Length - 1];
            Array.Copy(lines, 1, dataLines, 0, dataLines.Length);

            EntertainmentCsvRecord[] records = engine.ReadString(string.Join(Environment.NewLine, dataLines));
            var activities = new List<EntertainmentActivity>();

            foreach (var record in records)
            {
                activities.Add(new EntertainmentActivity
                {
                    DateStartTime = record.DateStartTime,
                    Title = record.Title,
                    Cost = record.Cost,
                    MinParticipants = record.MinParticipants
                });
            }
            return activities;
        }

        /// <summary>
        /// Writes the supplied entertainment activities to the CSV file, replacing its existing contents.
        /// </summary>
        /// <param name="activities">
        /// The list of entertainment activities to write to the CSV file.
        /// </param>
        public void WriteActivities(List<EntertainmentActivity> activities)
        {
            var records = new List<EntertainmentCsvRecord>();
            foreach (var activity in activities)
            {
                records.Add(new EntertainmentCsvRecord
                {
                    DateStartTime = activity.DateStartTime,
                    Title = activity.Title,
                    Cost = activity.Cost,
                    MinParticipants = activity.MinParticipants
                });
            }

            var engine = new FileHelperEngine<EntertainmentCsvRecord>();
            engine.HeaderText = "DateStartTime,Title,Cost,MinParticipants";
            engine.WriteFile(filePath, records);
        }

        /// <summary>
        /// Adds a new entertainment activity to the existing CSV records.
        /// Reads the current records, adds the new activity, and writes the updated list back to the CSV file.
        /// </summary>
        /// <param name="activity">
        /// The entertainment activity to add.
        /// </param>
        public void AddActivity(EntertainmentActivity activity)
        {
            List<EntertainmentActivity> activities = ReadActivities();
            activities.Add(activity);
            WriteActivities(activities);
        }
    }
}
