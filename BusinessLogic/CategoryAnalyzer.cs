using SmartExpensePatternAnalyzer.DataAccess;
using SmartExpensePatternAnalyzer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartExpensePatternAnalyzer.BusinessLogic
{
    class CategoryAnalyzer
    {
        private readonly CategoryDAO categoryDAO = new CategoryDAO();
        private readonly ExpenseDAO expenseDAO = new ExpenseDAO();

        // Returns a list of categories with their amounts and percentage
        // contributions for a given month, sorted highest first.
        public List<CategorySummary> Analyze(int userID, int month, int year)
        {
            List<CategorySummary> result = new List<CategorySummary>();

            List<Category> allCategories = categoryDAO.GetAll();
            decimal totalExpense = expenseDAO.GetTotalExpense(userID, month, year);

            if (totalExpense == 0)
                return result;

            // Previous month for comparison
            int prevMonth = month == 1 ? 12 : month - 1;
            int prevYear = month == 1 ? year - 1 : year;

            foreach (Category cat in allCategories)
            {
                decimal amount = expenseDAO.GetCategoryExpense(
                                     userID, cat.CategoryID, month, year);

                if (amount == 0) continue;   // Skip empty categories

                decimal percentage = (amount / totalExpense) * 100m;

                // Calculate month-on-month change for recommendations
                decimal prevAmount = expenseDAO.GetCategoryExpense(
                                          userID, cat.CategoryID, prevMonth, prevYear);
                decimal changePercent = 0;
                if (prevAmount > 0)
                    changePercent = ((amount - prevAmount) / prevAmount) * 100m;

                result.Add(new CategorySummary
                {
                    CategoryID = cat.CategoryID,
                    CategoryName = cat.CategoryName,
                    IsEssential = cat.IsEssential,
                    TotalAmount = amount,
                    Percentage = Math.Round(percentage, 2),
                    ChangePercent = Math.Round(changePercent, 2)
                });
            }

            // Sort by amount descending (highest spending first)
            result.Sort((a, b) => b.TotalAmount.CompareTo(a.TotalAmount));
            return result;
        }

        // Returns the single highest spending non-essential category
        // Used to generate the waste warning
        public CategorySummary GetTopWasteCategory(int userID, int month, int year)
        {
            List<CategorySummary> all = Analyze(userID, month, year);
            foreach (CategorySummary cat in all)
            {
                if (!cat.IsEssential)
                    return cat;
            }
            return null;
        }

    }
}
