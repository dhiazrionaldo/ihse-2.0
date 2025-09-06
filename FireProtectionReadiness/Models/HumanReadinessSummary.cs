using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Data.SqlClient;
using System.ComponentModel.DataAnnotations;
using Dapper;

namespace FireProtectionReadiness.Models
{
    public class HumanReadinessSummary
    {
        public string Position { get; set; }
        public int Total { get; set; }
    }
}
