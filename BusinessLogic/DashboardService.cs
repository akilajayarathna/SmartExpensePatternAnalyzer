using SmartExpensePatternAnalyzer.DataAccess;
using SmartExpensePatternAnalyzer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartExpensePatternAnalyzer.BusinessLogic
{
    public class DashboardData
    {
        public MonthlySummary Summary { get; set; }
        public FinancialScore Score { get; set; }
        public List<CategorySummary> Categories { get; set; }
        public List<SpikeAlert> SpikeAlerts { get; set; }
        public List<MonthlySummary> AllMonths { get; set; }
    }

    public class DashboardService
    {
        private readonly MonthlySummaryDAO summaryDAO = new MonthlySummaryDAO();
        private readonly FinancialScoreDAO scoreDAO = new FinancialScoreDAO();
        private readonly SpikeAlertDAO alertDAO = new SpikeAlertDAO();
        private readonly CategoryAnalyzer catAnalyzer = new CategoryAnalyzer();

        public DashboardData GetDashboardData(int userID, int month, int year)
        {
            DashboardData data = new DashboardData();

            data.Summary = summaryDAO.GetByMonth(userID, month, year);
            data.Score = scoreDAO.GetByMonth(userID, month, year);
            data.Categories = catAnalyzer.Analyze(userID, month, year);
            data.SpikeAlerts = alertDAO.GetSpikesByMonth(userID, month, year);
            data.AllMonths = summaryDAO.GetAll(userID);

            return data;
        }
    }

}
