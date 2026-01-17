using Npgsql;
using Employee_leave.Models;
namespace Employee_leave.Services;


public class logic
{
    public string db_conn="Server=cipg01;port=6432;Database=A_intern21;Username=postgres;Password=123456";

    public bool getuser(string c_email)
    {
        using var conn=new NpgsqlConnection(db_conn);
        conn.Open();
        string queary="select count(*) from t_b_user where c_email=@c_email";
        using var cmd=new NpgsqlCommand(queary,conn);
        cmd.Parameters.AddWithValue("@c_email",c_email);
        var result=Convert.ToInt32(cmd.ExecuteScalar());
        conn.Close();
        if (result > 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public t_user login(vm_login user)
    {
        t_user u=null;
        using var conn = new NpgsqlConnection(db_conn);
        conn.Open();
        string queary="Select * from t_b_user where c_email=@c_email AND c_password=@c_password;";
        using var cmd = new NpgsqlCommand(queary,conn);
        cmd.Parameters.AddWithValue("@c_email",user.c_email);
        cmd.Parameters.AddWithValue("@c_password",user.c_password);
        var reader=cmd.ExecuteReader();
        if (reader.Read())
        {
            u=new t_user
            {
                c_email=Convert.ToString(reader["c_email"]),
                c_username=Convert.ToString(reader["c_username"])
            };
        }
        conn.Close();
        return u;
    }

    public bool register(t_user user)
    {
        using var conn = new NpgsqlConnection(db_conn);
        conn.Open();
        string queary=@"insert into 
          t_b_user (
            c_username, 
            c_email, 
            c_password, 
            c_state, 
            c_city, 
            c_image, 
            c_dob
          )
        values
          ( 
            @c_username, 
            @c_email, 
            @c_password, 
            @c_state, 
            @c_city, 
            @c_image, 
            @c_dob
          );";
          using var cmd=new NpgsqlCommand(queary,conn);
          cmd.Parameters.AddWithValue("@c_username",user.c_username);
          cmd.Parameters.AddWithValue("@c_email",user.c_email);
          cmd.Parameters.AddWithValue("@c_password",user.c_password);
          cmd.Parameters.AddWithValue("@c_state",user.c_state);
          cmd.Parameters.AddWithValue("@c_city",user.c_city);
          cmd.Parameters.AddWithValue("@c_image",user.c_image);
          cmd.Parameters.AddWithValue("@c_dob",user.c_dob);
          var result = cmd.ExecuteNonQuery();
          conn.Close();
        if (result > 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public  bool Addleave(t_leave leave)
    {
        using var conn=new NpgsqlConnection(db_conn);
        conn.Open();
        string queary=@"insert into 
  t_leave ( 
    c_username, 
    c_fdate, 
    c_tdate, 
    c_totalday, 
    c_rleave
  )
values
  (
    @c_username, 
    @c_fdate, 
    @c_tdate, 
    @c_totalday, 
    @c_rleave
  );";
  using var cmd=new NpgsqlCommand(queary,conn);
  cmd.Parameters.AddWithValue("@c_username",leave.c_username);
  cmd.Parameters.AddWithValue("@c_fdate",leave.c_fdate);
  cmd.Parameters.AddWithValue("@c_tdate",leave.c_tdate);
  cmd.Parameters.AddWithValue("@c_totalday",leave.c_totalday);
  cmd.Parameters.AddWithValue("@c_rleave",leave.c_rleave);
    var result=cmd.ExecuteNonQuery();
    conn.Close();
        if (result > 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public List<t_leave> Getleave()
    {
        List<t_leave>list=new List<t_leave>();
        using var conn = new NpgsqlConnection(db_conn);
        conn.Open();
        string queary="select * from t_leave;";
        using var cmd=new NpgsqlCommand(queary,conn);
        var reader=cmd.ExecuteReader();
        while (reader.Read())
        {
            var l =new t_leave
            {
                c_lid=Convert.ToInt32(reader["c_lid"]),
                c_username=Convert.ToString(reader["c_username"]),
                c_fdate=Convert.ToString(reader["c_fdate"]),
                c_tdate=Convert.ToString(reader["c_tdate"]),
                c_totalday=Convert.ToInt32(reader["c_totalday"]),
                c_rleave=Convert.ToString(reader["c_rleave"])
            };
            list.Add(l);
        }
        conn.Close();
        return list;
    }

    public bool Addemploy(t_employ e)
    {
        using var conn =new NpgsqlConnection(db_conn);
        conn.Open();
        string queary=@" insert into 
      t_employ (
        c_username, 
        c_email, 
        c_age, 
        c_salary, 
        c_hsalary, 
        c_ecolst
      )
    values
      (
        @c_username, 
        @c_email, 
        @c_age, 
        @c_salary, 
        @c_hsalary, 
        @c_ecolst
      );";
    using var cmd= new NpgsqlCommand(queary,conn);
    cmd.Parameters.AddWithValue("@c_username",e.c_username);
    cmd.Parameters.AddWithValue("@c_email",e.c_email);
    cmd.Parameters.AddWithValue("@c_age",e.c_age);
    cmd.Parameters.AddWithValue("@c_salary",e.c_salary);
    cmd.Parameters.AddWithValue("@c_hsalary",e.c_hsalary);
    cmd.Parameters.AddWithValue("@c_ecolst",e.c_ecolst);
    var result=cmd.ExecuteNonQuery();
    conn.Close();
        if (result > 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public List<t_employ> Getemploye()
    {
        List<t_employ>list=new List<t_employ>();
        using var conn = new NpgsqlConnection(db_conn);
        conn.Open();
        string queary="select * from t_employ;";
        using var cmd=new NpgsqlCommand(queary,conn);
        var reader=cmd.ExecuteReader();
        while (reader.Read())
        {
            var l =new t_employ
            {
                c_userid=Convert.ToInt32(reader["c_userid"]),
                c_username=Convert.ToString(reader["c_username"]),
                c_email=Convert.ToString(reader["c_email"]),
                c_age=Convert.ToInt32(reader["c_age"]),
                c_salary=Convert.ToInt32(reader["c_salary"]),
                c_hsalary=Convert.ToInt32(reader["c_hsalary"]),
                c_ecolst=Convert.ToInt32(reader["c_ecolst"])

            };
            list.Add(l);
        }
        conn.Close();
        return list;
    }

    public bool Updatemploy(t_employ e)
    {
        using var conn =new NpgsqlConnection(db_conn);
        conn.Open();
        string queary=@" update 
        t_employ 
      set 
        c_username = @c_username,
        c_email = @c_email,
        c_age = @c_age,
        c_salary = @c_salary,
        c_hsalary = @c_hsalary,
        c_ecolst = @c_ecolst
      where 
        c_userid = @c_userid;";
    using var cmd= new NpgsqlCommand(queary,conn);
    cmd.Parameters.AddWithValue("@c_userid",e.c_userid);
    cmd.Parameters.AddWithValue("@c_username",e.c_username);
    cmd.Parameters.AddWithValue("@c_email",e.c_email);
    cmd.Parameters.AddWithValue("@c_age",e.c_age);
    cmd.Parameters.AddWithValue("@c_salary",e.c_salary);
    cmd.Parameters.AddWithValue("@c_hsalary",e.c_hsalary);
    cmd.Parameters.AddWithValue("@c_ecolst",e.c_ecolst);
    var result=cmd.ExecuteNonQuery();
    conn.Close();
        if (result > 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public bool Deleteemploy(int c_userid)
    {
        using var conn =new NpgsqlConnection(db_conn);
        conn.Open();
        string queary=@"delete from 
          t_employ 
        where 
          c_userid = @c_userid;";
    using var cmd= new NpgsqlCommand(queary,conn);
    cmd.Parameters.AddWithValue("@c_userid",c_userid);
    var result=cmd.ExecuteNonQuery();
    conn.Close();
        if (result > 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public t_state getstate(string c_username)
    {
        t_state list=null;
        using var conn=new NpgsqlConnection(db_conn);
        string queary=@"SELECT e.c_ecolst,e.c_hsalary,e.c_salary,l.c_totalday,w.c_extrah from t_leave l JOIN t_employ e ON l.c_username=e.c_username LEFT JOIN t_ework w  ON e.c_username=w.c_username WHERE  l.c_username=@c_username ;";
        conn.Open();
        using var cmd= new NpgsqlCommand(queary,conn);
        cmd.Parameters.AddWithValue("@c_username",c_username);
        var reader=cmd.ExecuteReader();
        if (reader.Read())
        {
            list=new t_state
            {
                c_ecolst=Convert.ToInt32(reader["c_ecolst"]),
                c_hsalary=Convert.ToInt32(reader["c_hsalary"]),
                c_salary = Convert.ToInt32(reader["c_salary"]),
                c_totalday=Convert.ToInt32(reader["c_totalday"]),
                c_extrah=Convert.ToInt32(reader["c_extrah"])
            };
        }
        conn.Close();
        return list;
    }

    public bool Addextrawork(t_extra e)
    {
        using var conn =new NpgsqlConnection(db_conn);
        conn.Open();
        string queary=@" insert into 
  t_ework ( 
    c_username, 
    c_extrah
  )
values
  (
    @c_username, 
    @c_extrah
  );";
    using var cmd= new NpgsqlCommand(queary,conn);
    cmd.Parameters.AddWithValue("@c_username",e.c_username);
    cmd.Parameters.AddWithValue("@c_extrah",e.c_extrah);
    var result=cmd.ExecuteNonQuery();
    conn.Close();
        if (result > 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

}