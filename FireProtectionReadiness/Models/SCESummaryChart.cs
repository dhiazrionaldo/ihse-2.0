using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FireProtectionReadiness.Models
{
    public class SCESummaryChart
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int Weight { get; set; }
        public int Score { get; set; }
    }
}
