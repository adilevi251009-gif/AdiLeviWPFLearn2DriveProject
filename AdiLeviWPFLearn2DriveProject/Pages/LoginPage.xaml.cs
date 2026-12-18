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
using Model;
using ApiInterface;

namespace AdiLeviWPFLearn2DriveProject.Pages
{

    public partial class LoginPage : Page
    {
        ApiService service = new ApiService();
        public LoginPage()
        {
            InitializeComponent();
        }

        public async void Login_Click(object sender, RoutedEventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string pass = txtPassword.Password;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("נא למלא אימייל וסיסמה", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            await CheckLog(email, pass);
        }

        public async Task CheckLog(string email, string pass)
        {
            try
            {
                PersonList list = await service.GetAllPerson();

                Person p = list.Find(x =>x.Email.Equals(email, StringComparison.OrdinalIgnoreCase) && x.Pass == pass);

                if (p != null)
                {
                    MessageBox.Show($"שלום {p.FirstName} {p.LastName}, התחברת בהצלחה!", "התחברות", MessageBoxButton.OK, MessageBoxImage.Information);

                    // 3. ניווט לדף הבית (או לפי סוג משתמש: תלמיד / מורה)
                    // אם יש לך משתנה סטטי לשמירת המשתמש המחובר, שמור אותו כאן, למשל:
                    // App.CurrentUser = p;

                    // דוגמה לניווט לדף הבא ב-WPF:
                    // NavigationService?.Navigate(new HomePage(p));
                }
                else
                {
                    MessageBox.Show("אימייל או סיסמה שגויים", "שגיאת התחברות", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"אירעה שגיאה בחיבור לשרת: {ex.Message}", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
           
        }
    }
}
