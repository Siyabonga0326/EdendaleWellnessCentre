using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Ikhaya_Lempilo.Models
{
    public class Booking
    {
        [Key]
        [Column(Order = 0)]
        public int Id { get; set; }

        [Required(ErrorMessage = "First name is required")]
        [StringLength(50, ErrorMessage = "First name must be up to 50 characters")]
        [Display(Name = "Name")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [Phone(ErrorMessage = "Invalid Phone Number")]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Booking Purpose is required")]
        [Display(Name = "Booking Purpose")]
        public string Reason { get; set; }


        [Required(ErrorMessage = "Additioal message is required")]
        [Display(Name = "Additional Message")]
        public string Message { get; set; }

        [Required(ErrorMessage = "Start Time is required")]
        [Display(Name = "Start Time")]
        public TimeSpan StartTime { get; set; }

        [Required(ErrorMessage = "Date of birth is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Email Address must be between 3 and 50 characters")]
        [Display(Name = "Email Address")]
        public string Email { get; set; }

      

    }
}
