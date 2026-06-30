using SmartExpensePatternAnalyzer.DataAccess;
using SmartExpensePatternAnalyzer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartExpensePatternAnalyzer.BusinessLogic
{
    class TrendAnalyzer
    {
        private readonly ExpenseDAO expenseDAO = new ExpenseDAO();
        private readonly MonthlySummaryDAO summaryDAO = new MonthlySummaryDAO();
        private readonly IncomeDAO incomeDAO = new IncomeDAO();

        // Calculates the trend for the current month vs the previous month
        // and saves/updates the MonthlySummary table.
        public MonthlySummary Analyze(int userID, int month, int year)
        {
            decimal currentExpense = expenseDAO.GetTotalExpense(userID, month, year);
            decimal currentIncome = incomeDAO.GetTotalIncome(userID, month, year);
            decimal currentSavings = currentIncome - currentExpense;

            // Get previous month (handle January → December of previous year)
            int prevMonth = month == 1 ? 12 : month - 1;
            int prevYear = month == 1 ? year - 1 : year;
            decimal previousExpense = expenseDAO.GetTotalExpense(userID, prevMonth, prevYear);

            // Determine trend direction
            string trend;
            decimal changePercent = 0;

            if (previousExpense == 0)
            {
                // No previous data to compare — mark as stable
                trend = "STABLE";
            }
            else
            {
                changePercent = ((currentExpense - previousExpense) / previousExpense) * 100m;

                if (currentExpense > previousExpense)
                    trend = "INCREASING";
                else if (currentExpense < previousExpense)
                    trend = "DECREASING";
                else
                    trend = "STABLE";
            }

            // Build summary and save it
            MonthlySummary summary = new MonthlySummary
            {
                UserID = userID,
                Month = month,
                Year = year,
                TotalIncome = currentIncome,
                TotalExpense = currentExpense,
                TotalSavings = currentSavings,
                TrendDirection = trend,
                TrendChangePercent = Math.Round(changePercent, 2)
            };

            summaryDAO.Upsert(summary);
            return summary;
        }

    }
}
