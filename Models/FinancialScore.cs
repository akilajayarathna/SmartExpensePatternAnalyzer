using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartExpensePatternAnalyzer.Models
{
    public class FinancialScore
    {
        public int ScoreID { get; set; }
        public int UserID { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public decimal SavingsRatio { get; set; }
        public decimal StabilityIndex { get; set; }
        public decimal EssentialRatio { get; set; }
        public decimal FinalScore { get; set; }
        public string Classification { get; set; }
        public string ColorCode { get; set; }


    }
}
