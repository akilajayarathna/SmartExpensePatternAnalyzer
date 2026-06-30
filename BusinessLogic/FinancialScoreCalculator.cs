using SmartExpensePatternAnalyzer.DataAccess;
using SmartExpensePatternAnalyzer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartExpensePatternAnalyzer.BusinessLogic
{
    class FinancialScoreCalculator
    {
        // Weights — must sum to 1.0.
        private const decimal W1 = 0.5m;   // Savings Ratio
        private const decimal W2 = 0.3m;   // Stability Index
        private const decimal W3 = 0.2m;   // Essential Ratio

        private readonly ExpenseDAO expenseDAO = new ExpenseDAO();
        private readonly IncomeDAO incomeDAO = new IncomeDAO();
        private readonly FinancialScoreDAO scoreDAO = new FinancialScoreDAO();

        // Main method — call this after every income or expense save.
        // It calculates the score and saves it to the FinancialScore table.
        public FinancialScore Calculate(int userID, int month, int year)
        {
            decimal totalIncome = incomeDAO.GetTotalIncome(userID, month, year);
            decimal totalExpense = expenseDAO.GetTotalExpense(userID, month, year);
            decimal essentialExpense = expenseDAO.GetEssentialExpense(userID, month, year);

            // cannot calculate if income is zero
            if (totalIncome == 0)
                return null;

            // Step 1: Savings Ratio = (Income - Expense) / Income
            decimal savingsRatio = (totalIncome - totalExpense) / totalIncome;

            // Step 2: Stability Index
            // Get the total expenses from the previous 3 months (excluding current)
            // Lower variance = higher stability index (closer to 1)
            decimal stabilityIndex = CalculateStabilityIndex(userID, month, year, totalExpense);

            // Step 3: Essential Ratio = Essential Expense / Total Expense
            decimal essentialRatio = totalExpense > 0
                                     ? essentialExpense / totalExpense
                                     : 1m;

            // Step 4: Apply weighted formula and scale to 0–100
            decimal rawScore = (W1 * savingsRatio) + (W2 * stabilityIndex) + (W3 * essentialRatio);
            decimal finalScore = rawScore * 100m;

            // Clamp to 0–100 in case of unusual data
            finalScore = Math.Max(0, Math.Min(100, finalScore));

            // Step 5: Classify
            string classification;
            string colorCode;

            if (finalScore >= 80)
            {
                classification = "Excellent";
                colorCode = "Green";
            }
            else if (finalScore >= 60)
            {
                classification = "Stable";
                colorCode = "Blue";
            }
            else if (finalScore >= 40)
            {
                classification = "Risk";
                colorCode = "Amber";
            }
            else
            {
                classification = "Critical";
                colorCode = "Red";
            }

            // Step 6: Build the result object and save it
            FinancialScore score = new FinancialScore
            {
                UserID = userID,
                Month = month,
                Year = year,
                SavingsRatio = savingsRatio,
                StabilityIndex = stabilityIndex,
                EssentialRatio = essentialRatio,
                FinalScore = Math.Round(finalScore, 2),
                Classification = classification,
                ColorCode = colorCode
            };

            scoreDAO.Upsert(score);
            return score;
        }

        // Calculates stability index based on variance vs previous 3 months.
        // Returns a value between 0 and 1. Closer to 1 = more stable.
        private decimal CalculateStabilityIndex(int userID, int month, int year,
                                                 decimal currentExpense)
        {
            List<decimal> previousTotals = expenseDAO.GetRecentMonthlyTotals(userID, 4);

            // Remove the current month from the list if it was included
            // We only want the previous months
            if (previousTotals.Count > 1)
                previousTotals.RemoveAt(0);

            if (previousTotals.Count == 0)
                return 1m;     // No history yet — assume stable

            // Calculate average of previous months
            decimal sum = 0;
            foreach (decimal t in previousTotals) sum += t;
            decimal avgPrev = sum / previousTotals.Count;

            if (avgPrev == 0)
                return 1m;

            // Variance: how far is the current month from the average?
            decimal variance = Math.Abs(currentExpense - avgPrev) / avgPrev;

            // Stability = 1 - variance. Cap at 0 so it never goes negative.
            decimal stability = 1m - variance;
            return Math.Max(0m, stability);
        }

    }
}
