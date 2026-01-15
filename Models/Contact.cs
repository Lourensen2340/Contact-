using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Contacts.Models
{
    public class Contact
    {
        
        
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public int Id { get; set; }

            [Required(ErrorMessage = "Имя обязательно")]
            [StringLength(100, MinimumLength = 2, ErrorMessage = "Имя должно быть от 2 до 100 символов")]
            public string Name { get; set; } = string.Empty;

            [Required(ErrorMessage = "Мобильный телефон обязателен")]
            [RegularExpression(@"^\+375(29|33|44|25)\d{7}$", ErrorMessage = "Формат: +375XXXXXXXXX")]
            public string MobilePhone { get; set; } = string.Empty;

            [StringLength(100, ErrorMessage = "Должность не более 100 символов")]
            public string? JobTitle { get; set; }

            [DataType(DataType.Date)]
            public DateTime? BirthDate { get; set; }
        
        
    }
}
