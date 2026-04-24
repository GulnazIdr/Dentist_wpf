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
using Cooking.Model;
using GroupWork.db_service;
using GroupWork.domain;
using GroupWork.models;
using GroupWork.views.dialogs;
using static MaterialDesignThemes.Wpf.Theme.ToolBar;
using Task = GroupWork.models.Task;

namespace GroupWork.views.pages
{
    public partial class OrderViewPage : Page
    {
        private AppointmentDb appointmentDb = new AppointmentDb();
        private EmployeeDb employeeDb = new EmployeeDb();
        private UserDb userDb = new UserDb();

        private ObservableCollection<Task> tasks1 = new ObservableCollection<Task>();
        private ObservableCollection<Task> currentTasks = new ObservableCollection<Task>();

        private List<Subdivision> subdivisionList = new List<Subdivision>();
        private List<JobPosition> jobPositionList = new List<JobPosition>();
        private ObservableCollection<Order> orderList = new ObservableCollection<Order>();
        private ObservableCollection<OrderUi> currentOrderList = new ObservableCollection<OrderUi>();
        private List<MedicineOption> medicineOptionList = new List<MedicineOption>();
        private ObservableCollection<EmployeeUi> employeeUiList = new ObservableCollection<EmployeeUi>();
        private List<WorkTime> workTimeRangeList = new List<WorkTime>();
        private List<TimeRange> breakTimeRangeList = new List<TimeRange>();
        List<User> userList = new List<User>(); 
        EmployeeUi? selected = null;
        public OrderViewPage()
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

            if (CurrentUser.currentUser.RoleId == 3)
            {
                orderList.ToList().ForEach(order =>
                {
                    if (order.UserId == CurrentUser.currentUser.Login)
                        currentOrderList.Add(OrderUtil.convertToOrderUi(order));
                });
                newOrderBtn.Visibility = Visibility.Visible;
            }
            else
                orderList.ToList().ForEach(order => {
                    currentOrderList.Add(OrderUtil.convertToOrderUi(order));
                });

       
            orderGrid.ItemsSource = currentOrderList;
        }

        private void addOrderBtn(object sender, RoutedEventArgs e)
        {
            CreateOrderPage createOrderPage = new CreateOrderPage();
            createOrderPage.Show();
        }
    }
}
