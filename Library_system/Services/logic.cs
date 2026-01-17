using Library_system.Models;
using Npgsql;

namespace Library_system.services;
public class logic
{
    public string db_conn="Server=cipg01;port=6432;Database=A_intern21;Username=postgres;Password=123456";


    public bool getuser(string c_email)
    {
        using var conn= new NpgsqlConnection(db_conn);
        string queary=@"select count(*) from t_b_user where c_email = @c_email";
        conn.Open();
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

    public t_user getuserprofile(string c_email)
    {
        t_user list =null;
        using var conn= new NpgsqlConnection(db_conn);
        string queary=@"select * from t_b_user where c_email = @c_email";
        conn.Open();
        using var cmd=new NpgsqlCommand(queary,conn);
        cmd.Parameters.AddWithValue("@c_email",c_email);
        var reader=cmd.ExecuteReader();
        if (reader.Read())
        {
            list=new t_user
            {
                c_username=Convert.ToString(reader["c_username"]),
                c_email=Convert.ToString(reader["c_email"]),
                c_state=Convert.ToString(reader["c_state"]),
                c_city=Convert.ToString(reader["c_city"]),
                c_dob=Convert.ToString(reader["c_dob"]),
                c_image=Convert.ToString(reader["c_image"]),
                c_userid=Convert.ToInt32(reader["c_userid"])
            };
        }
        conn.Close();
        return list;
    }

    public bool updateprofile(t_user user)
    {
        using var conn=new NpgsqlConnection(db_conn);
        conn.Open();
        string queary =@"update 
  t_b_user 
set 
  c_username = @c_username,
  c_email = @c_email,
  c_state = @c_state,
  c_city = @c_city,
  c_image = @c_image,
  c_dob = @c_dob
where 
  c_email = @c_email;";
          using var cmd=new NpgsqlCommand(queary,conn);
        //   cmd.Parameters.AddWithValue("@c_userid",user.c_userid);
          cmd.Parameters.AddWithValue("@c_username",user.c_username);
          cmd.Parameters.AddWithValue("@c_email",user.c_email);
          cmd.Parameters.AddWithValue("@c_state",user.c_state);
          cmd.Parameters.AddWithValue("@c_city",user.c_city);
          cmd.Parameters.AddWithValue("@c_image",user.c_image);
          cmd.Parameters.AddWithValue("@c_dob",user.c_dob);
          var result=cmd.ExecuteNonQuery();
          conn.Close();
          if(result>0)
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
        t_user list=null;
        using var conn= new NpgsqlConnection(db_conn);
        string queary=@"select * from t_b_user where c_email = @c_email AND c_password=@c_password";
        conn.Open();
        using var cmd=new NpgsqlCommand(queary,conn);
        cmd.Parameters.AddWithValue("@c_email",user.c_email);
        cmd.Parameters.AddWithValue("@c_password",user.c_password);
        var reader=cmd.ExecuteReader();
        if (reader.Read())
        {
            list=new t_user
            {
                c_username=Convert.ToString(reader["c_username"]),
                c_email=Convert.ToString(reader["c_email"]),
                c_state=Convert.ToString(reader["c_state"]),
                c_city=Convert.ToString(reader["c_city"]),
                c_dob=Convert.ToString(reader["c_dob"]),
                c_image=Convert.ToString(reader["c_image"]),
                c_userid=Convert.ToInt32(reader["c_userid"])
            };
        }
        conn.Close();
        
        return list;
    }

    public bool register(t_user user)
    {
        using var conn=new NpgsqlConnection(db_conn);
        conn.Open();
        string queary =@"insert into 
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
          var result=cmd.ExecuteNonQuery();
          conn.Close();
          if(result>0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public List<t_doctor> getdoctor()
    {   var list = new List<t_doctor>();
        using var conn=new NpgsqlConnection(db_conn);
        string queary=@"select * from t_doctor;";
        conn.Open();
        using var cmd=new NpgsqlCommand(queary,conn);
        var reader=cmd.ExecuteReader();
        while (reader.Read())
        {
            t_doctor d=new t_doctor
            {
                c_did=Convert.ToInt32(reader["c_did"]),
                c_name=Convert.ToString(reader["c_name"]),
                c_department=Convert.ToString(reader["c_department"]),
                c_cfee=Convert.ToInt32(reader["c_cfee"]),
                c_days=Convert.ToString(reader["c_days"]),
                c_ftimeslot=Convert.ToString(reader["c_ftimeslot"]),
                c_ttimeslot=Convert.ToString(reader["c_ttimeslot"])
            };
            list.Add(d);
        }
        conn.Close();
        return list;

    }
    public bool adddoctor(t_doctor d)
    {
        using var conn=new NpgsqlConnection(db_conn);
        conn.Open();
        string queary=@"insert into 
          t_doctor (
            c_name, 
            c_department, 
            c_cfee, 
            c_days, 
            c_ftimeslot,
            c_ttimeslot
          )
        values
          (
            @c_name, 
            @c_department, 
            @c_cfee, 
            @c_days, 
            @c_ftimeslot,
            @c_ttimeslot
          );";
          using var cmd=new NpgsqlCommand(queary,conn);
          cmd.Parameters.AddWithValue("@c_name",d.c_name);
          cmd.Parameters.AddWithValue("@c_department",d.c_department);
          cmd.Parameters.AddWithValue("@c_cfee",d.c_cfee);
          cmd.Parameters.AddWithValue("@c_days",d.c_days);
          cmd.Parameters.AddWithValue("@c_ftimeslot",d.c_ftimeslot);
          cmd.Parameters.AddWithValue("@c_ttimeslot",d.c_ttimeslot);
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
    public bool updatedoctor(t_doctor d)
    {
        using var conn=new NpgsqlConnection(db_conn);
        conn.Open();
        string queary=@"update 
            t_doctor 
          set 
            c_name = @c_name,
            c_department = @c_department,
            c_cfee = @c_cfee,
            c_days = @c_days,
            c_ftimeslot = @c_ftimeslot,
            c_ttimeslot = @c_ttimeslot
          where 
            c_did = @c_did;";
          using var cmd=new NpgsqlCommand(queary,conn);
          cmd.Parameters.AddWithValue("@c_did",d.c_did);
          cmd.Parameters.AddWithValue("@c_name",d.c_name);
          cmd.Parameters.AddWithValue("@c_department",d.c_department);
          cmd.Parameters.AddWithValue("@c_cfee",d.c_cfee);
          cmd.Parameters.AddWithValue("@c_days",d.c_days);
          cmd.Parameters.AddWithValue("@c_ftimeslot",d.c_ftimeslot);
          cmd.Parameters.AddWithValue("@c_ttimeslot",d.c_ttimeslot);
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
    public bool deletedoctor(int c_did)
    {
        using var conn=new NpgsqlConnection(db_conn);
        conn.Open();
        string queary=@"delete from 
              t_doctor 
            where 
              c_did = @c_did;";
          using var cmd=new NpgsqlCommand(queary,conn);
          cmd.Parameters.AddWithValue("@c_did",c_did);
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

public List<t_book> getbook()
    {
        var list=new List<t_book>() ;
        using var conn=new NpgsqlConnection(db_conn);
        conn.Open();
        string queary=@" SELECT c_bid,c_name,c_dname,c_days,c_ftimeslot,c_ttimeslot FROM t_dbook;";
        using var cmd=new NpgsqlCommand(queary,conn);
        var reader=cmd.ExecuteReader();
        while (reader.Read())
        {
            t_book l = new t_book
            {
                c_bid=Convert.ToInt32(reader["c_bid"]),
                c_name=Convert.ToString(reader["c_name"]),
                c_dname=Convert.ToString(reader["c_dname"]),
                c_days=Convert.ToString(reader["c_days"]),
                c_ftimeslot=Convert.ToString(reader["c_ftimeslot"]),
                c_ttimeslot=Convert.ToString(reader["c_ttimeslot"]),
            };
            list.Add(l);
        }
        conn.Close();
        return list;
    }
    public bool addbook(t_book b)
    {
        using var conn = new NpgsqlConnection(db_conn);
        conn.Open();
        string queary=@"insert into 
                  t_dbook ( 
                    c_name, 
                    c_dname, 
                    c_days, 
                    c_ftimeslot, 
                    c_ttimeslot
                  )
                values
                  (
                    @c_name, 
                    @c_dname, 
                    @c_days, 
                    @c_ftimeslot, 
                    @c_ttimeslot
                  );";
                using var cmd=new NpgsqlCommand(queary,conn);
                cmd.Parameters.AddWithValue("@c_name",b.c_name);
                cmd.Parameters.AddWithValue("@c_dname",b.c_dname);
                cmd.Parameters.AddWithValue("@c_days",b.c_days);
                cmd.Parameters.AddWithValue("@c_ftimeslot",b.c_ftimeslot);
                cmd.Parameters.AddWithValue("@c_ttimeslot",b.c_ttimeslot);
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

    public bool updatebook(t_book b)
    {
        using var conn = new NpgsqlConnection(db_conn);
        conn.Open();
        string queary=@"update 
                    t_dbook 
                  set 
                    c_name = @c_name,
                    c_dname = @c_dname,
                    c_days = @c_days,
                    c_ftimeslot = @c_ftimeslot,
                    c_ttimeslot = @c_ttimeslot
                  where 
                    c_bid = @c_bid;";
                using var cmd=new NpgsqlCommand(queary,conn);
                cmd.Parameters.AddWithValue("@c_bid",b.c_bid);
                cmd.Parameters.AddWithValue("@c_name",b.c_name);
                cmd.Parameters.AddWithValue("@c_dname",b.c_dname);
                cmd.Parameters.AddWithValue("@c_days",b.c_days);
                cmd.Parameters.AddWithValue("@c_ftimeslot",b.c_ftimeslot);
                cmd.Parameters.AddWithValue("@c_ttimeslot",b.c_ttimeslot);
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

    public  int havebook(string c_dname,string c_ftimeslot,string c_ttimeslot)
    {
        using var conn = new NpgsqlConnection(db_conn);
        conn.Open();
        string queary=@"SELECT COUNT(*)
FROM t_dbook
WHERE c_dname = @c_dname
AND (
       CAST(@c_ftimeslot AS time) < CAST(c_ttimeslot AS time)
   AND CAST(@c_ttimeslot AS time) > CAST(c_ftimeslot AS time)
);";
using var cmd=new NpgsqlCommand(queary,conn);
cmd.Parameters.AddWithValue("@c_dname",c_dname);
cmd.Parameters.AddWithValue("@c_ftimeslot",c_ftimeslot);
cmd.Parameters.AddWithValue("@c_ttimeslot",c_ttimeslot);
var result=Convert.ToInt32(cmd.ExecuteScalar());
conn.Close();
return result;

    }

    public  int havebookforupdate(int c_bid,string c_dname,string c_ftimeslot,string c_ttimeslot)
    {
        using var conn = new NpgsqlConnection(db_conn);
        conn.Open();
        string queary=@"SELECT COUNT(*)
FROM t_dbook
WHERE c_dname = @c_dname
AND c_bid <> @c_bid
AND (
       CAST(@c_ftimeslot AS time) < CAST(c_ttimeslot AS time)
   AND CAST(@c_ttimeslot AS time) > CAST(c_ftimeslot AS time)
);";
using var cmd=new NpgsqlCommand(queary,conn);
cmd.Parameters.AddWithValue("@c_bid",c_bid);
cmd.Parameters.AddWithValue("@c_dname",c_dname);
cmd.Parameters.AddWithValue("@c_ftimeslot",c_ftimeslot);
cmd.Parameters.AddWithValue("@c_ttimeslot",c_ttimeslot);
var result=Convert.ToInt32(cmd.ExecuteScalar());
conn.Close();
return result;

    }
}