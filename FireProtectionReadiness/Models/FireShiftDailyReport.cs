using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FireProtectionReadiness.Models
{
    public class FireShiftDailyReport
    {
        public int Id { get; set; }
        public string Shift { get; set; }
        public DateTime Date { get; set; }
        public string Leader { get; set; }
        public string Operator1 { get; set; }
        public string Operator2 { get; set; }
        public string Fireman { get; set; }
        public string Helper1 { get; set; }
        public string Helper2 { get; set; }
        public string Helper3 { get; set; }
        public string FileName { get; set; }
        public string ContentType { get; set; }
        public string Size { get; set; }
        public string Data { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public IEnumerable<FireShiftDailyReportDetail> DailyReportDetail { get; set; }
        public IEnumerable<FireShiftDailyReportFooter> DailyReportFooter { get; set; }
    }
}
