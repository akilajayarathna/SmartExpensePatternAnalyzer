using SmartExpensePatternAnalyzer.DataAccess;
using SmartExpensePatternAnalyzer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartExpensePatternAnalyzer.BusinessLogic
{
    class SpikeDetector
    {
        private readonly ExpenseDAO expenseDAO = new ExpenseDAO();
        private readonly SpikeAlertDAO alertDAO = new SpikeAlertDAO();

        // Call this after every expense save.
        // Returns true if a spike was detected, false if spending is normal.
        // The alertMessage output gives the text to show the user.
        public bool Detect(int userID, int categoryID, string categoryName,
                           int month, int year, decimal threshold,
                           out string alertMessage)
        {
            alertMessage = string.Empty;

            // Get current month's total for this category
            decimal currentAmount = expenseDAO.GetCategoryExpense(userID, categoryID, month, year);

            // Get historical average for this category (excluding current month)
            decimal avgExpense = expenseDAO.GetAverageCategoryExpense(
                                     userID, categoryID, month, year);

            // If no history exists, skip spike detection entirely
            if (avgExpense == 0)
            {
                alertMessage = string.Empty;
                return false;
            }

            // Apply the deviation formula
            decimal deviation = currentAmount - avgExpense;

            bool isSpike = deviation > threshold;

            if (isSpike)
                alertMessage = string.Format(
                    "Spending spike detected in {0}. This month: LKR {1:N2}, Average: LKR {2:N2}, Deviation: LKR {3:N2}",
                    categoryName, currentAmount, avgExpense, deviation);

            // Save the result to SpikeAlerts table regardless of spike or not
            SpikeAlert alert = new SpikeAlert
            {
                UserID = userID,
                CategoryID = categoryID,
                Month = month,
                Year = year,
                Deviation = deviation,
                IsSpike = isSpike,
                AlertMessage = isSpike ? alertMessage : null
            };
            alertDAO.Insert(alert);

            return isSpike;
        }

    }
}
