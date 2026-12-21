using ApiInterface;
using Model;
using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Navigation;

namespace AdiLeviWPFLearn2DriveProject.Pages
{
    /// <summary>
    /// Interaction logic for RegisterPage.xaml
    /// </summary>
    public partial class RegisterPage : Page
    {
        //        ApiService service = new ApiService();

        //        public RegisterPage()
        //        {
        //            InitializeComponent();
        //        }

        //        private async void Register_Click(object sender, RoutedEventArgs e)
        //        {
        //            HideError();

        //            string firstName = txtFirstName.Text.Trim();
        //            string lastName = txtLastName.Text.Trim();
        //            string phone = txtPhone.Text.Trim();
        //            string email = txtEmail.Text.Trim();
        //            string password = txtPassword.Password.Trim();
        //            string confirmPassword = txtConfirmPassword.Password.Trim();
        //            string role = rbStudent.IsChecked == true ? "תלמיד" : "מורה";

        //            if (firstName == "" || lastName == "" || phone == "" ||
        //                email == "" || password == "" || confirmPassword == "")
        //            {
        //                ShowError("יש למלא את כל השדות");
        //                return;
        //            }

        //            if (!email.Contains("@") || !email.Contains("."))
        //            {
        //                ShowError("כתובת האימייל אינה תקינה");
        //                return;
        //            }

        //            if (password.Length < 6)
        //            {
        //                ShowError("הסיסמה חייבת להכיל לפחות 6 תווים");
        //                return;
        //            }

        //            if (password != confirmPassword)
        //            {
        //                ShowError("הסיסמאות אינן תואמות");
        //                return;
        //            }

        //            btnRegister.IsEnabled = false;

        //            try
        //            {
        //                PersonList people = await service.GetAllPerson();

        //                if (IsEmailExists(people, email))
        //                {
        //                    ShowError("כתובת האימייל כבר קיימת במערכת");
        //                    return;
        //                }

        //                Person newPerson = new Person();
        //                newPerson.FirstName = firstName;
        //                newPerson.LastName = lastName;
        //                newPerson.Email = email;
        //                newPerson.PhoneNumber = phone;
        //                newPerson.Pass = password;

        //                int person = await service.InsertPerson(newPerson);

        //                ShowSuccess("הבדיקה עברה בהצלחה! הפרטים מוכנים לשמירה בתור " + role);
        //            }
        //            catch (Exception ex)
        //            {
        //                ShowError("שגיאה בחיבור לשרת: " + ex.Message);
        //            }
        //            finally
        //            {
        //                btnRegister.IsEnabled = true;
        //            }
        //        }

        //        private bool IsEmailExists(PersonList people, string email)
        //        {
        //            if (people == null)
        //            {
        //                return false;
        //            }

        //            foreach (Person person in people)
        //            {
        //                if (person.Email != null &&
        //                    person.Email.Trim().Equals(email, StringComparison.OrdinalIgnoreCase))
        //                {
        //                    return true;
        //                }
        //            }

        //            return false;
        //        }

        //        private void BackToLogin_Click(object sender, RoutedEventArgs e)
        //        {
        //            if (NavigationService != null && NavigationService.CanGoBack)
        //            {
        //                NavigationService.GoBack();
        //            }
        //            else if (NavigationService != null)
        //            {
        //                NavigationService.Navigate(new LoginPage());
        //            }
        //        }

        //        private void ShowError(string message)
        //        {
        //            txtMessage.Text = message;
        //            txtMessage.Foreground = Brushes.LightCoral;
        //            txtMessage.Visibility = Visibility.Visible;
        //        }

        //        private void ShowSuccess(string message)
        //        {
        //            txtMessage.Text = message;
        //            txtMessage.Foreground = Brushes.LightGreen;
        //            txtMessage.Visibility = Visibility.Visible;
        //        }

        //        private void HideError()
        //        {
        //            txtMessage.Text = "";
        //            txtMessage.Visibility = Visibility.Collapsed;
        //        }
        //    }
        //}


        ApiService service = new ApiService();

        private static readonly Regex PhoneRegex =
        new Regex(@"^05\d{8}$", RegexOptions.Compiled);

        private static readonly Regex EmailRegex =
            new Regex(@"^[\w.-]+@[\w.-]+\.[a-zA-Z]{2,}$", RegexOptions.Compiled);

        private static readonly Regex PasswordRegex =
            new Regex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{6,}$", RegexOptions.Compiled);

        private static readonly Regex TeacherEmailRegex =
            new Regex(@"^(teacher[._-]|.*@teacher\.)", RegexOptions.Compiled | RegexOptions.IgnoreCase);

        public RegisterPage()
        {
            InitializeComponent();
        }

        private async void Register_Click(object sender, RoutedEventArgs e)
        {
            HideError();

            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Password.Trim();
            string confirmPassword = txtConfirmPassword.Password.Trim();

            if (string.IsNullOrWhiteSpace(firstName) ||
                string.IsNullOrWhiteSpace(lastName) ||
                string.IsNullOrWhiteSpace(phone) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                ShowError("יש למלא את כל השדות");
                return;
            }

            if (firstName.Length < 2 || lastName.Length < 2)
            {
                ShowError("שם פרטי ושם משפחה חייבים להכיל לפחות 2 תווים");
                return;
            }

            if (!PhoneRegex.IsMatch(phone))
            {
                ShowError("מספר הטלפון חייב להתחיל ב-05 ולהכיל 10 ספרות");
                return;
            }

            if (!EmailRegex.IsMatch(email))
            {
                ShowError("כתובת האימייל אינה תקינה");
                return;
            }

            if (!PasswordRegex.IsMatch(password))
            {
                ShowError("הסיסמה חייבת להכיל לפחות 6 תווים, אות גדולה, אות קטנה וספרה");
                return;
            }

            if (password != confirmPassword)
            {
                ShowError("הסיסמאות אינן תואמות");
                return;
            }

            btnRegister.IsEnabled = false;

            try
            {
                PersonList people = await service.GetAllPerson();

                if (IsEmailExists(people, email))
                {
                    ShowError("כתובת האימייל כבר קיימת במערכת");
                    return;
                }

                Person newPerson = new Person();
                newPerson.FirstName = firstName;
                newPerson.LastName = lastName;
                newPerson.Email = email;
                newPerson.PhoneNumber = phone;
                newPerson.Pass = password;

                int insertedId = await service.InsertPerson(newPerson);

                if (insertedId <= 0)
                {
                    ShowError("שגיאה בשמירת המשתמש בשרת");
                    return;
                }

                ShowSuccess("שלום " + newPerson.FirstName + " " + newPerson.LastName + ", נרשמת בהצלחה!");
                //NavigateByRole(newPerson, role);
            }
            catch (Exception ex)
            {
                ShowError("שגיאה בחיבור לשרת: " + ex.Message);
            }
            finally
            {
                btnRegister.IsEnabled = true;
            }
        }

        //private void NavigateByRole(Person person, string role)
        //{
        //    if (NavigationService == null)
        //    {
        //        return;
        //    }

        //    if (role == "מורה")
        //    {
        //        NavigationService.Navigate(new TeacherHomePage(person));
        //    }
        //    else
        //    {
        //        NavigationService.Navigate(new StudentHomePage(person));
        //    }
        //}

        private bool IsEmailExists(PersonList people, string email)
        {
            if (people == null)
            {
                return false;
            }

            foreach (Person person in people)
            {
                if (person.Email != null &&
                    person.Email.Trim().Equals(email, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private void BackToLogin_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null && NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
            else if (NavigationService != null)
            {
                NavigationService.Navigate(new LoginPage());
            }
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
    }
}