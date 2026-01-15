using System;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;
using Contacts.Models;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Contacts.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Contact> Contacts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Настройка конвертации DateTime для PostgreSQL (требуется UTC)
            var dateTimeConverter = new ValueConverter<DateTime, DateTime>(
                v => v.Kind == DateTimeKind.Unspecified 
                    ? DateTime.SpecifyKind(v, DateTimeKind.Utc) 
                    : v.ToUniversalTime(),
                v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

            var nullableDateTimeConverter = new ValueConverter<DateTime?, DateTime?>(
                v => v.HasValue 
                    ? (v.Value.Kind == DateTimeKind.Unspecified 
                        ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) 
                        : v.Value.ToUniversalTime())
                    : v,
                v => v.HasValue 
                    ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) 
                    : v);

            modelBuilder.Entity<Contact>()
                .Property(e => e.BirthDate)
                .HasConversion(nullableDateTimeConverter);
        }
    }   
}