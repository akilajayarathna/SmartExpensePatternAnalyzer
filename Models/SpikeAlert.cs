using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartExpensePatternAnalyzer.Models
{
    public class SpikeAlert
    {
        public int AlertID { get; set; }
        public int UserID { get; set; }
        public int CategoryID { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public decimal Deviation { get; set; }
        public bool IsSpike { get; set; }
        public string AlertMessage { get; set; }

    }
}
