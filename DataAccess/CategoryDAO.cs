using SmartExpensePatternAnalyzer.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartExpensePatternAnalyzer.DataAccess
{
    class CategoryDAO
    {
        // Get all categories — used to populate dropdowns in the expense form
        public List<Category> GetAll()
        {
            List<Category> list = new List<Category>();
            string query = "SELECT * FROM Categories ORDER BY CategoryName";
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Category
                            {
                                CategoryID = (int)reader["CategoryID"],
                                CategoryName = reader["CategoryName"].ToString(),
                                IsEssential = (bool)reader["IsEssential"]
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching categories: " + ex.Message);
            }
            return list;
        }

        // Get a single category by its ID
        public Category GetByID(int categoryID)
        {
            string query = "SELECT * FROM Categories WHERE CategoryID = @CategoryID";
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@CategoryID", categoryID);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new Category
                                {
                                    CategoryID = (int)reader["CategoryID"],
                                    CategoryName = reader["CategoryName"].ToString(),
                                    IsEssential = (bool)reader["IsEssential"]
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching category: " + ex.Message);
            }
            return null;
        }

    }
}
