using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebAppTemplate.Models
{
    public class EmployeeBookingResponsibilityModel
    {
        [Key]
        public Guid EmployeeBookingResponsibilityID { get; set; }

        [Required]
        public Guid EmployeeID { get; set; }

        [Required]
        public Guid BookingID { get; set; }

        [Required]
        public bool IsPrimaryCaretaker { get; set; }


        [Required]
        public DateTime AssignedDate { get; set; }

        public EmployeeBookingResponsibilityModel()
        {
            EmployeeBookingResponsibilityID = Guid.NewGuid();
            AssignedDate = DateTime.UtcNow;
        }
    }
}