using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Contacts.Models
{
    public class ContactHistory
    {
        public int Id { get; set; }

        [Required]
        public int ContactId { get; set; }

        [Required]
        [StringLength(50)]
        public string FieldName { get; set; }

        public string OldValue { get; set; }

        public string NewValue { get; set; }

        [Required]
        public DateTime ChangedAt { get; set; }

        [Required]
        [StringLength(100)]
        public string ChangedBy { get; set; }

        // Навигационное свойство
        public Contact Contact { get; set; }
    }
}