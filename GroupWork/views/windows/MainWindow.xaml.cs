using System;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Cooking.Model;
using GroupWork.db_service;
using GroupWork.domain;
using GroupWork.models;
using GroupWork.views.pages;
using Color = System.Windows.Media.Color;
using SystemColors = System.Drawing.SystemColors;
using Task = GroupWork.models.Task;


namespace GroupWork.views.windows
{
    public partial class MainWindow : Window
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
        private ObservableCollection<EmployeeUi> employeeUiList = new ObservableCollection<EmployeeUi>();
        private List<Employee> employeeList = new List<Employee>();
        private List<WorkTime> workTimeRangeList = new List<WorkTime>();
        private List<TimeRange> breakTimeRangeList = new List<TimeRange>();
        List<User> userList = new List<User>();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            subdivisionList = employeeDb.LoadSubdivisionList();
            jobPositionList = employeeDb.LoadJobPositionList();
            workTimeRangeList = employeeDb.LoadWorkTimeList();
            employeeList = employeeDb.LoadEmployeeList();
            employeeList.ForEach(e => {
                employeeUiList.Add(EmployeeUtil.convertToEmployeeUi(e));
            });

            if (CurrentUser.currentUser != null)
                switch (CurrentUser.currentUser.RoleId)
                {
                    case 1:
                        taskBtn.Visibility = Visibility.Visible;
                        empBtn.Visibility = Visibility.Visible;
                        consBtn.Visibility = Visibility.Visible;
                        break;
                    case 2:
                        taskBtn.Visibility = Visibility.Visible;

                        Employee? employee = null;
                        employee = employeeList.Find(emp => emp.User.Login == CurrentUser.currentUser.Login);

                        if (employee != null)
                        {
                            TimeOnly currentTime = TimeOnly.FromDateTime(DateTime.Now);

                            bool isBeyondWorkTime = currentTime > employee.WorkTime.WorkTimerRange.TimeEnd ||
                                currentTime < employee.WorkTime.WorkTimerRange.TimeStart; 

                            bool isInBreakTime = currentTime >= employee.WorkTime.BreakTimerRange.TimeStart &&
                                                    currentTime <= employee.WorkTime.BreakTimerRange.TimeEnd;

                        
                            if (isBeyondWorkTime || isInBreakTime)
                            {
                                taskBtn.IsEnabled = false;
                            }
                        }
                        
                        break;
                    case 3:
                        consBtn.Visibility = Visibility.Visible;
                        break;
                }

            MainFrame.Navigate(new ProfilePage());
        }

        private void profileBtn(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ProfilePage());
        }

        private void employeeBtn(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new EmployeeViewPage());
        }

        private void tasksBtn(object sender, RoutedEventArgs e)
        {
            if(CurrentUser.currentUser.RoleId == 2) MainFrame.Navigate(new EmployeeTaskViewPage());
            else MainFrame.Navigate(new TasksViewPage());
        }

        private void connectionBtn(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new OrderViewPage());
        }

        private void logoutBtn(object sender, RoutedEventArgs e)
        {
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }


    }
}