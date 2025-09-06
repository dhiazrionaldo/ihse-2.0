using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace FireProtectionReadiness.Models
{
	public class User
	{
        //public int Id { get; set; }
        //public string Name { get; set; }
        //public string RoleName { get; set; }
        //      public string NewUser { get; set; }
        //      public string NewRole { get; set; }
        //      public string Password { get; set; }
        //      public string Email { get; internal set; }

        [Required]
        public string Name { get; set; }

        [Required]
        [RegularExpression("^[a-zA-Z0-9_\\.-]+@([a-zA-Z0-9-]+\\.)+[a-zA-Z]{2,6}$", ErrorMessage = "E-mail is not valid")]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

    }
}
