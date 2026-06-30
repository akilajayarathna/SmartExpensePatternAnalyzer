using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartExpensePatternAnalyzer
{
    public static class SessionManager
    {
        public static int CurrentUserID { get; set; }
        public static string UserName { get; set; }
        public static decimal MonthlyIncome { get; set; }
        public static decimal SavingsGoal { get; set; }
        public static decimal AnomalyThreshold { get; set; }

    }
}
