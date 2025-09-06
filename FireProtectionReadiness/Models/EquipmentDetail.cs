using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FireProtectionReadiness.Models
{
    public class EquipmentDetail
    {
        public int Id { get; set; }
        public string EquipmentCode { get; set; }
        public string EquipmentName { get; set; }
        public int Weight { get; set; } 
        public string CategoryId { get; set; }
		public string CategoryName { get; set; }
		public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime ModifiedDate { get; set; }
        public string ModifiedBy { get; set; }

        public DateTime? ValidateAt { get; set; }
        public string ValidateBy { get; set; }

        public string TagNumber { get; set; }
        public int Score { get; set; }
		public int ListCount { get; set; }
		public double Percentage { get; set; }
		public IEnumerable<InspectionEquipmentTable> InspectionParts { get; set; }
        //public string Location { get; set; }
    }
}
