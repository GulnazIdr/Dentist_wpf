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
using GroupWork.db_service;
using GroupWork.domain;
using GroupWork.models;
using Task = GroupWork.models.Task;

namespace GroupWork.views.dialogs
{
    public partial class ChangeProjectInfoWindow : Window
    {
        List<String> currentDataList = new List<String>();
        String currentData;
        bool isEmployeeList = false;

        AppointmentDb appointmentDb = new AppointmentDb();
        EmployeeDb employeeDb = new EmployeeDb();
        UserDb userDb = new UserDb();

        private ObservableCollection<Task> tasks1 = new ObservableCollection<Task>();
        private ObservableCollection<Task> currentTasks = new ObservableCollection<Task>();

        private List<Subdivision> subdivisionList = new List<Subdivision>();
        private List<JobPosition> jobPositionList = new List<JobPosition>();
        private ObservableCollection<Order> orderList = new ObservableCollection<Order>();
        private List<MedicineOption> medicineOptionList = new List<MedicineOption>();
        private ObservableCollection<EmployeeUi> employeeUiList = new ObservableCollection<EmployeeUi>();
        private List<WorkTime> workTimeRangeList = new List<WorkTime>();
        private List<TimeRange> breakTimeRangeList = new List<TimeRange>();
        List<User> userList = new List<User>();
        int projectId = 0;

        public ChangeProjectInfoWindow(bool isEmployeeList, String initialData, int projectId)
        {
            InitializeComponent();
            currentData = initialData;
            this.isEmployeeList = isEmployeeList;
            this.projectId = projectId;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            currentDataList.Clear();

            subdivisionList = employeeDb.LoadSubdivisionList();
            jobPositionList = employeeDb.LoadJobPositionList();
            workTimeRangeList = employeeDb.LoadWorkTimeList();
            employeeDb.LoadEmployeeList().ForEach(e => {
                employeeUiList.Add(EmployeeUtil.convertToEmployeeUi(e));
            });
            medicineOptionList = appointmentDb.LoadMedicineOptionList();
            orderList = appointmentDb.LoadAppointmentList();
            tasks1 = appointmentDb.LoadTaskList();

            currentDataList.Clear();

            if (!isEmployeeList)
            {
                tasks1.ToList().ForEach(task => {
                    if (projectId == task.Order.Id)
                    {
                        currentDataList.Add(task.Name);
                    }
                });
            }
            else
            {
                tasks1.ToList().ForEach(task => {
                    if (projectId == task.Order.Id)
                    {
                        currentDataList.Add(task.Employee.User.Name);
                    }
                });
            }

            dataList.ItemsSource= currentDataList;
            dataList.SelectedItem = currentData;
        }

        private void saveBtn(object sender, RoutedEventArgs e)
        {
            String? selected =  (String)dataList.SelectedItem;
            if (selected != null)
            {
                this.Close();
            }
        }

        private void dataList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}
