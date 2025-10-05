using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebAppTemplate.Models
{
    public class ContactUsModel
    {
        [Key]
        public Guid ContactUsID { get; set; }
        
        [Required]
        public Guid PetOwnerID { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Content { get; set; }

        [Required]
        public DateTime SentDate { get; set; }


        public ContactUsModel()
        {
            ContactUsID = Guid.NewGuid();
            SentDate = DateTime.UtcNow;
        }


    }
}