using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FireProtectionReadiness.Models
{
	public class EQList
	{
		public int Id { get; set; }
        public string TagNumber { get; set; }
		public string EquipmentName { get; set; }
		public int LocationId { get; set; }
		public string LocationName { get; set; }
		public string SubLocation { get; set; }
		public string EquipmentNumber { get; set; }
		public int EQDetailId { get; set; }
		public string EquipmentCode { get; set; }
		public bool isUnique { get; set; }
		public string ModifiedDate { get; set; }
		public string ModifiedBy { get; set; }
		public int TerminalId { get; set; }
	}
}
