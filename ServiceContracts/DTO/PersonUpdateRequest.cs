using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Entities;
using ServiceContracts.Enums;
using Entities;

namespace ServiceContracts.DTO
{
    public class PersonUpdateRequest
    {
        public string? Avatar { get; set; }

        [Required(ErrorMessage = "Person ID can't be blank")]
        public Guid PersonID { get; set; }


        [Required(ErrorMessage = "First Name can't be blank")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last Name can't be blank")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Email can't be blank")]
        [EmailAddress(ErrorMessage = "Email value should be a valid email")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Date Of Birth can't be blank")]
        public DateTime? DateOfBirth { get; set; }

        public string Job { get; set; }


        public Person ToPerson()
        {
            return new Person() { Avatar = Avatar, PersonID = PersonID, FirstName = FirstName, LastName = LastName, Email = Email, PhoneNumber = PhoneNumber, DateOfBirth = DateOfBirth , Job = Job};
        }
    }
}
