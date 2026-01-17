namespace treatment_booking.Models;

public class t_treatment
{
    public int c_treatmentid{get;set;}

    public string c_departmentname{get;set;}

    public string c_treatmentname{get;set;}    
    public int c_chargeperday{get;set;}

    public int c_mindays{get;set;}

    public int c_maxdays{get;set;} 
    public string  c_status{get;set;}
}