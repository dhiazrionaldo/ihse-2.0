using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace FireProtectionReadiness.Models
{
    public class ReminderNotifications
    {
        public string Title { get; set; }
        public DateTime DueDate { get; set; }
        public string TagNumber { get; set; }
        public DateTime LastInspectionDate { get; set; }

    }
}
