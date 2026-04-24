using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using GroupWork.db_service;
using GroupWork.domain;
using GroupWork.models;
using GroupWork.views.dialogs;
using Task = GroupWork.models.Task;

namespace GroupWork.views.pages
{
    public partial class EmployeeViewPage : Page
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
        private List<WorkTime> workTimeRangeList = new List<WorkTime>();
        private List<TimeRange> breakTimeRangeList = new List<TimeRange>();
        List<User> userList = new List<User>();
        EmployeeUi? selected = null;
        public EmployeeViewPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            subdivisionList = employeeDb.LoadSubdivisionList();
            jobPositionList = employeeDb.LoadJobPositionList();
            workTimeRangeList = employeeDb.LoadWorkTimeList();
            employeeDb.LoadEmployeeList().ForEach(e => {
                employeeUiList.Add(EmployeeUtil.convertToEmployeeUi(e));
            });
            medicineOptionList = appointmentDb.LoadMedicineOptionList();
            orderList = appointmentDb.LoadAppointmentList();
            tasks1 = appointmentDb.LoadTaskList();
            emplGrid.ItemsSource = employeeUiList;
        }

        private void changeBreakTimeBtn(object sender, RoutedEventArgs e)
        {
            selected = (EmployeeUi)emplGrid.SelectedValue;
            if (selected != null)
            {
                TimeRange breakTimeRange = TimeUtil.convertStringToTimeRange(1, selected.BreakTimeRange);
                ChangeTimeWindow changeTimeWindow = new ChangeTimeWindow(true, breakTimeRange);
                changeTimeWindow.Show();
            }
        }

        private void changeWorkTimeBtn(object sender, RoutedEventArgs e)
        {
            selected = (EmployeeUi) emplGrid.SelectedValue;
            if (selected != null)
            {
                TimeRange workTimeRange = TimeUtil.convertStringToTimeRange(1, selected.WorkTimeRange);
                ChangeTimeWindow changeTimeWindow = new ChangeTimeWindow(false, workTimeRange);
                changeTimeWindow.Show();
            }
        }
    }
}
