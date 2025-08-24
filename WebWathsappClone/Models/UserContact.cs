// UserContact.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebWathsappClone.Models
{
    public class UserContact
    {
        public int Id { get; set; }

        [Required]
        public string OwnerId { get; set; } // The user who owns this contact entry
        [ForeignKey(nameof(OwnerId))]
        public ApplicationUser Owner { get; set; }

        [Required]
        public string ContactUserId { get; set; } // The user who is being added as contact
        [ForeignKey(nameof(ContactUserId))]
        public ApplicationUser ContactUser { get; set; }

        public DateTime AddedDate { get; set; } = DateTime.UtcNow;
        public string? CustomName { get; set; } // Optional custom name for the contact
    }
}