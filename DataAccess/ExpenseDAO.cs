using SmartExpensePatternAnalyzer.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartExpensePatternAnalyzer.DataAccess
{
    class ExpenseDAO
    {
        // Insert a new expense record
        public bool Insert(Expense expense)
        {
            string query = @"INSERT INTO Expenses
                               (UserID, CategoryID, ExpenseDate, Amount, Description, IsEssential)
                             VALUES
                               (@UserID, @CategoryID, @ExpenseDate, @Amount, @Description, @IsEssential)";
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", expense.UserID);
                        cmd.Parameters.AddWithValue("@CategoryID", expense.CategoryID);
                        cmd.Parameters.AddWithValue("@ExpenseDate", expense.ExpenseDate);
                        cmd.Parameters.AddWithValue("@Amount", expense.Amount);
                        cmd.Parameters.AddWithValue("@Description",
                            (object)expense.Description ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@IsEssential", expense.IsEssential);
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error inserting expense: " + ex.Message);
                return false;
            }
        }

        // Get all expenses for a specific month — joins with Categories to get the name
        public List<Expense> GetByMonth(int userID, int month, int year)
        {
            List<Expense> list = new List<Expense>();
            string query = @"SELECT e.*, c.CategoryName
                             FROM Expenses e
                             INNER JOIN Categories c ON e.CategoryID = c.CategoryID
                             WHERE e.UserID = @UserID
                               AND MONTH(e.ExpenseDate) = @Month
                               AND YEAR(e.ExpenseDate) = @Year";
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
                                list.Add(new Expense
                                {
                                    ExpenseID = (int)reader["ExpenseID"],
                                    UserID = (int)reader["UserID"],
                                    CategoryID = (int)reader["CategoryID"],
                                    CategoryName = reader["CategoryName"].ToString(),
                                    ExpenseDate = (DateTime)reader["ExpenseDate"],
                                    Amount = (decimal)reader["Amount"],
                                    Description = reader["Description"].ToString(),
                                    IsEssential = (bool)reader["IsEssential"]
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching expenses: " + ex.Message);
            }
            return list;
        }

        // Get total expense amount for a month
        public decimal GetTotalExpense(int userID, int month, int year)
        {
            string query = @"SELECT ISNULL(SUM(Amount), 0)
                             FROM Expenses
                             WHERE UserID = @UserID
                               AND MONTH(ExpenseDate) = @Month
                               AND YEAR(ExpenseDate) = @Year";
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
                Console.WriteLine("Error getting total expense: " + ex.Message);
                return 0;
            }
        }

        // Get total essential expense amount for a month
        public decimal GetEssentialExpense(int userID, int month, int year)
        {
            string query = @"SELECT ISNULL(SUM(Amount), 0)
                             FROM Expenses
                             WHERE UserID = @UserID
                               AND IsEssential = 1
                               AND MONTH(ExpenseDate) = @Month
                               AND YEAR(ExpenseDate) = @Year";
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
                Console.WriteLine("Error getting essential expense: " + ex.Message);
                return 0;
            }
        }

        // Get total expense for a specific category in a specific month
        public decimal GetCategoryExpense(int userID, int categoryID, int month, int year)
        {
            string query = @"SELECT ISNULL(SUM(Amount), 0)
                             FROM Expenses
                             WHERE UserID = @UserID
                               AND CategoryID = @CategoryID
                               AND MONTH(ExpenseDate) = @Month
                               AND YEAR(ExpenseDate) = @Year";
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userID);
                        cmd.Parameters.AddWithValue("@CategoryID", categoryID);
                        cmd.Parameters.AddWithValue("@Month", month);
                        cmd.Parameters.AddWithValue("@Year", year);
                        return (decimal)cmd.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error getting category expense: " + ex.Message);
                return 0;
            }
        }

        // Get average expense for a category across the last N months
        // (excluding the current month — used by spike detection)
        public decimal GetAverageCategoryExpense(int userID, int categoryID,
                                                  int excludeMonth, int excludeYear,
                                                  int numberOfMonths = 3)
        {
            string query = @"SELECT ISNULL(AVG(monthly), 0)
                             FROM (
                                 SELECT SUM(Amount) AS monthly
                                 FROM Expenses
                                 WHERE UserID = @UserID
                                   AND CategoryID = @CategoryID
                                   AND NOT (MONTH(ExpenseDate) = @ExcludeMonth
                                            AND YEAR(ExpenseDate) = @ExcludeYear)
                                 GROUP BY YEAR(ExpenseDate), MONTH(ExpenseDate)
                             ) AS sub";
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userID);
                        cmd.Parameters.AddWithValue("@CategoryID", categoryID);
                        cmd.Parameters.AddWithValue("@ExcludeMonth", excludeMonth);
                        cmd.Parameters.AddWithValue("@ExcludeYear", excludeYear);
                        return (decimal)cmd.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error getting average category expense: " + ex.Message);
                return 0;
            }
        }

        // Get the total expenses per month for the last N months
        // Used by TrendAnalyzer and StabilityIndex calculation
        public List<decimal> GetRecentMonthlyTotals(int userID, int numberOfMonths)
        {
            List<decimal> totals = new List<decimal>();
            string query = @"SELECT TOP (@N) SUM(Amount) AS MonthTotal
                             FROM Expenses
                             WHERE UserID = @UserID
                             GROUP BY YEAR(ExpenseDate), MONTH(ExpenseDate)
                             ORDER BY YEAR(ExpenseDate) DESC, MONTH(ExpenseDate) DESC";
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userID);
                        cmd.Parameters.AddWithValue("@N", numberOfMonths);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                                totals.Add((decimal)reader["MonthTotal"]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error getting recent monthly totals: " + ex.Message);
            }
            return totals;
        }

        // Update an existing expense record
        public bool Update(Expense expense)
        {
            string query = @"UPDATE Expenses
                             SET CategoryID = @CategoryID,
                                 ExpenseDate = @ExpenseDate,
                                 Amount = @Amount,
                                 Description = @Description,
                                 IsEssential = @IsEssential
                             WHERE ExpenseID = @ExpenseID AND UserID = @UserID";
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ExpenseID", expense.ExpenseID);
                        cmd.Parameters.AddWithValue("@UserID", expense.UserID);
                        cmd.Parameters.AddWithValue("@CategoryID", expense.CategoryID);
                        cmd.Parameters.AddWithValue("@ExpenseDate", expense.ExpenseDate);
                        cmd.Parameters.AddWithValue("@Amount", expense.Amount);
                        cmd.Parameters.AddWithValue("@Description",
                            (object)expense.Description ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@IsEssential", expense.IsEssential);
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error updating expense: " + ex.Message);
                return false;
            }
        }

        // Delete an expense record
        public bool Delete(int expenseID, int userID)
        {
            string query = "DELETE FROM Expenses WHERE ExpenseID = @ExpenseID AND UserID = @UserID";
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ExpenseID", expenseID);
                        cmd.Parameters.AddWithValue("@UserID", userID);
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error deleting expense: " + ex.Message);
                return false;
            }
        }

    }
}
