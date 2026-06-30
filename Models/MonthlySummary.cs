using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartExpensePatternAnalyzer.Models
{
    public class MonthlySummary
    {
        public int SummaryID { get; set; }
        public int UserID { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public decimal TotalIncome { get; set; }
        public decimal TotalExpense { get; set; }
        public decimal TotalSavings { get; set; }
        public string TrendDirection { get; set; }
        public decimal TrendChangePercent { get; set; }

    }
}
