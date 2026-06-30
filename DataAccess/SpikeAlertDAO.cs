using SmartExpensePatternAnalyzer.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartExpensePatternAnalyzer.DataAccess
{
    class SpikeAlertDAO
    {
        // Save a spike detection result (whether spike or normal)
        public bool Insert(SpikeAlert alert)
        {
            string query = @"INSERT INTO SpikeAlerts
                               (UserID, CategoryID, Month, Year, Deviation, IsSpike, AlertMessage)
                             VALUES
                               (@UserID, @CategoryID, @Month, @Year, @Deviation, @IsSpike, @AlertMessage)";
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", alert.UserID);
                        cmd.Parameters.AddWithValue("@CategoryID", alert.CategoryID);
                        cmd.Parameters.AddWithValue("@Month", alert.Month);
                        cmd.Parameters.AddWithValue("@Year", alert.Year);
                        cmd.Parameters.AddWithValue("@Deviation", alert.Deviation);
                        cmd.Parameters.AddWithValue("@IsSpike", alert.IsSpike);
                        cmd.Parameters.AddWithValue("@AlertMessage",
                            (object)alert.AlertMessage ?? DBNull.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error saving spike alert: " + ex.Message);
                return false;
            }
        }

        // Get all spike alerts (IsSpike = true) for a specific month
        // Used in report generation
        public List<SpikeAlert> GetSpikesByMonth(int userID, int month, int year)
        {
            List<SpikeAlert> list = new List<SpikeAlert>();
            string query = @"SELECT * FROM SpikeAlerts
                             WHERE UserID = @UserID
                               AND Month = @Month
                               AND Year = @Year
                               AND IsSpike = 1";
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userID);
                        cmd.Parameters.AddWithValue("@Month", month);
                        cmd.Parameters.AddWithValue("@Year", year);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                list.Add(new SpikeAlert
                                {
                                    AlertID = (int)reader["AlertID"],
                                    UserID = (int)reader["UserID"],
                                    CategoryID = (int)reader["CategoryID"],
                                    Month = (int)reader["Month"],
                                    Year = (int)reader["Year"],
                                    Deviation = (decimal)reader["Deviation"],
                                    IsSpike = (bool)reader["IsSpike"],
                                    AlertMessage = reader["AlertMessage"].ToString()
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching spike alerts: " + ex.Message);
            }
            return list;
        }

    }
}
