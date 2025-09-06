using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FireProtectionReadiness.Models
{
    public class SCEDetail
    {
		public int Id { get; set; }
		public string SCEName { get; set; }
		public string SCECode { get; set; }
		public string CategoryName { get; set; }
		public int Weight { get; set; }
		public string ModifiedDate { get; set; }
		public string ModifiedBy { get; set; }
		public string NewSCEName { get; set; }
		public string NewSCECode { get; set; }
		public string NewCategoryId { get; set; }
		public int NewWeight { get; set; }
		public List<SCEDetail> SCEList { get; set; }
		public string NewTerminalId { get; set; }
	}
}
