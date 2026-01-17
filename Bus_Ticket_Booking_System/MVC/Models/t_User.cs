using System.ComponentModel.DataAnnotations;

namespace MVC;

public class t_User
{
    public int CustomerId{get;set;}

    [Required(ErrorMessage ="Name Is Required")]
    public string Name{get;set;}

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid Email Address")]
    public string Email{get;set;}

    [Required(ErrorMessage = "Password is required")]
    public string Password{get;set;}

     [Required(ErrorMessage = "Mobile Number is required")]
    public string Mobile{get;set;}

    [Required(ErrorMessage = "Gender is required")]
    public string Gender{get;set;}

    // public string ProfilePhoto{get;set;}

    // public IFormFile? ProfilePhotoFile{get;set;}
}
