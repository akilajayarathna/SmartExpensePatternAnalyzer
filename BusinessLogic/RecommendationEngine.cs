using SmartExpensePatternAnalyzer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartExpensePatternAnalyzer.BusinessLogic
{
    class RecommendationEngine
    {
        // Generates automated recommendation strings based on the
        // financial score and category breakdown.
        // Returns a list of strings — one per recommendation.
        public List<string> Generate(FinancialScore score,
                                      List<CategorySummary> categories,
                                      decimal totalIncome,
                                      decimal totalExpense)
        {
            List<string> recommendations = new List<string>();

            if (score == null) return recommendations;

            // Check 1: Savings ratio below 20%
            decimal savingsRatioPercent = score.SavingsRatio * 100m;
            if (savingsRatioPercent < 20m)
            {
                recommendations.Add(string.Format(
                    "Your savings ratio is {0:F1}%, which is below the recommended 20%. " +
                    "Consider reducing discretionary spending to increase savings.",
                    savingsRatioPercent));
            }

            // Check 2: Non-essential categories with big month-on-month increase
            foreach (CategorySummary cat in categories)
            {
                if (!cat.IsEssential && cat.ChangePercent > 30m)
                {
                    recommendations.Add(string.Format(
                        "Your {0} expenses increased by {1:F1}% compared to last month.",
                        cat.CategoryName, cat.ChangePercent));
                }
            }

            // Check 3: Score-based general advice
            if (score.FinalScore < 40m)
            {
                recommendations.Add(
                    "Critical: Your financial health score is very low. " +
                    "Immediate reduction in non-essential spending is strongly recommended.");
            }
            else if (score.FinalScore < 60m)
            {
                recommendations.Add(
                    "Your financial health is at risk. " +
                    "Consider reducing non-essential spending this month.");
            }

            // Check 4: Essential ratio is very low (spending mostly on non-essentials)
            decimal essentialPercent = score.EssentialRatio * 100m;
            if (essentialPercent < 40m && totalExpense > 0)
            {
                recommendations.Add(string.Format(
                    "Only {0:F1}% of your spending is on essential items. " +
                    "Review your non-essential expenses.",
                    essentialPercent));
            }

            // If everything looks good
            if (recommendations.Count == 0)
            {
                recommendations.Add(
                    "Your finances look healthy this month. Keep maintaining your savings ratio above 20%.");
            }

            return recommendations;
        }

    }
}
