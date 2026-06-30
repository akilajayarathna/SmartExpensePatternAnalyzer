using SmartExpensePatternAnalyzer.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartExpensePatternAnalyzer.DataAccess
{
    class MonthlySummaryDAO
    {
        // Get summary for a specific month — returns null if no data exists yet
        public MonthlySummary GetByMonth(int userID, int month, int year)
        {
            string query = @"SELECT * FROM MonthlySummary
                             WHERE UserID = @UserID AND Month = @Month AND Year = @Year";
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
                            if (reader.Read())
                            {
                                return new MonthlySummary
                                {
                                    SummaryID = (int)reader["SummaryID"],
                                    UserID = (int)reader["UserID"],
                                    Month = (int)reader["Month"],
                                    Year = (int)reader["Year"],
                                    TotalIncome = (decimal)reader["TotalIncome"],
                                    TotalExpense = (decimal)reader["TotalExpense"],
                                    TotalSavings = (decimal)reader["TotalSavings"],
                                    TrendDirection = reader["TrendDirection"].ToString(),
                                    TrendChangePercent = reader["TrendChangePercent"] == DBNull.Value
                                                          ? 0
                                                          : (decimal)reader["TrendChangePercent"]
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching monthly summary: " + ex.Message);
            }
            return null;
        }

        // Get all summaries ordered by date — used for the line chart on dashboard
        public List<MonthlySummary> GetAll(int userID)
        {
            List<MonthlySummary> list = new List<MonthlySummary>();
            string query = @"SELECT * FROM MonthlySummary
                             WHERE UserID = @UserID
                             ORDER BY Year ASC, Month ASC";
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userID);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                list.Add(new MonthlySummary
                                {
                                    SummaryID = (int)reader["SummaryID"],
                                    UserID = (int)reader["UserID"],
                                    Month = (int)reader["Month"],
                                    Year = (int)reader["Year"],
                                    TotalIncome = (decimal)reader["TotalIncome"],
                                    TotalExpense = (decimal)reader["TotalExpense"],
                                    TotalSavings = (decimal)reader["TotalSavings"],
                                    TrendDirection = reader["TrendDirection"].ToString()
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching all summaries: " + ex.Message);
            }
            return list;
        }

        // Save or update the monthly summary.
        // If a row already exists for this month/year, update it.
        // If not, insert a new row. This is called after every income/expense save.
        public bool Upsert(MonthlySummary summary)
        {
            MonthlySummary existing = GetByMonth(summary.UserID, summary.Month, summary.Year);

            string query;
            if (existing == null)
            {
                query = @"INSERT INTO MonthlySummary
                            (UserID, Month, Year, TotalIncome, TotalExpense,
                             TotalSavings, TrendDirection, TrendChangePercent)
                          VALUES
                            (@UserID, @Month, @Year, @TotalIncome, @TotalExpense,
                             @TotalSavings, @TrendDirection, @TrendChangePercent)";
            }
            else
            {
                query = @"UPDATE MonthlySummary
                          SET TotalIncome = @TotalIncome,
                              TotalExpense = @TotalExpense,
                              TotalSavings = @TotalSavings,
                              TrendDirection = @TrendDirection,
                              TrendChangePercent = @TrendChangePercent
                          WHERE UserID = @UserID AND Month = @Month AND Year = @Year";
            }

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", summary.UserID);
                        cmd.Parameters.AddWithValue("@Month", summary.Month);
                        cmd.Parameters.AddWithValue("@Year", summary.Year);
                        cmd.Parameters.AddWithValue("@TotalIncome", summary.TotalIncome);
                        cmd.Parameters.AddWithValue("@TotalExpense", summary.TotalExpense);
                        cmd.Parameters.AddWithValue("@TotalSavings", summary.TotalSavings);
                        cmd.Parameters.AddWithValue("@TrendDirection",
                            (object)summary.TrendDirection ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@TrendChangePercent", summary.TrendChangePercent);
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error upserting monthly summary: " + ex.Message);
                return false;
            }
        }

    }
}
