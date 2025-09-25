using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Entities
{
    public class Person
    {
        public string? Avatar { get; set; }

        [Key]
        public Guid PersonID { get; set; }

        [StringLength(20)]
        public string? FirstName { get; set; }

        [StringLength(20)]
        public string? LastName { get; set; }

        [StringLength (40)]
        public string? Email { get; set; }

        [MaxLength (11)]
        public string? PhoneNumber { get; set; }

        public DateTime? DateOfBirth { get; set; }

        [StringLength(20)]
        public string? Job { get; set; }

    }
}
