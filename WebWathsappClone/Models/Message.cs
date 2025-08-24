using System.ComponentModel.DataAnnotations.Schema;

namespace WebWathsappClone.Models
{
    public class Message
    {
        public int Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }




        public string SenderId { get; set; }
        public string ReceiverId { get; set; }

        [ForeignKey("SenderId")]
        public ApplicationUser Sender { get; set; }

        [ForeignKey("ReceiverId")]
        public ApplicationUser Receiver { get; set; }

        public int ChatId { get; set; }
        public virtual Chat Chat { get; set; }
    }

    
}
