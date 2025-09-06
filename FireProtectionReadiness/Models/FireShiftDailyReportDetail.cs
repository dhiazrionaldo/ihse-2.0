
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FireProtectionReadiness.Models
{
    public class FireShiftDailyReportDetail
    {
        public int Id { get; set; }
        public int HeaderId { get; set; }
        public int EQDetailId { get; set; }
        public string EarlyTankLevel { get; set; }
        public string LatestTankLevel { get; set; }
        public DateTime Time { get; set; }
        public string Area { get; set; }
        public string Activity { get; set; }
        public string Note { get; set; }
    }
}
