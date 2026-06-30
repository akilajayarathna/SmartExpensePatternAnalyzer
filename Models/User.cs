using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartExpensePatternAnalyzer.Models
{
    public class User
    {
        public int UserID { get; set; }
        public string UserName { get; set; }
        public decimal MonthlyIncome { get; set; }
        public decimal SavingsGoal { get; set; }
        public decimal AnomalyThreshold { get; set; }

    }
}
