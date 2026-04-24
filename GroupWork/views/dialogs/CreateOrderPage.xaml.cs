using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Cooking.Model;
using GroupWork.db_service;
using GroupWork.domain;
using GroupWork.models;
using Task = GroupWork.models.Task;

namespace GroupWork.views.dialogs
{
    public partial class CreateOrderPage : Window
    {
        private AppointmentDb appointmentDb = new AppointmentDb();
        private EmployeeDb employeeDb = new EmployeeDb();
        private UserDb userDb = new UserDb();

        private ObservableCollection<Task> tasks1 = new ObservableCollection<Task>();
        private ObservableCollection<Task> currentTasks = new ObservableCollection<Task>();

        private List<Subdivision> subdivisionList = new List<Subdivision>();
        private List<JobPosition> jobPositionList = new List<JobPosition>();
        private ObservableCollection<Order> orderList = new ObservableCollection<Order>();
        private ObservableCollection<Order> currentOrderList = new ObservableCollection<Order>();
        private List<MedicineOption> medicineOptionList = new List<MedicineOption>();
        private List<Employee> employeeList = new List<Employee>();
        private List<Employee> doctorUiList = new List<Employee>();     
        private List<WorkTime> workTimeRangeList = new List<WorkTime>();
        private List<TimeRange> breakTimeRangeList = new List<TimeRange>();
        List<User> userList = new List<User>();
        public CreateOrderPage()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            subdivisionList = employeeDb.LoadSubdivisionList();
            jobPositionList = employeeDb.LoadJobPositionList();
            workTimeRangeList = employeeDb.LoadWorkTimeList();
            employeeList = employeeDb.LoadEmployeeList();

            employeeList.ForEach(emp => {
                if (emp.JobPosition.Id == 5)
                {
                    doctorUiList.Add((emp));
                }
            });
            doctorList.ItemsSource = doctorUiList;
            problemList.ItemsSource=medicineOptionList;
        }

        private void saveBtn(object sender, RoutedEventArgs e)
        {
            Employee? employee = (Employee?)doctorList.SelectedItem;
            MedicineOption? medicineOption = (MedicineOption?)problemList.SelectedItem;
            DateTime? date = (DateTime?) dateOrder.SelectedDate;

            if (employee != null && medicineOption != null && date != null)
            {
             
                    MessageBox.Show("Вы записаны на к " + employee.User.Name + " " + employee.User.LastName);
                this.Close();
            }
            else
            {
                MessageBox.Show("Заполните все поля");
            }
        }
    }
}
