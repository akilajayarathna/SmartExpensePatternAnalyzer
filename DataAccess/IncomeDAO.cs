using SmartExpensePatternAnalyzer.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartExpensePatternAnalyzer.DataAccess
{
    class IncomeDAO
    {
        // Insert a new income record into the Income table
        public bool Insert(Income income)
        {
            string query = @"INSERT INTO Income (UserID, IncomeDate, Amount, Source, Description)
                             VALUES (@UserID, @IncomeDate, @Amount, @Source, @Description)";
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", income.UserID);
                        cmd.Parameters.AddWithValue("@IncomeDate", income.IncomeDate);
                        cmd.Parameters.AddWithValue("@Amount", income.Amount);
                        cmd.Parameters.AddWithValue("@Source", income.Source);
                        cmd.Parameters.AddWithValue("@Description",
                            (object)income.Description ?? DBNull.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                // In a real form you would show this message to the user
                Console.WriteLine("Error inserting income: " + ex.Message);
                return false;
            }
        }

        // Get all income records for a specific month and year
        public List<Income> GetByMonth(int userID, int month, int year)
        {
            List<Income> list = new List<Income>();
            string query = @"SELECT * FROM Income
                             WHERE UserID = @UserID
                               AND MONTH(IncomeDate) = @Month
                               AND YEAR(IncomeDate) = @Year";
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
                                list.Add(new Income
                                {
                                    IncomeID = (int)reader["IncomeID"],
                                    UserID = (int)reader["UserID"],
                                    IncomeDate = (DateTime)reader["IncomeDate"],
                                    Amount = (decimal)reader["Amount"],
                                    Source = reader["Source"].ToString(),
                                    Description = reader["Description"].ToString()
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching income: " + ex.Message);
            }
            return list;
        }

        // Get the total income amount for a specific month and year
        public decimal GetTotalIncome(int userID, int month, int year)
        {
            string query = @"SELECT ISNULL(SUM(Amount), 0)
                             FROM Income
                             WHERE UserID = @UserID
                               AND MONTH(IncomeDate) = @Month
                               AND YEAR(IncomeDate) = @Year";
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
                        return (decimal)cmd.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error getting total income: " + ex.Message);
                return 0;
            }
        }

        // Update an existing income record
        public bool Update(Income income)
        {
            string query = @"UPDATE Income
                             SET IncomeDate = @IncomeDate,
                                 Amount = @Amount,
                                 Source = @Source,
                                 Description = @Description
                             WHERE IncomeID = @IncomeID AND UserID = @UserID";
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@IncomeID", income.IncomeID);
                        cmd.Parameters.AddWithValue("@UserID", income.UserID);
                        cmd.Parameters.AddWithValue("@IncomeDate", income.IncomeDate);
                        cmd.Parameters.AddWithValue("@Amount", income.Amount);
                        cmd.Parameters.AddWithValue("@Source", income.Source);
                        cmd.Parameters.AddWithValue("@Description",
                            (object)income.Description ?? DBNull.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error updating income: " + ex.Message);
                return false;
            }
        }

        // Delete an income record by its ID
        public bool Delete(int incomeID, int userID)
        {
            string query = "DELETE FROM Income WHERE IncomeID = @IncomeID AND UserID = @UserID";
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@IncomeID", incomeID);
                        cmd.Parameters.AddWithValue("@UserID", userID);
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error deleting income: " + ex.Message);
                return false;
            }
        }

    }
}
