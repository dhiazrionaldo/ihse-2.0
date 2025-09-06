using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FireProtectionReadiness.Models
{
    public class HumanReadinessLevel
    {
        public int Id { get; set; }
        public string Level { get; set; }
        public int Threshold { get; set; }
        public string ColorMain { get; set; }
        public string ColorSub { get; set; }
    }
}
