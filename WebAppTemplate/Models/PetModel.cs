using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebAppTemplate.Models
{
    public class PetModel
    {
        [Key]
        public Guid PetID { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Breed { get; set; }

        [Required]
        public int Age { get; set; }

        [Required]
        public string MedicalHistory { get; set; }

        [Required]
        public string FeedingInstructions { get; set; }

        public List<PetOwnershipModel> PetOwnerships { get; set; }

        public List<BookingModel> Bookings { get; set; }

        public List<ReviewModel> Reviews { get; set; }

        [Required]
        public DateTime DatetimeCreated { get; set; }

        public PetModel()
        {
            PetID = Guid.NewGuid();
            DatetimeCreated = DateTime.UtcNow;
        }

    }
}