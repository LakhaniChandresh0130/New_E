namespace book_item.Models;
public class t_perchase
{
    public int c_pid{get; set;}
    
    public int c_astock{get; set;}
    public string c_name {get; set;}

    public string c_category {get; set;}

    public string c_image {get; set;}

    public int c_quantity{get; set;}
    public int c_totalcost{get; set;}
}



// editingid = $(this).data("id");
//                 var c_name = $(this).data("name");
//                 var c_category = $(this).data("category");
//                 var c_astock=$(this).data("stock");
//                 var c_cost = $(this).data("cost");
//                 var c_image=$(this).data("image");
//                 console.log(c_image);
