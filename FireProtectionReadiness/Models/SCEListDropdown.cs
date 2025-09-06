using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FireProtectionReadiness.Models
{
    public class SCEListDropdown
    {
        public int Id { get; set; }
        public string SCEName { get; set; }
        public int TotalScore { get; set; }
        public string Good { get; set; }
        public string Warning { get; set; }
        public string Bad { get; set; }
    }
}
