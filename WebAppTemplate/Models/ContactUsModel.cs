using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAppTemplate.Models
{
    [Table("ContactUsSubmissions")]
    public class ContactUsModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid ContactUsSubmissionId { get; set; }

        public Guid? PetOwnerID { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "Full name cannot exceed 100 characters")]
        public string FullName { get; set; }

        [Required]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        [StringLength(255)]
        public string Email { get; set; }

        [Phone]
        [StringLength(20)]
        public string PhoneNumber { get; set; }

        [Required]
        [StringLength(200, ErrorMessage = "Subject cannot exceed 200 characters")]
        public string Subject { get; set; }

        [Required]
        [StringLength(2000, MinimumLength = 10, ErrorMessage = "Message must be between 10 and 2000 characters")]
        public string Message { get; set; }

        [Required]
        public DateTime SubmittedDate { get; set; }

        public bool IsResolved { get; set; }

        public ContactUsModel()
        {
            ContactUsSubmissionId = Guid.NewGuid();
            SubmittedDate = DateTime.UtcNow;
            IsResolved = false;
        }
    }
}