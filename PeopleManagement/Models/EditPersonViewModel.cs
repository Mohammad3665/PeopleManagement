public class EditPersonViewModel
{
    public Guid PersonID { get; set; }

    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string? Email { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Job { get; set; }

    // Previus avatar location
    public string? Avatar { get; set; }

    // New File (optional)
    public IFormFile? NewAvatarFile { get; set; }
}
