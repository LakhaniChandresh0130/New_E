namespace book_item.Models;
public class t_item
{
    public int c_itemid {get; set;}

    public string c_name {get; set;}

    public string c_category{get; set;}

    public string? c_image{get; set;}

    public IFormFile? c_imagefile{get; set;}

    public int c_cost{get; set;}
    
    public int c_stock{get; set;}

    public int c_astock {get; set;}
}