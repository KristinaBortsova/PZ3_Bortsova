using PZ3_Bortsova.Models;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace PZ3_Bortsova.Pages
{
    public partial class Client : Page
    {
        private Users _currentUser;
        private DispatcherTimer _shiftTimer;

        public Client(Users user, Roles_Employees roles)
        {
            InitializeComponent();
            _currentUser = user;

            string fio = string.Join(" ", new[] { user.LastName, user.FirstName, user.Patronymic }.Where(s => !string.IsNullOrWhiteSpace(s)));
            txtFIO.Text = fio;

            if (roles != null)
            {
                txtRole.Text = $"Роль: {roles.Name}";
            }
            else
            {
                txtRole.Text = $"Роль: Не указана";
            }
            _shiftTimer = new DispatcherTimer();
            _shiftTimer.Interval = TimeSpan.FromSeconds(1);
            _shiftTimer.Tick += ShiftTimer_Tick;
            _shiftTimer.Start();

            UpdateInterface();
        }

        private void ShiftTimer_Tick(object sender, EventArgs e)
        {
            UpdateInterface();
        }

        private void UpdateInterface()
        {
            TimeSpan now = DateTime.Now.TimeOfDay;
            TimeSpan endOfDay = new TimeSpan(19, 0, 0);
            TimeSpan remaining = endOfDay - now;

            if (now >= new TimeSpan(10, 0, 0) && now <= new TimeSpan(12, 59, 59))
            {
                txtGreeting.Text = "Доброе утро";
            }
            else if (now >= new TimeSpan(13, 0, 0) && now <= new TimeSpan(15, 59, 59))
            {
                txtGreeting.Text = "Добрый день";
            }
            else if (now >= new TimeSpan(16, 0, 0) && now <= new TimeSpan(19, 0, 0))
            {
                txtGreeting.Text = "Добрый вечер";
            }
            else
            {
                txtGreeting.Text = $"Рабочий сеанс закончился в {endOfDay}. Отдыхайте";
            }

            if (remaining.TotalSeconds <= 0)
            {
                _shiftTimer.Stop();

                if (NavigationService != null)
                {
                    MessageBox.Show("Рабочий день окончен. Сеанс завершен.", "Внимание");

                    NavigationService.Navigate(new Autho());
                }
                else
                {
                    MessageBox.Show("Рабочий день окончен. Сеанс завершен.", "Внимание");
                }
                return;
            }

            txtShiftTimer.Text = $"До конца смены: {remaining.Hours:D2}:{remaining.Minutes:D2}:{remaining.Seconds:D2}";
        }
        private void Page_Unloaded(object sender, RoutedEventArgs e)
        {
            if (_shiftTimer != null)
            {
                _shiftTimer.Stop();
                _shiftTimer.Tick -= ShiftTimer_Tick;
            }
        }
        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            _shiftTimer.Stop();
            NavigationService.Navigate(new Autho());
        }
    }
}
