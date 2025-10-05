using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebAppTemplate.Models
{
    public class EmployeeModel
    {
        [Key]
        public Guid EmployeeID { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string PhoneNumber { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        [Required]
        public string Address { get; set; }

        [Required]
        public string Role { get; set; }

        public List<EmployeeBookingResponsibilityModel> EmployeeBookingResponsibilities { get; set; }

        [Required]
        public DateTime DatetimeCreated { get; set; }

        public EmployeeModel()
        {
            EmployeeID = Guid.NewGuid();
            DatetimeCreated = DateTime.UtcNow;
        }

    }
}