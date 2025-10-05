using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace WebAppTemplate.Models
{
    public enum BookingStatus
    {
        CONFIRMED = 0,
        CHECKED_IN = 1,  
        COMPLETED = 2,   
        CANCELLED = 3
    }

    public class BookingModel
    {
        [Key]
        public Guid BookingID { get; set; }

        [Required]
        public Guid PetOwnerID { get; set; }

        [Required]
        public Guid PetID { get; set; }

        [Required]
        public decimal Price { get; set; }

        [Required]
        public DateTime BookingStartTime { get; set; }

        [Required] 
        public DateTime BookingEndTime { get; set; }

        public DateTime? CheckedIn { get; set; }

        public DateTime? CheckedOut { get; set; }

        [Required]
        public BookingStatus Status { get; set; }

        public List<EmployeeBookingResponsibilityModel> EmployeeResponsibilities { get; set; }

        public ReviewModel Review { get; set; }

        [Required]
        public List<PaymentModel> Payments { get; set; }

        [Required]
        public DateTime DatetimeCreated { get; set; }

        public BookingModel()
        {
            BookingID = Guid.NewGuid();
            DatetimeCreated = DateTime.UtcNow;
        }
    }
}