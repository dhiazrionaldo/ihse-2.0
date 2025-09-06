using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FireProtectionReadiness.Models
{
    public class EquipmentChart
    {
        public string ChartID { get; set; }
        public string EquipmentName { get; set; }
        public int TotalPart { get; set; }
        public int TotalEquipment { get; set; }
        public int EquipmentReady { get; set; }
        public int TotalEQList { get; set; }
    }
}
