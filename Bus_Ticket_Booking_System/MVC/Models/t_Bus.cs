using System.ComponentModel.DataAnnotations;

namespace MVC;

public class t_Bus
{


    public int BusId{get;set;}

    [Required(ErrorMessage ="Bus Name Is Required")]
    public string BusName{get;set;}

    [Required(ErrorMessage ="Bus Source Is Required")]
    public string Source{get;set;}

    [Required(ErrorMessage ="Bus Destination Is Required")]
    public string Destination{get;set;}

    [Required(ErrorMessage ="Travel Date Is Required")]
    public string TravelDate{get;set;}

    [Required(ErrorMessage ="Total Seat Is Required")]
    public int TotalSeat{get;set;}

    public int Price{get;set;}

}
