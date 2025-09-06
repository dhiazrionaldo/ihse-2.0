using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FireProtectionReadiness.Models
{
    public class IncidentReport
    {
        public int Id { get; set; }
        public string NoPek { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Function { get; set; }
        public string Section { get; set; }
        public DateTime Date { get; set; }
        public string FileName { get; set; }
        public string ContentType { get; set; }
        public int FileSize { get; set; }
        public byte[] Data { get; set; }
        public DateTime CreatedDateTime { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedDateTime { get; set; }
        public string ModifiedBy { get; set; }
    }
}
