using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FireProtectionReadiness.Models
{
	public class EQDetail
	{
		public int Id { get; set; }
		public string EquipmentName { get; set; }
        public string EquipmentCode { get; set; }		
		public string CategoryName { get; set; }
		public int Weight { get; set; }
		public string ModifiedDate { get; set; }
		public string ModifiedBy { get; set; }
		public string NewEquipmentName { get; set; }
		public string NewEquipmentCode { get; set; }
		public string NewCategoryId { get; set; }
		public int NewWeight { get; set; }
		public List<EQDetail> EQList { get; set; }
		public string NewTerminalId { get; set; }
	}
}
