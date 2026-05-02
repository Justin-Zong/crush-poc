using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace CalendarApp
{
    public partial class MainWindow : Window
    {
        private DateTime _currentDate = DateTime.Today;
        private TextBlock[,] _dayCells = new TextBlock[6, 7];

        public MainWindow()
        {
            InitializeComponent();
            InitializeCalendarGrid();
            BuildCalendar();
        }

        private void InitializeCalendarGrid()
        {
            for (int r = 0; r < 6; r++)
            {
                for (int c = 0; c < 7; c++)
                {
                    var cell = new TextBlock
                    {
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center,
                        FontSize = 14,
                        Width = 35,
                        Height = 35,
                        TextAlignment = TextAlignment.Center,
                        Background = Brushes.White
                    };
                    CalendarGrid.Children.Add(cell);
                    Grid.SetRow(cell, r);
                    Grid.SetColumn(cell, c);
                    _dayCells[r, c] = cell;
                }
            }
        }

        private void BuildCalendar()
        {
            var month = _currentDate.Month;
            var year = _currentDate.Year;
            TitleText.Text = $"{_currentDate:MMMM yyyy}";

            var firstDay = new DateTime(year, month, 1);
            var daysInMonth = DateTime.DaysInMonth(year, month);
            var startDayOfWeek = (int)firstDay.DayOfWeek;

            for (int day = 1; day <= daysInMonth; day++)
            {
                var row = (startDayOfWeek + day - 1) / 7;
                var col = (startDayOfWeek + day - 1) % 7;
                _dayCells[row, col].Text = day.ToString();
                _dayCells[row, col].Foreground = Brushes.Black;

                var cellDate = new DateTime(year, month, day);
                if (cellDate == DateTime.Today)
                    _dayCells[row, col].Background = Brushes.CornflowerBlue;
                else if (cellDate < DateTime.Today)
                    _dayCells[row, col].Foreground = Brushes.Gray;
                else
                    _dayCells[row, col].Background = Brushes.White;
            }
        }

        private void PrevMonth_Click(object sender, RoutedEventArgs e)
        {
            ClearCells();
            _currentDate = _currentDate.AddMonths(-1);
            BuildCalendar();
        }

        private void NextMonth_Click(object sender, RoutedEventArgs e)
        {
            ClearCells();
            _currentDate = _currentDate.AddMonths(1);
            BuildCalendar();
        }

        private void ClearCells()
        {
            for (int r = 0; r < 6; r++)
                for (int c = 0; c < 7; c++)
                {
                    _dayCells[r, c].Text = "";
                    _dayCells[r, c].Background = Brushes.White;
                }
        }
    }
}
