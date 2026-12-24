using System.Windows;

namespace Polyclinic
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            LoginBox.Focus();
        }

        private void Enter_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text.Trim();
            string pass = PassBox.Password;
            Window next = null;

            if (login == "admin" && pass == "000") next = new AdminWindow();
            if (login == "reg" && pass == "1111") next = new RegistrarWindow();
            if (login == "doc" && pass == "2222") next = new DoctorWindow();

            if (next == null)
            {
                MessageBox.Show("Неверный логин или пароль");
                return;
            }
            next.Show();
            Close();
        }
    }
}
