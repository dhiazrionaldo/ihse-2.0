using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FireProtectionReadiness.Models
{
    public class SCEPartHistory
    {
        public int Id { get; set; }
        public string SCEPartName { get; set; }
        public int Score { get; set; }
        public int TotalScore { get; set; }
        public string Remark { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime ModifiedDate { get; set; }
    }
}
