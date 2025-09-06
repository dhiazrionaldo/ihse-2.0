using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
namespace FireProtectionReadiness.Models
{
    public class UnsafeActCondition
    {
        public int Id { get; set; }
        public int FlagStatus { get; set; }
        public string Title { get; set; }
        [DisplayFormat(DataFormatString = "{0:dd MMM yyyy}")]
        public DateTime Date { get; set; }
        public string ReportBy { get; set; }
        public string Description { get; set; }
        public string Function { get; set; }
        public string Section { get; set; }
        public string FileName { get; set; }
        public string ContentType { get; set; }
        public int FileSize { get; set; }
        public byte[] Data { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public string ModifiedDate { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
    }

    public class UnsafeActConditionHistory
	{
        public int Id { get; set; }
        public int IdHistory { get; set; }
        public int FlagStatus { get; set; }
        public string Title { get; set; }
        [DisplayFormat(DataFormatString = "{0:dd MMM yyyy}")]
        public DateTime Date { get; set; }
        public string ReportBy { get; set; }
        public string Description { get; set; }
        public string Function { get; set; }
        public string Section { get; set; }
        public string FileName { get; set; }
        public string ContentType { get; set; }
        public int FileSize { get; set; }
        public byte[] Data { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public string ModifiedDate { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
    }

    public class UnsafeActConditionHistoryList
	{
        public List<UnsafeActCondition> UnsafeActCondition { get; set; }
        public List<UnsafeActConditionHistory> UnsafeActConditionHistory { get; set; }
    }
}
