using SmartExpensePatternAnalyzer.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartExpensePatternAnalyzer.DataAccess
{
    class FinancialScoreDAO
    {
        // Get the financial score for a specific month
        public FinancialScore GetByMonth(int userID, int month, int year)
        {
            string query = @"SELECT * FROM FinancialScore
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
                                return new FinancialScore
                                {
                                    ScoreID = (int)reader["ScoreID"],
                                    UserID = (int)reader["UserID"],
                                    Month = (int)reader["Month"],
                                    Year = (int)reader["Year"],
                                    SavingsRatio = (decimal)reader["SavingsRatio"],
                                    StabilityIndex = (decimal)reader["StabilityIndex"],
                                    EssentialRatio = (decimal)reader["EssentialRatio"],
                                    FinalScore = (decimal)reader["FinalScore"],
                                    Classification = reader["Classification"].ToString(),
                                    ColorCode = reader["ColorCode"].ToString()
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching financial score: " + ex.Message);
            }
            return null;
        }

        // Save or update the financial score for a month
        public bool Upsert(FinancialScore score)
        {
            FinancialScore existing = GetByMonth(score.UserID, score.Month, score.Year);

            string query;
            if (existing == null)
            {
                query = @"INSERT INTO FinancialScore
                            (UserID, Month, Year, SavingsRatio, StabilityIndex,
                             EssentialRatio, FinalScore, Classification, ColorCode)
                          VALUES
                            (@UserID, @Month, @Year, @SavingsRatio, @StabilityIndex,
                             @EssentialRatio, @FinalScore, @Classification, @ColorCode)";
            }
            else
            {
                query = @"UPDATE FinancialScore
                          SET SavingsRatio = @SavingsRatio,
                              StabilityIndex = @StabilityIndex,
                              EssentialRatio = @EssentialRatio,
                              FinalScore = @FinalScore,
                              Classification = @Classification,
                              ColorCode = @ColorCode
                          WHERE UserID = @UserID AND Month = @Month AND Year = @Year";
            }

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", score.UserID);
                        cmd.Parameters.AddWithValue("@Month", score.Month);
                        cmd.Parameters.AddWithValue("@Year", score.Year);
                        cmd.Parameters.AddWithValue("@SavingsRatio", score.SavingsRatio);
                        cmd.Parameters.AddWithValue("@StabilityIndex", score.StabilityIndex);
                        cmd.Parameters.AddWithValue("@EssentialRatio", score.EssentialRatio);
                        cmd.Parameters.AddWithValue("@FinalScore", score.FinalScore);
                        cmd.Parameters.AddWithValue("@Classification", score.Classification);
                        cmd.Parameters.AddWithValue("@ColorCode", score.ColorCode);
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error upserting financial score: " + ex.Message);
                return false;
            }
        }

    }
}
