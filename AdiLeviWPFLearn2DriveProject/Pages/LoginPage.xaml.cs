using ApiInterface;
using Model;
using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Navigation;
using System.Threading.Tasks;

namespace AdiLeviWPFLearn2DriveProject.Pages
{
    public partial class LoginPage : Page
    {
        ApiService service = new ApiService();

        private static readonly Regex EmailRegex =new Regex(@"^[\w.-]+@[\w.-]+\.[a-zA-Z]{2,}$", RegexOptions.Compiled);

        private static readonly Regex PasswordRegex =new Regex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{6,}$", RegexOptions.Compiled);

        public LoginPage()
        {
            InitializeComponent();
        }

        private async void Login_Click(object sender, RoutedEventArgs e)
        {
            HideError();

            string email = txtEmail.Text.Trim();
            string password = txtPassword.Password.Trim();

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ShowError("יש להזין אימייל וסיסמה");
                return;
            }

            if (!EmailRegex.IsMatch(email))
            {
                ShowError("כתובת האימייל אינה תקינה");
                return;
            }

            if (!PasswordRegex.IsMatch(password))
            {
                ShowError("הסיסמה חייבת להכיל לפחות 6 תווים: אות גדולה, אות קטנה וספרה");
                return;
            }

            Login.IsEnabled = false;

            try
            {
                PersonList people = await service.GetAllPerson();

                Person foundPerson = FindPerson(people, email, password);

                if (foundPerson == null)
                {
                    ShowError("האימייל או הסיסמה שגויים");
                    return;
                }

                ShowSuccess("שלום " + foundPerson.FirstName + " " + foundPerson.LastName + ", התחברת בהצלחה!");
                await NavigateByRole(foundPerson);
            }
            catch (Exception ex)
            {
                ShowError("שגיאה בחיבור לשרת: " + ex.Message);
            }
            finally
            {
                Login.IsEnabled = true;
            }
        }

        private Person FindPerson(PersonList people, string email, string password)
        {
            if (people == null)
            {
                return null;
            }

            foreach (Person person in people)
            {
                if (person.Email != null &&
                    person.Email.Trim().Equals(email, StringComparison.OrdinalIgnoreCase) &&
                    person.Pass == password)
                {
                    return person;
                }
            }

            return null;
        }

        //private void NavigateByRole(Person person)
        //{
        //    if (NavigationService == null || person == null)
        //    {
        //        return;
        //    }

        //    if (person.Role == "Admin") // מנהל
        //    {
        //        NavigationService.Navigate(new AdminHomePage(person));
        //    }
        //    else if (person.Role == "Teacher") // מורה
        //    {
        //        NavigationService.Navigate(new TeacherHomePage(person));
        //    }
        //    else // ברירת המחדל היא תלמיד
        //    {
        //        NavigationService.Navigate(new StudentHomePage(person));
        //    }
        //}
        private async Task NavigateByRole(Person person)
        {
            if (NavigationService == null || person == null)
            {
                return;
            }

            TeacherList teachers = await service.GetAllTeacher();
            Teacher foundTeacher = teachers?.Find(t => t.Id == person.Id);
            if (foundTeacher != null)
            {

                NavigationService.Navigate(new TeacherHomePage(foundTeacher));
                return;
            }

            StudentList students = await service.GetAllStudent();
            Student foundStudent = students?.Find(s => s.Id == person.Id);
            if (foundStudent != null)
            {
                NavigationService.Navigate(new StudentHomePage(foundStudent));
                return;
            }      
            NavigationService.Navigate(new ManagerHomePage(person));
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegisterPage());
        }

        private void ShowError(string message)
        {
            txtMessage.Text = message;
            txtMessage.Foreground = Brushes.LightCoral;
            txtMessage.Visibility = Visibility.Visible;
        }

        private void ShowSuccess(string message)
        {
            txtMessage.Text = message;
            txtMessage.Foreground = Brushes.LightGreen;
            txtMessage.Visibility = Visibility.Visible;
        }

        private void HideError()
        {
            txtMessage.Text = "";
            txtMessage.Visibility = Visibility.Collapsed;
        }

        private void FillMe(object sender, RoutedEventArgs e)
        {
            txtEmail.Text = "SapirLevi25@gmail.com";
            txtPassword.Password = "Sapir@Levi25";
        }
    }
}