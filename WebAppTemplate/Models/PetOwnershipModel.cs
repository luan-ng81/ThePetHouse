using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebAppTemplate.Models
{
    public class PetOwnershipModel
    {
        [Key]
        public Guid PetOwnershipID { get; set; }

        [Required]
        public Guid PetOwnerID { get; set; }

        [Required]
        public Guid PetID { get; set; }

        public PetOwnershipModel()
        {
            PetOwnershipID = Guid.NewGuid();
        }
    }
}