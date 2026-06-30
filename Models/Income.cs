using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartExpensePatternAnalyzer.Models
{
    public class Income
    {
        public int IncomeID { get; set; }
        public int UserID { get; set; }
        public DateTime IncomeDate { get; set; }
        public decimal Amount { get; set; }
        public string Source { get; set; }
        public string Description { get; set; }

    }
}
