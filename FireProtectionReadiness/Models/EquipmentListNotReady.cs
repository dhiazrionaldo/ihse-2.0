using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FireProtectionReadiness.Models
{
    public class EquipmentListNotReady
    {
        public int EQDetailId { get; set; }
        public int EQListId { get; set; }
        public string EquipmentName { get; set; }
        public string TagNumber { get; set; }
        public int TotalWeight { get; set; }
        public int TotalScore { get; set; }
        public DateTime ModifiedDate { get; set; }
        public string ModifiedBy { get; set; }
    }
}
