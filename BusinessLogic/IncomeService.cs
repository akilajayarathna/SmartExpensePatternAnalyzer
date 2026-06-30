using SmartExpensePatternAnalyzer.DataAccess;
using SmartExpensePatternAnalyzer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartExpensePatternAnalyzer.BusinessLogic
{
    public class IncomeService
    {
        private readonly IncomeDAO incomeDAO = new IncomeDAO();
        private readonly TrendAnalyzer trendAnalyzer = new TrendAnalyzer();
        private readonly FinancialScoreCalculator scoreCalculator = new FinancialScoreCalculator();

        public string AddIncome(string dateText, string amountText,
                                string source, string description)
        {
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

            // Validate source
            if (string.IsNullOrWhiteSpace(source))
                return "Please select an income source.";

            // Build model and save
            Income income = new Income
            {
                UserID = SessionManager.CurrentUserID,
                IncomeDate = date,
                Amount = amount,
                Source = source,
                Description = description
            };

            bool saved = incomeDAO.Insert(income);
            if (!saved) return "Failed to save income. Please try again.";

            // Update trend and recalculate score
            trendAnalyzer.Analyze(SessionManager.CurrentUserID, date.Month, date.Year);
            scoreCalculator.Calculate(SessionManager.CurrentUserID, date.Month, date.Year);

            return "OK";
        }

        public string UpdateIncome(Income income, string dateText,
                                   string amountText, string source, string description)
        {
            DateTime date;
            if (!DateTime.TryParse(dateText, out date))
                return "Please select a valid date.";

            decimal amount;
            if (!decimal.TryParse(amountText, out amount) || amount <= 0)
                return "Please enter a valid amount greater than zero.";

            if (string.IsNullOrWhiteSpace(source))
                return "Please select an income source.";

            income.IncomeDate = date;
            income.Amount = amount;
            income.Source = source;
            income.Description = description;

            bool updated = incomeDAO.Update(income);
            if (!updated) return "Failed to update income. Please try again.";

            trendAnalyzer.Analyze(SessionManager.CurrentUserID, date.Month, date.Year);
            scoreCalculator.Calculate(SessionManager.CurrentUserID, date.Month, date.Year);

            return "OK";
        }

        public string DeleteIncome(int incomeID, int month, int year)
        {
            bool deleted = incomeDAO.Delete(incomeID, SessionManager.CurrentUserID);
            if (!deleted) return "Failed to delete. Please try again.";

            trendAnalyzer.Analyze(SessionManager.CurrentUserID, month, year);
            scoreCalculator.Calculate(SessionManager.CurrentUserID, month, year);

            return "OK";
        }

    }
}
