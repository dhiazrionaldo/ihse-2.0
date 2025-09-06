using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FireProtectionReadiness.Models
{
    public class InspectionEquipmentTable
    {
        public int Id { get; set; }
        public int EqlistId { get; set; }
        public int PartId { get; set; }
        public string PartName { get; set; }
        public int Weight { get; set; }
        public int Score { get; set; }
        public int TotalScore { get; set; }
        public string Remark { get; set; }
        public bool IsDaily { get; set; }
        public bool IsWeekly { get; set; }
        public bool IsMonthly { get; set; }
        public bool IsYearly { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime ModifiedDate { get; set; }
        public string ModifiedBy { get; set; }
        public string EquipmentName { get; set; }
        public int LocationID { get; set; }
        public string LocationName { get; set; }
        public string SubLocation { get; set; }
        public string TagNumber { get; set; }
		public string FileName { get; set; }
		public string ContentType { get; set; }
		public long Size { get; set; }
		public byte[] Data { get; set; }
        public string Good { get; set; }
        public string Warning { get; set; }
        public string Bad { get; set; }
        public string CategoryName { get; set; }
    }
}
