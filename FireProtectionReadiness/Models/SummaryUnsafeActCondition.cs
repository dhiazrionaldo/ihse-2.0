using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FireProtectionReadiness.Models
{
    public class SummaryUnsafeActCondition
    {
        public string Terminal { get; set; }
        public string InProgress { get; set; }
        public string Closed { get; set; }
        public string Total { get; set; }
    }
}
