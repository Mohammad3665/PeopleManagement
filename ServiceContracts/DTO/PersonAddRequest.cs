using Entities;
using System.ComponentModel.DataAnnotations;

namespace ServiceContracts.DTO
{
    public class PersonAddRequest
    {
        public string? Avatar { get; set; }


        [Required(ErrorMessage = "First Name can't be blank")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last Name can't be blank")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Email can't be blank")]
        [EmailAddress(ErrorMessage = "Email value should be a valid email")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        public string PhoneNumber { get; set; }

        [DataType(DataType.Date)]
        [Required(ErrorMessage = "Date Of Birth can't be blank")]
        public DateTime? DateOfBirth { get; set; }

        public string Job { get; set; }

        public Person ToPerson()
        {
            return new Person() { Avatar = Avatar, FirstName = FirstName, LastName = LastName, Email = Email, DateOfBirth = DateOfBirth, Job = Job, PhoneNumber = PhoneNumber };
        }
    }
}
