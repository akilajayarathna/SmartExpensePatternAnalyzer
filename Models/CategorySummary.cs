using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartExpensePatternAnalyzer.Models
{
    public class CategorySummary
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
        public bool IsEssential { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal Percentage { get; set; }
        public decimal ChangePercent { get; set; }  // vs previous month

    }
}
