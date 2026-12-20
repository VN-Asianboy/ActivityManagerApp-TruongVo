
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using ActivityManagerApp.Models;
using CsvHelper;
using CsvHelper.Configuration;

namespace ActivityManagerApp.DataAccess
{
    /// <summary>
    /// Manages reading, writing and adding fitness activity records using a CSV file and the CsvHelper library.
    /// </summary>
    public class FitnessCsvManager
    {
        private readonly string filePath;

        /// <summary>
        /// Initializes the fitness CSV manager with the specified file path.
        /// </summary>
        /// <param name="filePath">
        /// The path to the fitness activities CSV file.
        /// </param>
        public FitnessCsvManager(string filePath)
        {
            this.filePath = filePath;
        }

        private CsvConfiguration CreateConfiguration()
        {
            return new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true
            };
        }

        /// <summary>
        /// Reads fitness activity records from the CSV file and converts them into FitnessActivity objects.
        /// </summary>
        /// <returns>
        /// A list of fitness activities read from the CSV file.
        /// </returns>
        public List<FitnessActivity> ReadActivities()
        {
            using (var reader = new StreamReader(filePath))
            using (var csv = new CsvHelper.CsvReader(reader, CreateConfiguration()))
            {
                csv.Context.RegisterClassMap<FitnessActivityMap>();
                return csv.GetRecords<FitnessActivity>().ToList();
            }
        }

        /// <summary>
        /// Writes the supplied fitness activities to the CSV file, replacing its existing contents.
        /// </summary>
        /// <param name="activities">
        /// The list of fitness activities to write to the CSV file.
        /// </param>
        public void WriteActivities(List<FitnessActivity> activities)
        {
            using (var writer = new StreamWriter(filePath, false))
            using (var csv = new CsvWriter(writer, CreateConfiguration()))
            {
                csv.Context.RegisterClassMap<FitnessActivityMap>();
                csv.WriteRecords(activities);
            }
        }

        /// <summary>
        /// Adds a new fitness activity to the existing CSV records.
        /// Reads the current records, adds the new activity, and writes the updated list back to the CSV file.
        /// </summary>
        /// <param name="activity">
        /// The fitness activity to add.
        /// </param>
        public void AddActivity(FitnessActivity activity)
        {
            List<FitnessActivity> activities = ReadActivities();
            activities.Add(activity);
            WriteActivities(activities);
        }
    }

    /// <summary>
    /// Defines the CSV column mappings and date format for FitnessActivity records using CsvHelper.
    /// </summary>
    public sealed class FitnessActivityMap : ClassMap<FitnessActivity>
    {
        /// <summary>
        /// Initializes the fitness activity CSV mapping, including the date, title, cost and location fields.
        /// </summary>
        public FitnessActivityMap()
        {
            Map(x => x.DateStartTime).TypeConverterOption.Format("d/M/yyyy H:mm");
            Map(x => x.Title);
            Map(x => x.Cost);
            Map(x => x.Location);
        }
    }
}
