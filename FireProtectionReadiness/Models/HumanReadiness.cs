using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Data.SqlClient;
using System.ComponentModel.DataAnnotations;
using Dapper;

namespace FireProtectionReadiness.Models
{
    public class HumanReadiness
    {
		public int Id { get; set; }
        public string NIP { get; set; }
        public string Name { get; set; }
        public int Position { get; set; }
        public string PhoneNumber { get; set; }
        public int UserType { get; set; }
		public bool IsAvailable { get; set; }
		public string Remark { get; set; }
		public string ModifiedBy { get; set; }
        public DateTime ModifiedDate { get; set; }
    }
}
