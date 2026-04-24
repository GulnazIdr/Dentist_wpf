using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cooking.DbService;
using GroupWork.models;
using Npgsql;
using System.Windows;

namespace GroupWork.db_service
{
    internal class RoleDb
    {
        public List<Role> GetRoles()
        {
            List<Role> roles = new List<Role>();
            try
            {
                string sqlQuery = "SELECT * FROM role";
                using (NpgsqlConnection conn = new NpgsqlConnection(DbConnect.connectionStr))
                {
                    conn.Open();
                    NpgsqlCommand cmd = new NpgsqlCommand(sqlQuery, conn);
                    NpgsqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            roles.Add(new Role(
                                (int)reader[1],
                                reader[0].ToString()
                             ));
                        }
                    }
                }
            }
            catch (NpgsqlException ex)
            {
                MessageBox.Show(ex.Message);
            }

            return roles;
        }
    }
}
