using PasswordHashing;
using PZ3_Bortsova.Models;
using PZ3_Bortsova.Services;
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

namespace PZ3_Bortsova.Pages
{
    public partial class Autho : Page
    {
        int click = 0;
        string currentCaptcha = "";
        int lockoutLevel = 0;
        int secondsLeft = 0;
        System.Windows.Threading.DispatcherTimer timer = new System.Windows.Threading.DispatcherTimer();
        public Autho()
        {
            InitializeComponent();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
        }

        private void btnRegistr_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Registration());
        }
        private void GenerateCaptcha()
        {
            txtBlockCaptcha.Visibility = Visibility.Visible;
            txtboxCaptcha.Visibility = Visibility.Visible;
            txtboxCaptchaVvod.Visibility = Visibility.Visible;

            currentCaptcha = CaptchaGenerator.GenerateCaptchaText(6);

            txtBlockCaptcha.Text = "Слишком много невернх попыток. Введите капчу и попробуйте снова";
            txtboxCaptcha.IsEnabled = false;
            txtboxCaptcha.Text = currentCaptcha;
            txtboxCaptcha.TextDecorations = TextDecorations.Strikethrough;
        }

        private void btnEnter_Click(object sender, RoutedEventArgs e)
        {
            click += 1;
            TimeSpan currentTime = DateTime.Now.TimeOfDay;
            TimeSpan startTime = new TimeSpan(10, 0, 0);
            TimeSpan endTime = new TimeSpan(19, 0, 0);

            if (currentTime < startTime || currentTime > endTime)
            {

                MessageBox.Show("Доступ запрещен. Рабочее время системы: с 10:00 до 19:00", "Доступ закрыт");

                LogAttempt(txtbLogin.Text.Trim(), false, "Попытка входа в нерабочее время");
                return;
            }

            string login = txtbLogin.Text.Trim();
            string password = pswbPassword.Password.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Пожалуйста, введите логин и пароль.", "Внимание");
                return;
            }
            try
            {
                string hashedPassword = PasswordHasher.HashPassword(password);
                var context = Helper.GetContext();
                var user = context.Users.FirstOrDefault(u => u.Login == login && u.Password == hashedPassword);
                if (click <= 2)
                {
                    if (user != null)
                    {
                        LogAttempt(login, true, null);
                        MessageBox.Show("Вы успешно вошли. Добро пожаловать", "Успех");
                        click = 0;
                        var userRole = context.Roles_Employees.FirstOrDefault(r => r.ID_Role == user.ID_Role);
                        NavigationService.Navigate(new Client(user, userRole));
                    }
                    else
                    {
                        LogAttempt(login, false, "Неверный логин или пароль");
                        MessageBox.Show($"Неверный логин или пароль. Попытка {click} из 2.", "Ошибка");

                        if (click == 2)
                        {
                            GenerateCaptcha();
                        }
                    }
                }
                else if (click > 2)
                {
                    if (user != null && txtboxCaptchaVvod.Text.Trim() == currentCaptcha.Trim())
                    {
                        LogAttempt(login, true, null);
                        MessageBox.Show("Вы успешно вошли. Добро пожаловать", "Успех");
                        click = 0;
                        lockoutLevel = 0;
                        var userRole = context.Roles_Employees.FirstOrDefault(r => r.ID_Role == user.ID_Role);
                        NavigationService.Navigate(new Client(user, userRole));
                    }
                    else
                    {
                        LogAttempt(login, false, "Неверный логин, пароль или капча");
                        MessageBox.Show("Неверный логин, пароль или капча", "Ошибка");
                        StartLockout();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к БД: " + ex.Message, "Ошибка");
            }
        }
        private void StartLockout()
        {
            if (lockoutLevel == 0) secondsLeft = 10;
            else if (lockoutLevel == 1) secondsLeft = 20;
            else secondsLeft = 30;
            lockoutLevel++;

            txtbLogin.IsEnabled = false;
            pswbPassword.IsEnabled = false;
            btnEnter.IsEnabled = false;
            btnRegistr.IsEnabled = false;
            txtboxCaptchaVvod.IsEnabled = false;

            txtBlockTimer.Visibility = Visibility.Visible;
            txtBlockTimer.Text = $"Превышено число попыток. Повторный ввод доступен через: {secondsLeft} сек.";
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            secondsLeft--;
            txtBlockTimer.Text = $"Превышено число попыток. Повторный ввод доступен через: {secondsLeft} сек.";

            if (secondsLeft <= 0)
            {
                timer.Stop();
                txtBlockTimer.Visibility = Visibility.Collapsed;

                txtbLogin.IsEnabled = true;
                pswbPassword.IsEnabled = true;
                btnEnter.IsEnabled = true;
                btnRegistr.IsEnabled = true;
                txtboxCaptchaVvod.IsEnabled = true;
                click = 0;

                txtboxCaptchaVvod.Text = "";
                txtBlockCaptcha.Visibility = Visibility.Collapsed;
                txtboxCaptcha.Visibility = Visibility.Collapsed;
                txtboxCaptchaVvod.Visibility = Visibility.Collapsed;
                currentCaptcha = "";
            }
        }

        private void LogAttempt(string login, bool isSuccess, string failReason)
        {
                var context = Helper.GetContext();
                var log = new LoginHistory
                {
                    UserLogin = login,
                    AttemptTime = DateTime.Now,
                    IsSuccess = isSuccess,
                    FailReason = failReason
                };
                context.LoginHistory.Add(log);
                context.SaveChanges();
        }
        private void ALoaded(object sender, RoutedEventArgs e)
        {
            click = 0;
            lockoutLevel = 0;
            txtBlockCaptcha.Visibility = Visibility.Hidden;
            txtboxCaptcha.Visibility = Visibility.Hidden;
            txtboxCaptchaVvod.Visibility = Visibility.Hidden;
            txtBlockCaptcha.Text = "";
            txtboxCaptcha.Text = "";
            currentCaptcha = "";
            pswbPassword.Password = "";
        }
    }
}
