namespace Employee_leave.Models
{
    public class t_employ
    {
        public int c_userid { get; set; }
        public string c_username { get; set; } 
        public string c_email { get; set; } 
        public int c_age { get; set; }
        public int c_salary { get; set; } 
        public int c_hsalary { get; set; } 
        public int c_ecolst { get; set; } 
    }

    public class t_state
{
    public int c_ecolst{get; set;}
    public int c_hsalary{get; set;}
    public int c_salary{get; set;}
    public int c_totalday {get; set;}

    public int c_extrah{get; set;}
}

public class t_extra
    {
        public int c_userid {get; set;}
        public string c_username {get; set;}
        public int c_extrah{get; set;}
    }
}


