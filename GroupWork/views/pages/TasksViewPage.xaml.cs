using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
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
using Task = GroupWork.models.Task;

namespace GroupWork.views.pages
{
    public partial class TasksViewPage : Page
    {
        AppointmentDb appointmentDb = new AppointmentDb();
        EmployeeDb employeeDb = new EmployeeDb();
        UserDb userDb = new UserDb();
      
        private ObservableCollection<Task> tasks1 = new ObservableCollection<Task>();
        private ObservableCollection<Task> currentTasks = new ObservableCollection<Task>();

        private List<Subdivision> subdivisionList = new List<Subdivision>();
        private List<JobPosition> jobPositionList = new List<JobPosition>();
        private ObservableCollection<Order> orderList = new ObservableCollection<Order>();

        private List<MedicineOption> medicineOptionList = new List<MedicineOption>();
        private ObservableCollection<MedicineOption> currentMmedicineOptionList = new ObservableCollection<MedicineOption>();

        private ObservableCollection<EmployeeUi> employeeUiList = new ObservableCollection<EmployeeUi>();
        private List<WorkTime> workTimeRangeList = new List<WorkTime>();
        private List<TimeRange> breakTimeRangeList = new List<TimeRange>();
        List<User> userList = new List<User>();
        private Task? selected = null;
        public TasksViewPage()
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

            foreach (var m in medicineOptionList)
            {
                if (!currentMmedicineOptionList.Any(current => current.Option == m.Option))
                {
                    currentMmedicineOptionList.Add(m);
                }
            }

            projectField.ItemsSource = currentMmedicineOptionList; 
            projectField.SelectedIndex = 0;
           
            dataGrid.ItemsSource = currentTasks;

            if(CurrentUser.currentUser.RoleId != 1)
                {
                    empBtn.Visibility = Visibility.Collapsed;
                    taskBtn.Visibility = Visibility.Collapsed;
            }
        }

        private void changeTaskBtn(object sender, RoutedEventArgs e)
        {
            selected = (Task?)dataGrid.SelectedValue;
            if (selected != null)
            {
                ChangeProjectInfoWindow changeProjectInfoWindow = new ChangeProjectInfoWindow(false, selected.Name, selected.Order.Id);
                changeProjectInfoWindow.ShowDialog();
            }
        }

        private void changeEmplBtn(object sender, RoutedEventArgs e)
        {
            selected = (Task)dataGrid.SelectedValue;
            if (selected != null)
            {
                ChangeProjectInfoWindow changeProjectInfoWindow = new ChangeProjectInfoWindow(true, selected.Employee.User.Name, selected.Order.Id);
                changeProjectInfoWindow.ShowDialog();
            }
        }

        private void projectField_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            MedicineOption? selectedProject = (MedicineOption?)projectField.SelectedValue;
            if(selectedProject != null) 
                updateTasks(selectedProject.Id);
            //currentTasks.Clear();
            //currentTasks = tasks1;
        }
            
        private void updateTasks(int projectId)
        {
            currentTasks.Clear();
            patientField.Text = "";
         //   currentTasks = tasks1;
        
            tasks1.ToList().ForEach(task =>
            {
                if (projectId == task.Order.MedicineOption.Id)
                {
                    User? user = userDb.LoadUser(task.Order.UserId);
                    if (user != null)
                        patientField.Text = user.Name;

                    currentTasks.Add(task);
                }
            });


        }
    }
}
