using System.Security.Cryptography.X509Certificates;
using book_item.Models;
using Microsoft.VisualBasic;
using Npgsql;
namespace  book_item.services
{
    public class logic
    {
        public String db_connection="Server=cipg01;port=6432;Database=A_intern21;Username=postgres;Password=123456";

        public bool getuser(string c_email)
        {
            using var conn =new NpgsqlConnection(db_connection);
            conn.Open();
            string queary="Select count(*) from t_b_user where c_email=@c_email;";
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
            using var conn =new NpgsqlConnection(db_connection);
            conn.Open();
            string queary="Select * from t_b_user where c_email=@c_email AND c_password=@c_password;";
            using var cmd=new NpgsqlCommand(queary,conn);
            cmd.Parameters.AddWithValue("@c_email",user.c_email);
            cmd.Parameters.AddWithValue("@c_password",user.c_password);
            var reader=cmd.ExecuteReader();
            if (reader.Read())
            {
                u=new t_user
                {
                    c_userid=Convert.ToInt32(reader["c_userid"]),
                    c_username=Convert.ToString(reader["c_username"]),
                    c_email=Convert.ToString(reader["c_email"])
                
                };
            }
            conn.Close();
            
            return u;
            
        }

        public bool register(t_user user)
        {
            using var conn = new NpgsqlConnection(db_connection);
            string query = "insert into t_b_user(c_username,c_email,c_password,c_state,c_city,c_image,c_dob) values(@c_username,@c_email,@c_password,@c_state,@c_city,@c_image,@c_dob)";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("c_username", user.c_username);
            cmd.Parameters.AddWithValue("c_email", user.c_email);
            cmd.Parameters.AddWithValue("c_password", user.c_password);
            cmd.Parameters.AddWithValue("c_state", user.c_state);
            cmd.Parameters.AddWithValue("c_city", user.c_city);
            cmd.Parameters.AddWithValue("c_image", user.c_image);
            cmd.Parameters.AddWithValue("c_dob", user.c_dob);
            conn.Open();
            int rowsAffected = cmd.ExecuteNonQuery();
            conn.Close();
            if (rowsAffected > 0)
            {
                return true;
            } 
            return false;
            
        }
        public List<t_item> getitem()
        {
            List<t_item> item=new List<t_item>();
            using var conn=new NpgsqlConnection(db_connection);
            conn.Open();
            string queary="select * from t_t_item";
            using var cmd=new NpgsqlCommand(queary,conn);
            var reader=cmd.ExecuteReader();
            while (reader.Read())
            {
                var i=new t_item
                {
                    c_itemid=Convert.ToInt32(reader["c_itemid"]),
                    c_name=Convert.ToString(reader["c_name"]),
                    c_category=Convert.ToString(reader["c_category"]),
                    c_image=Convert.ToString(reader["c_image"]),
                    c_cost=Convert.ToInt32(reader["c_cost"]),
                    c_stock=Convert.ToInt32(reader["c_stock"]),
                    c_astock=Convert.ToInt32(reader["C_astock"])
                };
                item.Add(i);
            }
            conn.Close();
            return item;
        }
        public bool Additem(t_item item)
        {
            using var conn =new NpgsqlConnection(db_connection);
            conn.Open();
            string queary=@"insert into 
  t_t_item (
    c_name, 
    c_category, 
    c_image, 
    c_cost, 
    c_stock, 
    c_astock
  )
values
  (
    @c_name, 
    @c_category, 
    @c_image, 
    @c_cost, 
    @c_stock, 
    @c_astock
  );";
            using var cmd=new NpgsqlCommand(queary,conn);
            cmd.Parameters.AddWithValue("@c_name",item.c_name);
            cmd.Parameters.AddWithValue("@c_category",item.c_category);
            cmd.Parameters.AddWithValue("@c_image",item.c_image);
            cmd.Parameters.AddWithValue("@c_cost",item.c_cost);
            cmd.Parameters.AddWithValue("@c_stock",item.c_stock);
            cmd.Parameters.AddWithValue("@c_astock",item.c_astock);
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

        public bool Updateitem(t_item item)
        {
            using var conn =new NpgsqlConnection(db_connection);
            conn.Open();
            string queary=@"update 
    t_t_item 
  set 
    c_name = @c_name,
    c_category = @c_category,
    c_image = @c_image,
    c_cost = @c_cost,
    c_stock = @c_stock,
    c_astock = @c_astock
  where 
    c_itemid = @c_itemid;";
            using var cmd=new NpgsqlCommand(queary,conn);
            cmd.Parameters.AddWithValue("@c_itemid",item.c_itemid);
            cmd.Parameters.AddWithValue("@c_name",item.c_name);
            cmd.Parameters.AddWithValue("@c_category",item.c_category);
            cmd.Parameters.AddWithValue("@c_image",item.c_image);
            cmd.Parameters.AddWithValue("@c_cost",item.c_cost);
            cmd.Parameters.AddWithValue("@c_stock",item.c_stock);
            cmd.Parameters.AddWithValue("@c_astock",item.c_astock);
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

        public bool Deleteitem(int c_itemid)
        {
            using var conn =new NpgsqlConnection(db_connection);
            conn.Open();
            string queary=@" delete from 
      t_t_item 
    where 
      c_itemid = @c_itemid;";
            using var cmd=new NpgsqlCommand(queary,conn);
            cmd.Parameters.AddWithValue("@c_itemid",c_itemid);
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

        public bool Updateitems(t_item item)
        {
            using var conn =new NpgsqlConnection(db_connection);
            conn.Open();
            string queary=@"update 
    t_t_item 
  set 
    c_astock = @c_astock
  where 
    c_name = @c_name;";
            using var cmd=new NpgsqlCommand(queary,conn);
            
            cmd.Parameters.AddWithValue("@c_name",item.c_name);
            cmd.Parameters.AddWithValue("@c_astock",item.c_astock);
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
        public bool Addperchase(t_perchase p)
        {
            using var conn =new NpgsqlConnection(db_connection);
            conn.Open();
            string queary=@"insert into 
        t_perchase ( 
          c_name, 
          c_category, 
          c_image, 
          c_quantity, 
          c_totalcost
        )
      values
        (
          @c_name, 
          @c_category, 
          @c_image, 
          @c_quantity, 
          @c_totalcost
        );";
            using var cmd=new NpgsqlCommand(queary,conn);
            cmd.Parameters.AddWithValue("@c_name",p.c_name);
            cmd.Parameters.AddWithValue("@c_category",p.c_category);
            cmd.Parameters.AddWithValue("@c_image",p.c_image);
            cmd.Parameters.AddWithValue("@c_quantity",p.c_quantity);
            cmd.Parameters.AddWithValue("@c_totalcost",p.c_totalcost);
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

        public List<t_perchase> Getperchase()
        {
            List<t_perchase> item=new List<t_perchase>();
            using var conn=new NpgsqlConnection(db_connection);
            conn.Open();
            string queary="select * from t_perchase";
            using var cmd=new NpgsqlCommand(queary,conn);
            var reader=cmd.ExecuteReader();
            while (reader.Read())
            {
                var i=new t_perchase
                {
                    c_pid=Convert.ToInt32(reader["c_pid"]),
                    c_name=Convert.ToString(reader["c_name"]),
                    c_category=Convert.ToString(reader["c_category"]),
                    c_image=Convert.ToString(reader["c_image"]),
                    c_quantity=Convert.ToInt32(reader["c_quantity"]),
                    c_totalcost=Convert.ToInt32(reader["c_totalcost"])
                };
                item.Add(i);
            }
            conn.Close();
            return item;
        }
    }

}