using Book_Tour.Models;
using Npgsql;
namespace Book_Tour.Services
{
    public class logic
    {
        public string db_connection = "Server=cipg01;port=6432;Database=A_intern21;Username=postgres;Password=123456";

        public bool getuser(string email)
        {
            using var conn= new NpgsqlConnection(db_connection);
            string query = "select count(*) from t_b_user where c_email=@c_email";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("c_email", email);
            conn.Open();
            int count = Convert.ToInt32(cmd.ExecuteScalar());
            conn.Close();
            if (count > 0)
            {
                return true;
            }
            return false;
        }

        public bool Register(t_user user)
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

        public t_user Login(vm_login login)
        {
            using var conn = new NpgsqlConnection(db_connection);
            string query = "select * from t_b_user where c_email=@c_email and c_password=@c_password";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("c_email", login.c_email);
            cmd.Parameters.AddWithValue("c_password", login.c_password);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            t_user user = null;
            if (reader.Read())
            {
                user = new t_user
                {
                    c_userid = reader.GetInt32(0),
                    c_username = reader.GetString(1),
                    c_email = reader.GetString(2),
                    c_password = reader.GetString(3),
                    c_state = reader.GetString(4),
                    c_city = reader.GetString(5),
                    c_image = reader.IsDBNull(6) ? null : reader.GetString(6),
                    c_dob = reader.GetString(7)
                };
            }
            conn.Close();
            return user;
        }

        public List<t_bus> getalltrip()
        {
            List<t_bus> buslist = new List<t_bus>();
            using var conn = new NpgsqlConnection(db_connection);
            string query = "select * from t_bus";
            using var cmd = new NpgsqlCommand(query, conn);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                t_bus bus = new t_bus
                {
                    c_id = Convert.ToInt32(reader["c_id"]),
                    c_trip = reader["c_trip"].ToString(),
                    c_seat = Convert.ToInt32(reader["c_seat"]),
                    c_price = Convert.ToInt32(reader["c_price"]),
                    c_date = reader["c_date"].ToString()
                };
                buslist.Add(bus);
            }
            conn.Close();
            return buslist;
        }

        public bool addtrip(t_bus bus)
        {
            using var conn = new NpgsqlConnection(db_connection);
            string query = "insert into t_bus(c_trip,c_seat,c_price,c_date) values(@c_trip,@c_seat,@c_price,@c_date)";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("c_trip", bus.c_trip);
            cmd.Parameters.AddWithValue("c_seat", bus.c_seat);
            cmd.Parameters.AddWithValue("c_price", bus.c_price);
            cmd.Parameters.AddWithValue("c_date", bus.c_date);
            conn.Open();
            int rowsAffected = cmd.ExecuteNonQuery();
            conn.Close();
            if (rowsAffected > 0)
            {
                return true;
            }
            return false;
        }

        public bool deletetrip(int id)
        {
            using var conn = new NpgsqlConnection(db_connection);
            string query = "delete from t_bus where c_id=@c_id";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("c_id", id);
            conn.Open();
            int rowsAffected = cmd.ExecuteNonQuery();
            conn.Close();
            if (rowsAffected > 0)
            {
                return true;
            }
            return false;
        }

        public bool updatetrip(t_bus bus)
        {
            using var conn = new NpgsqlConnection(db_connection);
            string query = "update t_bus set c_trip=@c_trip,c_seat=@c_seat,c_price=@c_price,c_date=@c_date where c_id=@c_id";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("c_trip", bus.c_trip);
            cmd.Parameters.AddWithValue("c_seat", bus.c_seat);
            cmd.Parameters.AddWithValue("c_price", bus.c_price);
            cmd.Parameters.AddWithValue("c_date", bus.c_date);
            cmd.Parameters.AddWithValue("c_id", bus.c_id);
            conn.Open();
            int rowsAffected = cmd.ExecuteNonQuery();
            conn.Close();
            if (rowsAffected > 0)
            {
                return true;
            }
            return false;
        }

        public bool addexpense(t_expense expense)
        {
            using var conn = new NpgsqlConnection(db_connection);
            string query = "insert into t_expense(c_id,c_expense,c_amount) values(@c_id,@c_expense,@c_amount)";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("c_id", expense.c_id);
            cmd.Parameters.AddWithValue("c_expense", expense.c_expense);
            cmd.Parameters.AddWithValue("c_amount", expense.c_amount);
            conn.Open();
            int rowsAffected = cmd.ExecuteNonQuery();
            conn.Close();
            if (rowsAffected > 0)
            {
                return true;
            }
            return false;
        }

        public t_profit getexpense(int id)
        {
            t_profit expense = null;
            using var conn = new NpgsqlConnection(db_connection);
            string query = @"SELECT b.*,e.c_expense,e.c_amount FROM c_t_booking b JOIN t_bus t ON b.c_trip = t.c_trip LEFT JOIN t_expense e ON e.c_id = t.c_id WHERE t.c_id = @c_id;";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("c_id", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                expense = new t_profit
                {
                    c_id = Convert.ToInt32(reader["c_id"]),
                    c_income = Convert.ToInt32(reader["c_price"]),
                    c_expenses = Convert.ToInt32(reader["c_amount"]),
                    c_profit = Convert.ToInt32(reader["c_price"]) - Convert.ToInt32(reader["c_amount"])
                };
            }
            conn.Close();
            return expense;
        }

        public int getseat(int c_id)
        {
            int seat = 0;
            using var conn = new NpgsqlConnection(db_connection);
            string query = "select t.c_seat,c.c_seat as c_a_seat from c_t_booking c join t_bus t on c.c_trip=t.c_trip where t.c_id=@c_id";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("c_id", c_id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                seat = Convert.ToInt32(reader["c_seat"]) - Convert.ToInt32(reader["c_a_seat"]);
            }
            conn.Close();
            return seat;
        }

        public List<t_booking> getbookings()
        {
            List<t_booking> bookinglist = new List<t_booking>();
            using var conn = new NpgsqlConnection(db_connection);
            string query = "select * from c_t_booking";
            using var cmd = new NpgsqlCommand(query, conn);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                t_booking booking = new t_booking
                {
                    c_id = Convert.ToInt32(reader["c_id"]),
                    c_trip = reader["c_trip"].ToString(),
                    c_seat = Convert.ToInt32(reader["c_seat"]),
                    c_price = Convert.ToInt32(reader["c_price"])
                };
                bookinglist.Add(booking);
            }
            conn.Close();
            return bookinglist;
        }

        public bool addbooking(t_booking booking)
        {
            using var conn = new NpgsqlConnection(db_connection);
            string query = "insert into c_t_booking(c_trip,c_seat,c_price) values(@c_trip,@c_seat,@c_price)";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("c_trip", booking.c_trip);
            cmd.Parameters.AddWithValue("c_seat", booking.c_seat);
            cmd.Parameters.AddWithValue("c_price", booking.c_price);
            conn.Open();
            int rowsAffected = cmd.ExecuteNonQuery();
            conn.Close();
            if (rowsAffected > 0)
            {
                return true;
            }
            return false;
        }

        public bool deletebooking(int id)
        {
            using var conn = new NpgsqlConnection(db_connection);
            string query = "delete from c_t_booking where c_id=@c_id";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("c_id", id);
            conn.Open();
            int rowsAffected = cmd.ExecuteNonQuery();
            conn.Close();
            if (rowsAffected > 0)
            {
                return true;
            }
            return false;
        }

        public bool updatebooking(t_booking booking)
        {
            using var conn = new NpgsqlConnection(db_connection);
            string query = "update c_t_booking set c_trip=@c_trip,c_seat=@c_seat,c_price=@c_price where c_id=@c_id";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("c_trip", booking.c_trip);
            cmd.Parameters.AddWithValue("c_seat", booking.c_seat);
            cmd.Parameters.AddWithValue("c_price", booking.c_price);
            cmd.Parameters.AddWithValue("c_id", booking.c_id);
            conn.Open();
            int rowsAffected = cmd.ExecuteNonQuery();
            conn.Close();
            if (rowsAffected > 0)
            {
                return true;
            }
            return false;
        }
    }
}