using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Cooking.DbService;
using GroupWork.models;
using Npgsql;
using System.Windows;
using Task = GroupWork.models.Task;
using System.Collections.ObjectModel;
using System.Data;
using Cooking.Model;

namespace GroupWork.db_service
{
    internal class AppointmentDb
    {
        public bool AddAppointment(Order order)
        {
            bool result = false;
            string sqlQuery = "INSERT INTO public.appointment VALUES(@user_id, @service_option_id, @appointment_date)";
            NpgsqlConnection connection = new NpgsqlConnection(DbConnect.connectionStr);
            try
            {
                connection.Open();
                NpgsqlCommand cmd = new NpgsqlCommand(sqlQuery, connection);
                cmd.Parameters.AddWithValue("user_id", order.UserId);
                cmd.Parameters.AddWithValue("service_option_id", order.MedicineOption.Id);
                cmd.Parameters.AddWithValue("appointment_date", order.DateTime);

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

        public bool ChangeTask(Task task)
        {
            bool result = false;
            string sqlQuery = "update employee_task set employee_id=@emp_id where employee_task_id=@id";
            NpgsqlConnection connection = new NpgsqlConnection(DbConnect.connectionStr);
            try
            {
                connection.Open();
                NpgsqlCommand cmd = new NpgsqlCommand(sqlQuery, connection);
                cmd.Parameters.AddWithValue("emp_id", task.Employee.User.Login);
                cmd.Parameters.AddWithValue("id", task.Id);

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

        public ObservableCollection<Order> LoadAppointmentList()
        {
            ObservableCollection<Order> appointmentList = new ObservableCollection<Order>();
            NpgsqlConnection connection = new NpgsqlConnection(DbConnect.connectionStr);

            List<MedicineOption> medicineOptions  = LoadMedicineOptionList();

            try
            {
                connection.Open();
                string sqlQuery = "SELECT * from appointment";

                NpgsqlCommand cmd = new NpgsqlCommand(sqlQuery, connection);
                NpgsqlDataReader reader = cmd.ExecuteReader();


                while (reader.Read())
                {
                    MedicineOption? medicineOption = medicineOptions.Find(medicineOption => medicineOption.Id == (int)reader[1]);

                    if (medicineOption != null)
                        appointmentList.Add(new Order((int)reader[3], reader[0].ToString(), medicineOption, (DateTime)reader[2]));
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            connection.Close();
            return appointmentList;
        }

        public List<MedicineOption> LoadMedicineOptionList()
        {
            NpgsqlConnection connection = new NpgsqlConnection(DbConnect.connectionStr);

            List<MedicineOption> medicineOptions = new List<MedicineOption>();

            try
            {
                connection.Open();
                string sqlQuery = "SELECT * from service_option";

                NpgsqlCommand cmd = new NpgsqlCommand(sqlQuery, connection);
                NpgsqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                  
                        medicineOptions.Add(new MedicineOption((int)reader[1], reader[0].ToString()));
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            connection.Close();
            return medicineOptions;
        }

        public ObservableCollection<Task> LoadTaskList()
        {
            ObservableCollection<Task> taskList = new ObservableCollection<Task>();
            NpgsqlConnection connection = new NpgsqlConnection(DbConnect.connectionStr);

            List<MedicineOption> medicineOptions = LoadMedicineOptionList();

            try
            {
                connection.Open();
                string sqlQuery = "SELECT * from employee_task";

                NpgsqlCommand cmd = new NpgsqlCommand(sqlQuery, connection);
                NpgsqlDataReader reader = cmd.ExecuteReader();

                EmployeeDb employeeDb = new EmployeeDb();
                List<Employee> employees = employeeDb.LoadEmployeeList().ToList();
                List<Order> orders = LoadAppointmentList().ToList();

                while (reader.Read())
                {
                    Employee? employee = employees.Find(employee => employee.Id == (int)reader[1]);
                    Order? order = orders.Find(order => order.Id == (int)reader[2]);

                    if (employee != null && order != null)
                        taskList.Add(new Task((int)reader[3], reader[0].ToString(), employee, order));
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        
            connection.Close();
            return taskList;
        }

        public bool AddTask(Task task)
        {
            bool result = false;
            string sqlQuery = "INSERT INTO public.employee_task VALUES(@employee_task_name, @employee_id, @appointment_id)";
            NpgsqlConnection connection = new NpgsqlConnection(DbConnect.connectionStr);
            try
            {
                connection.Open();
                NpgsqlCommand cmd = new NpgsqlCommand(sqlQuery, connection);
                cmd.Parameters.AddWithValue("employee_task_name", task.Name);
                cmd.Parameters.AddWithValue("employee_id", task.Employee.User.Login);
                cmd.Parameters.AddWithValue("appointment_id", task.Order.Id);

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
