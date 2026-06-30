using SmartExpensePatternAnalyzer.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartExpensePatternAnalyzer.DataAccess
{
    public class UserDAO
    {
        public User GetUser()
        {
            string query = "SELECT TOP 1 * FROM Users";
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new User
                            {
                                UserID = (int)reader["UserID"],
                                UserName = reader["UserName"].ToString(),
                                MonthlyIncome = (decimal)reader["MonthlyIncome"],
                                SavingsGoal = reader["SavingsGoal"] == DBNull.Value
                                                   ? 0 : (decimal)reader["SavingsGoal"],
                                AnomalyThreshold = (decimal)reader["AnomalyThreshold"]
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching user: " + ex.Message);
            }
            return null;
        }

        public bool Insert(User user)
        {
            string query = @"INSERT INTO Users (UserName, MonthlyIncome, SavingsGoal, AnomalyThreshold)
                             VALUES (@UserName, @MonthlyIncome, @SavingsGoal, @AnomalyThreshold)";
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserName", user.UserName);
                        cmd.Parameters.AddWithValue("@MonthlyIncome", user.MonthlyIncome);
                        cmd.Parameters.AddWithValue("@SavingsGoal", user.SavingsGoal);
                        cmd.Parameters.AddWithValue("@AnomalyThreshold", user.AnomalyThreshold);
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error inserting user: " + ex.Message);
                return false;
            }
        }

        public bool Update(User user)
        {
            string query = @"UPDATE Users
                             SET UserName = @UserName,
                                 MonthlyIncome = @MonthlyIncome,
                                 SavingsGoal = @SavingsGoal,
                                 AnomalyThreshold = @AnomalyThreshold
                             WHERE UserID = @UserID";
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", user.UserID);
                        cmd.Parameters.AddWithValue("@UserName", user.UserName);
                        cmd.Parameters.AddWithValue("@MonthlyIncome", user.MonthlyIncome);
                        cmd.Parameters.AddWithValue("@SavingsGoal", user.SavingsGoal);
                        cmd.Parameters.AddWithValue("@AnomalyThreshold", user.AnomalyThreshold);
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error updating user: " + ex.Message);
                return false;
            }
        }
    }
}
