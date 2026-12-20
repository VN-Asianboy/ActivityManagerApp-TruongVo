using MySqlConnector;
using ActivityManagerApp.Models;
using System;
using System.Collections.Generic;

namespace ActivityManagerApp.DataAccess
{
    /// <summary>
    /// Manages activities stored in the MySQL database.
    /// </summary>
    public class ActivityDatabaseManager
    {
        private readonly DatabaseConnection database = new DatabaseConnection();

        /// <summary>
        /// Gets all activities from the database.
        /// </summary>
        /// <returns>A list of activities.</returns>
        public List<ActivityDisplayModel> GetAllActivities()
        {
            List<ActivityDisplayModel> activities = new List<ActivityDisplayModel>();

            using (var connection = database.GetConnection())
            {
                connection.Open();

                using (var command = new MySqlCommand("GetAllActivities", connection))
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;

                    using (var reader = command.ExecuteReader())
                    {
                        int locationColumn = reader.GetOrdinal("Location");
                        int participantsColumn = reader.GetOrdinal("MinParticipants");

                        while (reader.Read())
                        {
                            string location = "";
                            int? participants = null;

                            if (!reader.IsDBNull(locationColumn))
                            {
                                location = reader.GetString(locationColumn);
                            }

                            if (!reader.IsDBNull(participantsColumn))
                            {
                                participants = reader.GetInt32(participantsColumn);
                            }

                            ActivityDisplayModel activity = new ActivityDisplayModel
                            {
                                DateStartTime = reader.GetDateTime("DateStartTime"),
                                Title = reader.GetString("Title"),
                                Cost = reader.GetDecimal("Cost"),
                                ActivityType = reader.GetString("ActivityType"),
                                Location = location,
                                MinParticipants = participants
                            };

                            activities.Add(activity);
                        }
                    }
                }
            }

            return activities;
        }

        /// <summary>
        /// Adds a fitness activity to the database.
        /// </summary>
        /// <param name="activity">The fitness activity to add.</param>
        public void AddFitnessActivity(FitnessActivity activity)
        {
            using (var connection = database.GetConnection())
            {
                connection.Open();

                using (var command = new MySqlCommand("AddFitnessActivity", connection))
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("p_DateStartTime", activity.DateStartTime);
                    command.Parameters.AddWithValue("p_Title", activity.Title);
                    command.Parameters.AddWithValue("p_Cost", activity.Cost);
                    command.Parameters.AddWithValue("p_Location", activity.Location);

                    command.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Adds an entertainment activity to the database.
        /// </summary>
        /// <param name="activity">The entertainment activity to add.</param>
        public void AddEntertainmentActivity(EntertainmentActivity activity)
        {
            using (var connection = database.GetConnection())
            {
                connection.Open();

                using (var command = new MySqlCommand("AddEntertainmentActivity", connection))
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("p_DateStartTime", activity.DateStartTime);
                    command.Parameters.AddWithValue("p_Title", activity.Title);
                    command.Parameters.AddWithValue("p_Cost", activity.Cost);
                    command.Parameters.AddWithValue("p_MinParticipants", activity.MinParticipants);

                    command.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Searches for activities using a date and search condition.
        /// </summary>
        /// <param name="searchDate">The date to search for.</param>
        /// <param name="searchCondition">The condition: Before, On or After.</param>
        /// <returns>A list of matching activities.</returns>
        public List<ActivityDisplayModel> SearchActivitiesByDate(DateTime searchDate, string searchCondition)
        {
            List<ActivityDisplayModel> activities = new List<ActivityDisplayModel>();
            using (var connection = database.GetConnection())
            {
                connection.Open();

                using (var command = new MySqlCommand("SearchActivitiesByDate", connection))
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("p_SearchDate", searchDate.Date);
                    command.Parameters.AddWithValue("p_Operator", searchCondition.ToLower());

                    using (var reader = command.ExecuteReader())
                    {
                        int locationColumn = reader.GetOrdinal("Location");
                        int participantsColumn = reader.GetOrdinal("MinParticipants");

                        while (reader.Read())
                        {
                            string location = "";
                            int? participants = null;

                            if (!reader.IsDBNull(locationColumn))
                            {
                                location = reader.GetString(locationColumn);
                            }

                            if (!reader.IsDBNull(participantsColumn))
                            {
                                participants = reader.GetInt32(participantsColumn);
                            }

                            ActivityDisplayModel activity = new ActivityDisplayModel
                            {
                                DateStartTime = reader.GetDateTime("DateStartTime"),
                                Title = reader.GetString("Title"),
                                Cost = reader.GetDecimal("Cost"),
                                ActivityType = reader.GetString("ActivityType"),
                                Location = location,
                                MinParticipants = participants
                            };

                            activities.Add(activity);
                        }
                    }
                }
            }

            return activities;
        }
    }
}