using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FireProtectionReadiness.Models
{
    public class SCEChart
    {
        public string ChartID { get; set; }
        public string SCEName { get; set; }
        public int TotalPart { get; set; }
        public int TotalSCE { get; set; }
        public int SCEReady { get; set; }
        public int TotalSCEList { get; set; }
    }
}
