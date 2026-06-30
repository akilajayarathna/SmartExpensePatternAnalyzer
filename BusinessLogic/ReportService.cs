using SmartExpensePatternAnalyzer.DataAccess;
using SmartExpensePatternAnalyzer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartExpensePatternAnalyzer.BusinessLogic
{
    public class ReportService
    {
        private readonly MonthlySummaryDAO summaryDAO = new MonthlySummaryDAO();
        private readonly FinancialScoreDAO scoreDAO = new FinancialScoreDAO();
        private readonly SpikeAlertDAO alertDAO = new SpikeAlertDAO();
        private readonly CategoryAnalyzer catAnalyzer = new CategoryAnalyzer();
        private readonly RecommendationEngine recEngine = new RecommendationEngine();
        private readonly PDFGenerator pdfGen = new PDFGenerator();

        // Returns the file path on success, or an error message starting with "ERROR:"
        public string GenerateReport(int userID, int month, int year)
        {
            // Check data exists
            MonthlySummary summary = summaryDAO.GetByMonth(userID, month, year);
            if (summary == null)
                return "ERROR: No data found for the selected month. " +
                       "Please add income or expense records first.";

            // Fetch everything needed
            FinancialScore score = scoreDAO.GetByMonth(userID, month, year);
            List<CategorySummary> categories = catAnalyzer.Analyze(userID, month, year);
            List<SpikeAlert> alerts = alertDAO.GetSpikesByMonth(userID, month, year);

            // Generate recommendations
            List<string> recommendations = recEngine.Generate(
                score, categories,
                summary.TotalIncome,
                summary.TotalExpense);

            // Build PDF and return file path
            string filePath = pdfGen.GenerateReport(
                month, year,
                summary, score,
                categories, alerts,
                recommendations);

            return filePath;
        }

    }
}
