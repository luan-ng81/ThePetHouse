using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebAppTemplate.Models
{
    public class ReviewModel
    {
        [Key]
        public Guid ReviewID { get; set; }

        [Required]
        public Guid PetOwnerID { get; set; }

        [Required]
        public Guid PetID { get; set; }

        [Required]
        public Guid BookingID { get; set; }

        [Required]
        public string Comment { get; set; }

        [Required]
        [RangeAttribute(1, 5)]
        public int Rating { get; set; }

        [Required]
        public DateTime ReviewedDate { get; set; }

        public ReviewModel()
        {
            ReviewID = Guid.NewGuid();
            ReviewedDate = DateTime.UtcNow;
        }
    }
}