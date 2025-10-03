using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebAppTemplate.Models
{
    public enum PaymentStatus
    {
        PENDING = 0,
        PROCESSING = 1,
        COMPLETED = 2,
        FAILED = 3,
        CANCELLED = 4,
        REFUNDED = 5,
        EXPIRED = 6
    }

    public class PaymentModel
    {
        [Key]
        public Guid PaymentID { get; set; }

        [Required]
        public Guid BookingID { get; set; }

        [Required]
        public decimal Amount { get; set; }

        [Required] 
        public PaymentStatus Status { get; set; }

        [Required]
        public string PaymentMethod { get; set; }

        [Required]
        public DateTime PaymentDate { get; set; }

        public PaymentModel()
        {
            PaymentID = Guid.NewGuid();
            PaymentDate = DateTime.UtcNow;
        }
    }
}