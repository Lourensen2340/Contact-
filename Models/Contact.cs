using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Contacts.Models
{
    public class Contact
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Имя обязательно")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Имя должно быть от 2 до 100 символов")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Мобильный телефон обязателен")]
        [RegularExpression(@"^(\+375|80|375)(29|33|44|25|17)\d{7}$",
            ErrorMessage = "Формат: +375XXXXXXXXX, 80XXXXXXXXX или 375XXXXXXXXX")]
        public string MobilePhone { get; set; }

        [StringLength(100, ErrorMessage = "Должность не должна превышать 100 символов")]
        public string JobTitle { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Column(TypeName = "date")]
        public DateTime? BirthDate { get; set; }
    }
}