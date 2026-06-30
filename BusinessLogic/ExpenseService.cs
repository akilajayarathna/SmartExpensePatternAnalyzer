using SmartExpensePatternAnalyzer.DataAccess;
using SmartExpensePatternAnalyzer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartExpensePatternAnalyzer.BusinessLogic
{
    public class ExpenseService
    {
        private readonly ExpenseDAO expenseDAO = new ExpenseDAO();
        private readonly SpikeDetector spikeDetector = new SpikeDetector();
        private readonly TrendAnalyzer trendAnalyzer = new TrendAnalyzer();
        private readonly FinancialScoreCalculator scoreCalculator = new FinancialScoreCalculator();
        private readonly CategoryDAO categoryDAO = new CategoryDAO();

        // Returns "OK" on success, or an error message string.
        // spikeMessage is filled if a spike was detected — show it to the user.
        public string AddExpense(string dateText, string amountText,
                                 int categoryID, string description,
                                 bool isEssential, out string spikeMessage)
        {
            spikeMessage = string.Empty;

            // Validate date
            DateTime date;
            if (!DateTime.TryParse(dateText, out date))
                return "Please select a valid date.";

            if (date > DateTime.Today)
                return "Date cannot be in the future.";

            // Validate amount
            decimal amount;
            if (!decimal.TryParse(amountText, out amount) || amount <= 0)
                return "Please enter a valid amount greater than zero.";

            // Validate category
            if (categoryID <= 0)
                return "Please select a category.";

            // Get category name for the spike alert message
            Category cat = categoryDAO.GetByID(categoryID);
            string categoryName = cat != null ? cat.CategoryName : "Unknown";

            // Save expense to DB
            Expense expense = new Expense
            {
                UserID = SessionManager.CurrentUserID,
                CategoryID = categoryID,
                ExpenseDate = date,
                Amount = amount,
                Description = description,
                IsEssential = isEssential
            };

            bool saved = expenseDAO.Insert(expense);
            if (!saved) return "Failed to save expense. Please try again.";

            // Run spike detection
            spikeDetector.Detect(
                SessionManager.CurrentUserID,
                categoryID,
                categoryName,
                date.Month,
                date.Year,
                SessionManager.AnomalyThreshold,
                out spikeMessage
            );

            // Update trend and recalculate score
            trendAnalyzer.Analyze(SessionManager.CurrentUserID, date.Month, date.Year);
            scoreCalculator.Calculate(SessionManager.CurrentUserID, date.Month, date.Year);

            return "OK";
        }

        public string UpdateExpense(Expense expense, string dateText, string amountText,
                                    int categoryID, string description, bool isEssential)
        {
            DateTime date;
            if (!DateTime.TryParse(dateText, out date))
                return "Please select a valid date.";

            decimal amount;
            if (!decimal.TryParse(amountText, out amount) || amount <= 0)
                return "Please enter a valid amount greater than zero.";

            if (categoryID <= 0)
                return "Please select a category.";

            expense.ExpenseDate = date;
            expense.Amount = amount;
            expense.CategoryID = categoryID;
            expense.Description = description;
            expense.IsEssential = isEssential;

            bool updated = expenseDAO.Update(expense);
            if (!updated) return "Failed to update expense. Please try again.";

            trendAnalyzer.Analyze(SessionManager.CurrentUserID, date.Month, date.Year);
            scoreCalculator.Calculate(SessionManager.CurrentUserID, date.Month, date.Year);

            return "OK";
        }

        public string DeleteExpense(int expenseID, int month, int year)
        {
            bool deleted = expenseDAO.Delete(expenseID, SessionManager.CurrentUserID);
            if (!deleted) return "Failed to delete. Please try again.";

            trendAnalyzer.Analyze(SessionManager.CurrentUserID, month, year);
            scoreCalculator.Calculate(SessionManager.CurrentUserID, month, year);

            return "OK";
        }

    }
}
