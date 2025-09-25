namespace PeopleManagement.Models.ViewModels
{
    public class CreatePersonViewModel
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string PhoneNumber { get; set; }
        public string Job { get; set; }
        public string? Avatar {  get; set; }
        public IFormFile? AvatarFile { get; set; }
    }
}
