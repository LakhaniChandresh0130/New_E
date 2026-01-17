using System.Dynamic;
using Microsoft.AspNetCore.Identity;
using Npgsql;
using treatment_booking.Models;

namespace treatment_booking.Services
{

    public class logic
    {
        public string db_connection = "Server=cipg01;port=6432;Database=A_intern21;Username=postgres;Password=123456";

        public bool getuser(String email)
        {
            using var conn = new NpgsqlConnection(db_connection);
            conn.Open();
            string query = "SELECT count(*) FROM t_b_user WHERE c_email=@c_email";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("c_email", email);
            int count = Convert.ToInt32(cmd.ExecuteScalar());
            if (count > 0)
            {
                conn.Close();
                return true;
            }
            else
            {
                conn.Close();
                return false;
            }
        }

        public t_user Login(vm_login user)
        {
            t_user loggedInUser = null;
            using var conn = new NpgsqlConnection(db_connection);
            conn.Open();
            string query = "SELECT * FROM t_b_user WHERE c_email=@c_email AND c_password=@c_password";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("c_email", user.c_email);
            cmd.Parameters.AddWithValue("c_password", user.c_password);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                loggedInUser = new t_user
                {
                    c_userid = Convert.ToInt32(reader["c_userid"]),
                    c_username = Convert.ToString(reader["c_username"]),
                    c_email = Convert.ToString(reader["c_email"]),
                    c_password = Convert.ToString(reader["c_password"]),
                    c_state = Convert.ToString(reader["c_state"]),
                    c_city = Convert.ToString(reader["c_city"]),
                    c_image = Convert.ToString(reader["c_image"]),
                    c_dob = Convert.ToString(reader["c_dob"])
                };

            }
            conn.Close();
            return loggedInUser;
        }

        public bool Register(t_user user)
        {
            using var conn = new NpgsqlConnection(db_connection);
            conn.Open();
            string query = "INSERT INTO t_b_user (c_username,c_email,c_password,c_state,c_city,c_image,c_dob) VALUES (@c_username,@c_email,@c_password,@c_state,@c_city,@c_image,@c_dob)";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("c_username", user.c_username);
            cmd.Parameters.AddWithValue("c_email", user.c_email);
            cmd.Parameters.AddWithValue("c_password", user.c_password);
            cmd.Parameters.AddWithValue("c_state", user.c_state);
            cmd.Parameters.AddWithValue("c_city", user.c_city);
            cmd.Parameters.AddWithValue("c_image", user.c_image ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("c_dob", user.c_dob);
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result > 0;
        }

        public List<t_treatment> GetTreatments()
        {
            var treatment = new List<t_treatment>();
            using var conn = new NpgsqlConnection(db_connection);
            conn.Open();
            string queary = "SELECT * FROM t_treatment";
            using var cmd = new NpgsqlCommand(queary, conn);
            var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                t_treatment treat = new t_treatment
                {
                    c_treatmentid = Convert.ToInt32(reader["c_treatmentid"]),
                    c_departmentname = Convert.ToString(reader["c_departmentname"]),
                    c_treatmentname = Convert.ToString(reader["c_treatmentname"]),
                    c_chargeperday = Convert.ToInt32(reader["c_chargeperday"]),
                    c_mindays = Convert.ToInt32(reader["c_mindays"]),
                    c_maxdays = Convert.ToInt32(reader["c_maxdays"]),
                    c_status = Convert.ToString(reader["c_status"])
                };
                treatment.Add(treat);
            }
            conn.Close();

            return treatment;
        }

        public bool Addtreatment(t_treatment t)
        {
            using var conn = new NpgsqlConnection(db_connection);
            conn.Open();
            string queary = @"insert into 
  t_treatment (
    c_departmentname, 
    c_treatmentname, 
    c_chargeperday, 
    c_mindays, 
    c_maxdays, 
    c_status
  )
values
  (
    @c_departmentname, 
    @c_treatmentname, 
    @c_chargeperday, 
    @c_mindays, 
    @c_maxdays, 
    @c_status
  );";

            using var cmd = new NpgsqlCommand(queary, conn);

            cmd.Parameters.AddWithValue("@c_departmentname", t.c_departmentname);
            cmd.Parameters.AddWithValue("@c_treatmentname", t.c_treatmentname);
            cmd.Parameters.AddWithValue("@c_chargeperday", t.c_chargeperday);
            cmd.Parameters.AddWithValue("@c_mindays", t.c_mindays);
            cmd.Parameters.AddWithValue("@c_maxdays", t.c_maxdays);
            cmd.Parameters.AddWithValue("@c_status", t.c_status);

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

        public bool Edittreatment(t_treatment t)
        {
            using var conn = new NpgsqlConnection(db_connection);
            conn.Open();
            string queary = @"update 
    t_treatment 
  set 
    c_departmentname = @c_departmentname,
    c_treatmentname = @c_treatmentname,
    c_chargeperday = @c_chargeperday,
    c_mindays = @c_mindays,
    c_maxdays = @c_maxdays,
    c_status = @c_status
  where 
    c_treatmentid = @c_treatmentid;";

            using var cmd = new NpgsqlCommand(queary, conn);
            cmd.Parameters.AddWithValue("@c_treatmentid", t.c_treatmentid);
            cmd.Parameters.AddWithValue("@c_departmentname", t.c_departmentname);
            cmd.Parameters.AddWithValue("@c_treatmentname", t.c_treatmentname);
            cmd.Parameters.AddWithValue("@c_chargeperday", t.c_chargeperday);
            cmd.Parameters.AddWithValue("@c_mindays", t.c_mindays);
            cmd.Parameters.AddWithValue("@c_maxdays", t.c_maxdays);
            cmd.Parameters.AddWithValue("@c_status", t.c_status);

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

        public bool Deletetreatment(int c_treatmentid)
        {
            using var conn = new NpgsqlConnection(db_connection);
            conn.Open();
            string queary = @"delete from 
      t_treatment 
    where 
      c_treatmentid = @c_treatmentid;";

            using var cmd = new NpgsqlCommand(queary, conn);
            cmd.Parameters.AddWithValue("@c_treatmentid", c_treatmentid);
            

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


    public List<t_treatment_booking> Getbooking()
        {
            var treatment = new List<t_treatment_booking>();
            using var conn = new NpgsqlConnection(db_connection);
            conn.Open();
            string queary = "SELECT * FROM t_t_book";
            using var cmd = new NpgsqlCommand(queary, conn);
            var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                t_treatment_booking treat = new t_treatment_booking
                {
                    c_bookingid = Convert.ToInt32(reader["c_bookingid"]),
                    c_username = Convert.ToString(reader["c_username"]),
                    c_treatmentname = Convert.ToString(reader["c_treatmentname"]),
                    c_mindays = Convert.ToInt32(reader["c_mindays"]),
                    c_chargeperday = Convert.ToInt32(reader["c_chargeperday"]),
                    
                    c_totalamount = Convert.ToInt32(reader["c_totalamount"]),
                    c_bookingdate=Convert.ToString(reader["c_bookingdate"]),
                    c_status = Convert.ToString(reader["c_status"])
                };
                treatment.Add(treat);
            }
            conn.Close();

            return treatment;
        }

        public bool Addbooking(t_treatment_booking t)
        {
            using var conn = new NpgsqlConnection(db_connection);
            conn.Open();
            string queary = @"insert into 
  t_t_book (
    c_username, 
    c_treatmentname, 
    c_mindays, 
    c_chargeperday,
    c_totalamount, 
    c_bookingdate,
    c_status
  )
values
  (
    @c_username, 
    @c_treatmentname, 
    @c_mindays, 
    @c_chargeperday,
    @c_totalamount, 
    @c_bookingdate, 
    @c_status
  );";

            using var cmd = new NpgsqlCommand(queary, conn);

            cmd.Parameters.AddWithValue("@c_username", t.c_username);
            cmd.Parameters.AddWithValue("@c_treatmentname", t.c_treatmentname);
            cmd.Parameters.AddWithValue("@c_chargeperday", t.c_chargeperday);
            cmd.Parameters.AddWithValue("@c_mindays", t.c_mindays);
            cmd.Parameters.AddWithValue("@c_totalamount", t.c_totalamount);
            cmd.Parameters.AddWithValue("@c_bookingdate", t.c_bookingdate);
            cmd.Parameters.AddWithValue("@c_status", t.c_status);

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

        public bool Editbooking(t_treatment_booking t)
        {
            using var conn = new NpgsqlConnection(db_connection);
            conn.Open();
            string queary = @"update 
    t_t_book
  set 
    c_username = @c_username,
    c_treatmentname = @c_treatmentname,
    c_mindays = @c_mindays,
    c_chargeperday = @c_chargeperday,
    c_totalamount = @c_totalamount,
    c_bookingdate =@c_bookingdate,
    c_status = @c_status
  where 
    c_bookingid = @c_bookingid;";

            using var cmd = new NpgsqlCommand(queary, conn);
            cmd.Parameters.AddWithValue("@c_bookingid", t.c_bookingid);
            cmd.Parameters.AddWithValue("@c_username", t.c_username);
            cmd.Parameters.AddWithValue("@c_treatmentname", t.c_treatmentname);
            cmd.Parameters.AddWithValue("@c_chargeperday", t.c_chargeperday);
            cmd.Parameters.AddWithValue("@c_mindays", t.c_mindays);
            cmd.Parameters.AddWithValue("@c_totalamount", t.c_totalamount);
            cmd.Parameters.AddWithValue("@c_bookingdate", t.c_bookingdate);
            cmd.Parameters.AddWithValue("@c_status", t.c_status);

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

        public bool Deletebooking(int c_bookingid)
        {
            using var conn = new NpgsqlConnection(db_connection);
            conn.Open();
            string queary = @"delete from 
      t_t_book 
    where 
      c_bookingid = @c_bookingid;";

            using var cmd = new NpgsqlCommand(queary, conn);
            cmd.Parameters.AddWithValue("@c_bookingid", c_bookingid);
            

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

    }
}