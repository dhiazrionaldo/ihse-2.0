using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FireProtectionReadiness.Models
{
    public class SCEDetailHistory
    {
        public int Id { get; set; }
        public string SCECode { get; set;}
        public string SCEName { get; set;}
        public string TagNumber { get; set; }
        public int TotalScore { get; set; }
        public string Remark { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime ModifiedDate { get; set; }

    }
}
