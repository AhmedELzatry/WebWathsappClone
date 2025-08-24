using System.ComponentModel.DataAnnotations.Schema;
using static System.Net.Mime.MediaTypeNames;

namespace WebWathsappClone.Models
{
    public class Chat
    {
        public int Id { get; set; }
        public string User1Id { get; set; }
        public string User2Id { get; set; }

        [ForeignKey("User1Id")]
        public ApplicationUser User1 { get; set; }

        [ForeignKey("User2Id")]
        public ApplicationUser User2 { get; set; }

        public virtual ICollection<Message> Messages { get; set; }
    }
}
