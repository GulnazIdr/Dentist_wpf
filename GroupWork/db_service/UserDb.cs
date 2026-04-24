using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cooking.DbService;
using System.Windows;
using GroupWork.models;
using Npgsql;

namespace GroupWork.db_service
{
    internal class UserDb
    {
        public User? LoadUser(string login)
        {
            User? user= null;
            NpgsqlConnection connection = new NpgsqlConnection(DbConnect.connectionStr);

            try
            {
                connection.Open();
                string sqlQuery = "SELECT * from \"user\" where login = @id";

                NpgsqlCommand cmd = new NpgsqlCommand(sqlQuery, connection);
                cmd.Parameters.AddWithValue("@id", login);
                NpgsqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    user = new User(
                        reader[5].ToString(), 
                        reader[2].ToString(),
                        (int)reader[4],
                        reader[1].ToString(),
                        reader[0].ToString(),
                        reader[3].ToString()
                        );
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            connection.Close();
            return user;
        }

        public bool AddUser(User user)
        {
            string sqlQuery = "INSERT INTO public.user VALUES(@user_name, @last_name, @login, @user_password," +
                "@phone)";
            return AlterUser(sqlQuery, false, user);
        }

        private bool AlterUser(string sqlQuery, bool isEdit, User user, bool isPasswordUpdate = false)
        {
            bool result = false;
            NpgsqlConnection connection = new NpgsqlConnection(DbConnect.connectionStr);
            RoleDb roleDb = new RoleDb();
            List<Role> roles = roleDb.GetRoles();
            try
            {
                connection.Open();
                NpgsqlCommand cmd = new NpgsqlCommand(sqlQuery, connection);
                cmd.Parameters.AddWithValue("user_name", user.Name);
                cmd.Parameters.AddWithValue("last_name", user.LastName);
                cmd.Parameters.AddWithValue("login", user.Login);
                cmd.Parameters.AddWithValue("user_password", user.Password);
                cmd.Parameters.AddWithValue("phone", user.Phone);
                result = true;
            }
            catch (Exception ex)
            {
                { MessageBox.Show("Ошибка: " + ex.Message); }
                result = false;
            }

            connection.Close();
            return result;
        }
    }
}
