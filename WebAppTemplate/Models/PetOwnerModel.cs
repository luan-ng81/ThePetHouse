using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebAppTemplate.Models
{
    public class PetOwnerModel
    {
        [Key]
        public Guid PetOwnerID { get; set; }
        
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
        public string PaymentInfo { get; set; }

        [Required]
        public string Role { get; set; }

        public List<ContactUsModel> ContactUs { get; set; }

        public List<PetOwnershipModel> PetOwnerships { get; set; }

        public List<BookingModel> Bookings { get; set; }

        public List<ReviewModel> Reviews { get; set; }

        [Required]
        public DateTime DatetimeCreated { get; set; }

        public PetOwnerModel()
        {
            PetOwnerID = Guid.NewGuid();
            DatetimeCreated = DateTime.UtcNow;
        }

    }
}