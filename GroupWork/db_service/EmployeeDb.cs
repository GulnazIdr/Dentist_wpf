using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cooking.DbService;
using Npgsql;
using System.Windows;
using GroupWork.models;
using GroupWork.domain;

namespace GroupWork.db_service
{
    internal class EmployeeDb
    {
        public List<Employee> LoadEmployeeList()
        {
            List<Employee> employeeList = new List<Employee>();
            NpgsqlConnection connection = new NpgsqlConnection(DbConnect.connectionStr);
            UserDb userDb = new UserDb();

            try
            {
                connection.Open();
                string sqlQuery = "SELECT user_id, employee_id, job_position_id, work_time_id  from employee";

                NpgsqlCommand cmd = new NpgsqlCommand(sqlQuery, connection);
                NpgsqlDataReader reader = cmd.ExecuteReader();

                List<WorkTime> workTimes = LoadWorkTimeList();
                List<JobPosition> jobPositions = LoadJobPositionList();

                while (reader.Read())
                {
                    User? user = userDb.LoadUser(reader[0].ToString());
                    WorkTime? workTime = workTimes.Find(workTime => workTime.Id == (int)reader[3]);
                    JobPosition? jobPosition = jobPositions.Find(job => job.Id == (int)reader[2]);
                    if (user != null && workTime != null && jobPosition != null) {
                        employeeList.Add(new Employee(
                            (int)reader[1],user, workTime, jobPosition
                            ));
                    }
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            connection.Close();
    
            return employeeList;
        }

        public List<WorkTime> LoadWorkTimeList()
        {
            List<WorkTime> workTimeList = new List<WorkTime>();
            NpgsqlConnection connection = new NpgsqlConnection(DbConnect.connectionStr);

            try
            {
                connection.Open();
                string sqlQuery = "SELECT * from work_time";

                NpgsqlCommand cmd = new NpgsqlCommand(sqlQuery, connection);
                NpgsqlDataReader reader = cmd.ExecuteReader();

                List<TimeRange> timeRanges = LoadTimeRangeList();
                List<Week> weekList = LoadWeekList();

                while (reader.Read())
                {
                    Week? startWeek = weekList.Find(week => week.Id == (int)reader[0]);

                    Week? endWeek = weekList.Find(week => week.Id == (int)reader[1]);

                    TimeRange? workTimeRange = timeRanges.Find(timeRange => timeRange.Id == (int)reader[2]);

                    TimeRange? breakTimeRange = timeRanges.Find(timeRange => timeRange.Id == (int)reader[3]);

                    if (workTimeRange != null && breakTimeRange != null)
                    {
                        workTimeList.Add(new WorkTime(
                            (int)reader[4],
                            startWeek.Name,
                            endWeek.Name,
                           workTimeRange,
                           breakTimeRange
                            ));
                    }
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            connection.Close();
     
            return workTimeList;
        }

        public List<Week> LoadWeekList()
        {
            List<Week> weekList = new List<Week>();
            NpgsqlConnection connection = new NpgsqlConnection(DbConnect.connectionStr);
            try
            {
                connection.Open();
                string sqlQuery = "SELECT * from week";

                NpgsqlCommand cmd = new NpgsqlCommand(sqlQuery, connection);
                NpgsqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                      weekList.Add(new Week((int)reader[1], reader[0].ToString()));
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            connection.Close();

            return weekList;
        }

        public List<TimeRange> LoadTimeRangeList()
        {
            List<TimeRange> timeRangeList = new List<TimeRange>();
            NpgsqlConnection connection = new NpgsqlConnection(DbConnect.connectionStr);

            try
            {
                connection.Open();
                string sqlQuery = "SELECT * from time_range";

                NpgsqlCommand cmd = new NpgsqlCommand(sqlQuery, connection);
                NpgsqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    timeRangeList.Add(new TimeRange(
                        (int)reader[2],
                        TimeOnly.Parse(reader[0].ToString()),
                          TimeOnly.Parse(reader[1].ToString())
                        ));
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

    
            connection.Close();
            return timeRangeList;
        }

        public List<Subdivision> LoadSubdivisionList()
        {
            List<Subdivision> subdivisionList = new List<Subdivision>();
            NpgsqlConnection connection = new NpgsqlConnection(DbConnect.connectionStr);

            try
            {
                connection.Open();
                string sqlQuery = "SELECT * from subdivision";

                NpgsqlCommand cmd = new NpgsqlCommand(sqlQuery, connection);
                NpgsqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    subdivisionList.Add(new Subdivision((int)reader[1], reader[0].ToString()));
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            connection.Close();
        
            return subdivisionList;
        }

        public List<JobPosition> LoadJobPositionList()
        {
            List<JobPosition> jobPositionList = new List<JobPosition>();
            NpgsqlConnection connection = new NpgsqlConnection(DbConnect.connectionStr);

            List<Subdivision> subdivisions = LoadSubdivisionList();

            try
            {
                connection.Open();
                string sqlQuery = "SELECT * from job_position";

                NpgsqlCommand cmd = new NpgsqlCommand(sqlQuery, connection);
                NpgsqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Subdivision? subdivision = subdivisions.Find( subdivision => subdivision.Id == (int)reader[0]);

                    if(subdivision != null) 
                        jobPositionList.Add(new JobPosition((int)reader[2], reader[1].ToString(), subdivision));
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            connection.Close();
        
            return jobPositionList;
        }

        public bool ChangeEmployeeWorkTime(int empId, int workTimeId)
        {
            bool result = false;
            string sqlQuery = "update employee set work_time_id=@work_time_id where employee_id=@id";
            NpgsqlConnection connection = new NpgsqlConnection(DbConnect.connectionStr);
            try
            {
                connection.Open();
                NpgsqlCommand cmd = new NpgsqlCommand(sqlQuery, connection);
                cmd.Parameters.AddWithValue("id", empId);
                cmd.Parameters.AddWithValue("work_time_id", workTimeId);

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
