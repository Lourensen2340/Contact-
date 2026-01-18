using Microsoft.EntityFrameworkCore;
using Contacts.Models;

namespace Contacts.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Contact> Contacts { get; set; }
        public DbSet<ContactHistory> ContactHistories { get; set; } // Оставляем, но не используем

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Настройка Contact
            modelBuilder.Entity<Contact>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.MobilePhone).IsRequired().HasMaxLength(20);
                entity.Property(e => e.JobTitle).HasMaxLength(100);
                entity.Property(e => e.BirthDate).HasColumnType("date");
            });

            // Настройка ContactHistory (оставляем, но не используем)
            modelBuilder.Entity<ContactHistory>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FieldName).IsRequired().HasMaxLength(50);
                entity.Property(e => e.ChangedBy).IsRequired().HasMaxLength(100);
                entity.Property(e => e.ChangedAt).IsRequired();

                // Связь с Contact
                entity.HasOne(ch => ch.Contact)
                    .WithMany()
                    .HasForeignKey(ch => ch.ContactId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }

        public override int SaveChanges()
        {
            UpdateDateTimeKinds();
            return base.SaveChanges();
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            UpdateDateTimeKinds();
            return await base.SaveChangesAsync(cancellationToken);
        }

        private void UpdateDateTimeKinds()
        {
            var entries = ChangeTracker.Entries<Contact>();

            foreach (var entry in entries)
            {
                var contact = entry.Entity;
                // Убеждаемся, что BirthDate имеет правильный Kind для PostgreSQL
                if (contact.BirthDate.HasValue && contact.BirthDate.Value.Kind == DateTimeKind.Unspecified)
                {
                    contact.BirthDate = DateTime.SpecifyKind(contact.BirthDate.Value.Date, DateTimeKind.Utc);
                }
            }
        }
    }
}