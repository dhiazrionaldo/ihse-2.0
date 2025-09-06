using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FireProtectionReadiness.Models
{
    public class FireShiftDailyReportFooter
    {
        public int Id { get; set; }
        public int HeaderId { get; set; }
        public string Item { get; set; }
        public string BbmLevel { get; set; }
        public string Condition { get; set; }
    }
}
