using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FireProtectionReadiness.Models
{
    public class EquipmentPartHistory
    {
        public int Id { get; set; }
        public string PartName { get; set; }
        public int Score { get; set; }
        public int TotalScore { get; set; }
        public string Remark { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime ModifiedDate { get; set; }
    }
}
