using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FireProtectionReadiness.Models
{
    public class EquipmentList
    {
        public int Id { get; set; }
        public string LocationId { get; set; }
        public string SubLocation { get; set; }
        public int EqDetailId { get; set; }
        public string EquipmentNumber { get; set; }
        public string TagNumber { get; set; }
        public bool IsUnique { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime ModifiedDate { get; set; }
        public string ModifiedBy { get; set; }
    }
}
