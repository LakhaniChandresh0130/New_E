using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace Library_system.Models;

public class t_user
{
    public int c_userid { get; set; }
    [Required(ErrorMessage = "User name is required....model")]
    public string c_username { get; set; } 
    public string c_email { get; set; } 
    public string c_password { get; set; } 
    public string c_state { get; set; } 
    public string c_city { get; set; } 

    public string? c_image { get; set; }
    public IFormFile? c_imagefile { get; set; }

    public string c_dob { get; set; }
    
}
