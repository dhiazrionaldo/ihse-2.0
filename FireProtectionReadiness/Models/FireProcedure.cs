using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FireProtectionReadiness.Models
{
    public class FireProcedure
    {
        public int Id { get; set; }
        public string DocNo { get; set; }
		public string DocName { get; set; }
		public DateTime Date { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string FileName { get; set; }
        public string ContentType { get; set; }
        public int FileSize { get; set; }
        public byte[] Data { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime ModifiedDate { get; set; }
        public int TerminalId { get; set; }
        public string TerminalName { get; set; }

        public string Level { get; set; }
    }
}
