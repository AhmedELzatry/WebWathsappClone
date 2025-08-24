using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using WebWathsappClone.Models;

namespace WebWathsappClone.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Chat> Chats { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<UserContact> Contacts { get; set; }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);


            

            builder.Entity<Chat>(entity =>
            {
                entity.HasOne(c => c.User1)
                      .WithMany(u => u.Chats)
                      .HasForeignKey(c => c.User1Id)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(c => c.User2)
                      .WithMany()
                      .HasForeignKey(c => c.User2Id)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(c => c.Messages)
                      .WithOne(m => m.Chat)
                      .HasForeignKey(m => m.ChatId)
                      .OnDelete(DeleteBehavior.Restrict);  // Changed to Restrict
            });

            builder.Entity<UserContact>(entity =>
            {
                entity.HasKey(uc => uc.Id);

                // Relationship: Owner has many UserContacts
                entity.HasOne(uc => uc.Owner)
                    .WithMany(u => u.Contacts)
                    .HasForeignKey(uc => uc.OwnerId)
                    .OnDelete(DeleteBehavior.Restrict); // Prevent cascade delete

                // Relationship: ContactUser is in many UserContacts
                entity.HasOne(uc => uc.ContactUser)
                    .WithMany(u => u.ContactOf)
                    .HasForeignKey(uc => uc.ContactUserId)
                    .OnDelete(DeleteBehavior.Restrict); // Prevent cascade delete

                // Add index for better query performance
                entity.HasIndex(uc => uc.OwnerId);
                entity.HasIndex(uc => uc.ContactUserId);

                // Ensure unique combination of OwnerId and ContactUserId
                entity.HasIndex(uc => new { uc.OwnerId, uc.ContactUserId })
                    .IsUnique();
            });

            // If you have Message and Chat entities, configure them here too
        

            builder.Entity<Message>(entity =>
            {
                entity.HasOne(m => m.Sender)
                      .WithMany(u => u.SentMessages)
                      .HasForeignKey(m => m.SenderId)
                      .OnDelete(DeleteBehavior.Restrict);  // Changed to Restrict

                entity.HasOne(m => m.Receiver)
                      .WithMany(u => u.ReceivedMessages)
                      .HasForeignKey(m => m.ReceiverId)
                      .OnDelete(DeleteBehavior.Restrict);  // Changed to Restrict

                entity.HasOne(m => m.Chat)
                      .WithMany(c => c.Messages)
                      .HasForeignKey(m => m.ChatId)
                      .OnDelete(DeleteBehavior.Restrict);  // Changed to Restrict
            });
        }
    }
}
