// ApplicationUser.cs
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebWathsappClone.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }

      
        public bool IsOnline {get; set;} = false; // Indicates if the user is currently online
        
        [NotMapped]
        public IFormFile? ImageFile { get; set; }
        public string ProfilePictureUrl { get; set; } = "https://via.placeholder.com/150";

        // Navigation properties for contacts
        public ICollection<UserContact> Contacts { get; set; } = new List<UserContact>(); // Users I've added
        public ICollection<UserContact> ContactOf { get; set; } = new List<UserContact>(); // Users who added me

        // Messages
        public ICollection<Message> SentMessages { get; set; } = new List<Message>();
        public ICollection<Message> ReceivedMessages { get; set; } = new List<Message>();

        public ICollection<Chat> Chats { get; set; } = new List<Chat>();
    }
}