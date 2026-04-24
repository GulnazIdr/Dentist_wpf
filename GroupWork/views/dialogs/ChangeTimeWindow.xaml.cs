using System;
using System.Collections.Generic;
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

namespace GroupWork.views.dialogs
{
    public partial class ChangeTimeWindow : Window
    {
        List<String> timeRangeStringList = new List<string>();
        List<TimeRange> timeRangeList = new List<TimeRange>();
        List<TimeRange> currentTimeRangeList = new List<TimeRange>();
        TimeRange currentTimeRange;
        EmployeeDb employeeDb = new EmployeeDb();
        bool isBreakTime = false;
        public ChangeTimeWindow(bool isBreakTime, TimeRange initialTimeRange)
        {
            InitializeComponent();
            currentTimeRange = initialTimeRange;
            this.isBreakTime = isBreakTime;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            timeRangeList = employeeDb.LoadTimeRangeList();
            currentTimeRangeList.Clear();
            if (!isBreakTime)
            {
                currentTimeRangeList.Add(timeRangeList[0]);
                currentTimeRangeList.Add(timeRangeList[1]);
            }
            else
            {
                currentTimeRangeList.Add(timeRangeList[2]);
                currentTimeRangeList.Add(timeRangeList[3]);
            }

            foreach (var item in currentTimeRangeList)
            {
                timeRangeStringList.Add(item.convertTimeRangeToString());
            }

            timeList.ItemsSource= timeRangeStringList;
            timeList.SelectedItem = currentTimeRange.convertTimeRangeToString();
        }

        private void saveBtn(object sender, RoutedEventArgs e)
        {
            String? selected =  (String) timeList.SelectedItem;
            if (selected != null)
            {
                TimeRange updated = TimeUtil.convertStringToTimeRange(1, selected);
                this.Close();
            }
        }

        private void timeList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}
