using Npgsql;
using texbudy.Models;

namespace texbudy.Services;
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
        conn.Open();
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
          cmd.Parameters.AddWithValue("@c_username",user.c_dob);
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

    public bool Addtex(t_tex t)
    {
        using var conn=new NpgsqlConnection(db_conn);
        conn.Open();
        string queary=@"insert into 
    t_tex (
      c_username, 
      c_tranname, 
      c_type, 
      c_taxable, 
      c_amount
    )
  values
    (
      @c_username, 
      @c_tranname, 
      @c_type, 
      @c_taxable, 
      @c_amount
    );";
    using var cmd=new NpgsqlCommand(queary,conn);
    cmd.Parameters.AddWithValue("@c_username",t.c_username);
    cmd.Parameters.AddWithValue("@c_tranname",t.c_tranname);
    cmd.Parameters.AddWithValue("@c_type",t.c_type);
    cmd.Parameters.AddWithValue("@c_taxable",t.c_taxable);
    cmd.Parameters.AddWithValue("@c_amount",t.c_amount);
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

    public bool Updatetex(t_tex t)
    {
        using var conn=new NpgsqlConnection(db_conn);
        conn.Open();
        string queary=@"update 
      t_tex 
    set 
      c_username = @c_username,
      c_tranname = @c_tranname,
      c_type = @c_type,
      c_taxable = @c_taxable,
      c_amount = @c_amount
    where 
      c_tid = @c_tid;";
    using var cmd=new NpgsqlCommand(queary,conn);
    cmd.Parameters.AddWithValue("@c_username",t.c_username);
    cmd.Parameters.AddWithValue("@c_tranname",t.c_tranname);
    cmd.Parameters.AddWithValue("@c_type",t.c_type);
    cmd.Parameters.AddWithValue("@c_taxable",t.c_taxable);
    cmd.Parameters.AddWithValue("@c_amount",t.c_amount);
    cmd.Parameters.AddWithValue("@c_tid",t.c_tid);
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

    public bool Deletetex(int  c_tid)
    {
        using var conn=new NpgsqlConnection(db_conn);
        conn.Open();
        string queary=@"delete from 
        t_tex 
      where 
        c_tid = @c_tid;";
    using var cmd=new NpgsqlCommand(queary,conn);
    cmd.Parameters.AddWithValue("@c_tid",c_tid);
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

    public List<t_tex> Gettex()
    {
        List<t_tex> list=new List<t_tex>();
        using var conn=new NpgsqlConnection(db_conn);
        conn.Open();
        string queary=@"select * from t_tex";
        using var cmd=new NpgsqlCommand(queary,conn);
        var reader=cmd.ExecuteReader();
        while (reader.Read())
        {
            t_tex t=new t_tex
            {
                c_tid=Convert.ToInt32(reader["c_tid"]),
                c_username=Convert.ToString(reader["c_username"]),
                c_tranname=Convert.ToString(reader["c_tranname"]),
                c_type=Convert.ToString(reader["c_type"]),
                c_taxable=Convert.ToString(reader["c_taxable"]),
                c_amount=Convert.ToInt32(reader["c_amount"])
            };
            list.Add(t);
        }
        conn.Close();
        return list;
    }


    public float gettext(int ex)
    {
        float tex=0;
        if (ex <= 400000)
        {
            tex=0;
        }
        else if(ex <= 800000)
        {
            tex=tex+((ex-400000)*5)/100;
        }
        else if(ex <= 120000)
        {
            tex=tex+(((ex-400000)*5)/100)+(((ex-400000)*10)/100);
        }
        else if(ex <= 160000)
        {
            tex=tex+(((ex-400000)*5)/100)+(((ex-400000)*10)/100)+(((ex-400000)*15)/100);
        }
        else
        {
             tex=tex+(((ex-400000)*5)/100)+(((ex-400000)*10)/100)+(((ex-400000)*15)/100)+(((ex-400000)*30)/100);
        }
        return tex;
    }

    public t_texes gettexes(string c_username)
    {
        t_texes list=null;
        using var conn=new NpgsqlConnection(db_conn);
        conn.Open();
        string queary=@"SELECT c_username, SUM(c_amount) as c_amount
FROM t_tex
WHERE c_username = @c_username
  AND c_taxable = 'Yes'
GROUP BY c_username;";
        using var cmd=new NpgsqlCommand(queary,conn);
        cmd.Parameters.AddWithValue("@c_username",c_username);
        var reader=cmd.ExecuteReader();
        if (reader.Read())
        {
             list=new t_texes
             {
                 c_username=Convert.ToString(reader["c_username"]),
                 c_amount=Convert.ToInt32(gettext(Convert.ToInt32(reader["c_amount"])))
             };
        }
        conn.Close();
        return list;
    }
}