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

        //        private static readonly Regex PhoneRegex =
        //        new Regex(@"^05\d{8}$", RegexOptions.Compiled);

        //        private static readonly Regex EmailRegex =
        //            new Regex(@"^[\w.-]+@[\w.-]+\.[a-zA-Z]{3,}$", RegexOptions.Compiled);

        //        private static readonly Regex PasswordRegex =
        //            new Regex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{6,}$", RegexOptions.Compiled);

        //        public RegisterPage()
        //        {
        //            InitializeComponent();
        //        }

        //        private async void Register_Click(object sender, RoutedEventArgs e)
        //        {
        //            HideError();

        //            string firstName = txtFirstName.Text.Trim();
        //            string lastName = txtLastName.Text.Trim();
        //            string phoneNumber = txtPhoneNumber.Text.Trim();
        //            string email = txtEmail.Text.Trim();
        //            string password = txtPassword.Password.Trim();
        //            string confirmPassword = txtConfirmPassword.Password.Trim();

        //            if (string.IsNullOrWhiteSpace(firstName) ||
        //                string.IsNullOrWhiteSpace(lastName) ||
        //                string.IsNullOrWhiteSpace(phoneNumber) ||
        //                string.IsNullOrWhiteSpace(email) ||
        //                string.IsNullOrWhiteSpace(password) ||
        //                string.IsNullOrWhiteSpace(confirmPassword))
        //            {
        //                ShowError("יש למלא את כל השדות");
        //                return;
        //            }

        //            if (firstName.Length < 2 || lastName.Length < 2)
        //            {
        //                ShowError("שם פרטי ושם משפחה חייבים להכיל לפחות 2 תווים");
        //                return;
        //            }

        //            if (!PhoneRegex.IsMatch(phoneNumber))
        //            {
        //                ShowError("מספר הטלפון חייב להתחיל ב-05 ולהכיל 10 ספרות");
        //                return;
        //            }

        //            if (!EmailRegex.IsMatch(email))
        //            {
        //                ShowError("כתובת האימייל אינה תקינה");
        //                return;
        //            }

        //            if (!PasswordRegex.IsMatch(password))
        //            {
        //                ShowError("הסיסמה חייבת להכיל לפחות 6 תווים, אות גדולה, אות קטנה וספרה");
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

        //                Student newStudent = new Student();

        //                // מכיוון ש-Student יורש מ-Person, אפשר להכניס אליו את כל הנתונים הרגילים:
        //                newStudent.FirstName = firstName;
        //                newStudent.LastName = lastName;
        //                newStudent.Email = email;
        //                newStudent.PhoneNumber = phoneNumber;
        //                newStudent.Pass = password;

        //                // אפשר גם לאתחל נתונים שייחודיים רק לתלמיד (אופציונלי):
        //                newStudent.StartDate = DateTime.Now; // תאריך הצטרפות להיום

        //                // 2. שליחת התלמיד לשרת. 
        //                // שימי לב: את צריכה לוודא שיש לך פונקציה InsertStudent ב-ApiService שמקבלת Student
        //                int insertedId = await service.InsertStudent(newStudent);

        //                if (insertedId <= 0)
        //                {
        //                    ShowError("שגיאה בשמירת התלמיד בשרת");
        //                    return;
        //                }

        //                ShowSuccess("שלום " + newStudent.FirstName + " " + newStudent.LastName + ", נרשמת בהצלחה!");

        //                //// 3. מעבר ישיר לדף תלמיד עם האובייקט החדש שיצרנו
        //                //if (NavigationService != null)
        //                //{
        //                //    NavigationService.Navigate(new StudentHomePage(newStudent));
        //                //}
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

        //        //private void NavigateByRole(Person person, string role)
        //        //{
        //        //    if (NavigationService == null)
        //        //    {
        //        //        return;
        //        //    }

        //        //    if (role == "מורה")
        //        //    {
        //        //        NavigationService.Navigate(new TeacherHomePage(person));
        //        //    }
        //        //    else
        //        //    {
        //        //        NavigationService.Navigate(new StudentHomePage(person));
        //        //    }
        //        //}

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
        //        ApiService service = new ApiService();

        //        // להחליף ב-Id האמיתי שיצרת במסד הנתונים
        //        private const int DefaultStatusId = 1;        // סטטוס "פעיל" בטבלת Status
        //        private const int PlaceholderTeacherId = 63;  // ה-Id של המורה הפיקטיבי בטבלת Teacher

        //        private static readonly Regex PhoneRegex =
        //            new Regex(@"^05\d{8}$", RegexOptions.Compiled);

        //        private static readonly Regex EmailRegex =
        //            new Regex(@"^[\w.-]+@[\w.-]+\.[a-zA-Z]{3,}$", RegexOptions.Compiled);

        //        private static readonly Regex PasswordRegex =
        //            new Regex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{6,}$", RegexOptions.Compiled);

        //        public RegisterPage()
        //        {
        //            InitializeComponent();
        //        }

        //        private async void Register_Click(object sender, RoutedEventArgs e)
        //        {
        //            HideError();

        //            string firstName = txtFirstName.Text.Trim();
        //            string lastName = txtLastName.Text.Trim();
        //            string phoneNumber = txtPhoneNumber.Text.Trim();
        //            DateTime? birthDate = dpBirthDate.SelectedDate;
        //            string email = txtEmail.Text.Trim();
        //            string password = txtPassword.Password.Trim();
        //            string confirmPassword = txtConfirmPassword.Password.Trim();

        //            if (string.IsNullOrWhiteSpace(firstName) ||
        //                string.IsNullOrWhiteSpace(lastName) ||
        //                string.IsNullOrWhiteSpace(phoneNumber) ||
        //                !birthDate.HasValue ||
        //                string.IsNullOrWhiteSpace(email) ||
        //                string.IsNullOrWhiteSpace(password) ||
        //                string.IsNullOrWhiteSpace(confirmPassword))
        //            {
        //                ShowError("יש למלא את כל השדות");
        //                return;
        //            }

        //            if (firstName.Length < 2 || lastName.Length < 2)
        //            {
        //                ShowError("שם פרטי ושם משפחה חייבים להכיל לפחות 2 תווים");
        //                return;
        //            }

        //            if (!PhoneRegex.IsMatch(phoneNumber))
        //            {
        //                ShowError("מספר הטלפון חייב להתחיל ב-05 ולהכיל 10 ספרות");
        //                return;
        //            }

        //            if (birthDate.Value.Date >= DateTime.Today)
        //            {
        //                ShowError("תאריך הלידה חייב להיות תאריך בעבר");
        //                return;
        //            }

        //            if (!EmailRegex.IsMatch(email))
        //            {
        //                ShowError("כתובת האימייל אינה תקינה");
        //                return;
        //            }

        //            if (!PasswordRegex.IsMatch(password))
        //            {
        //                ShowError("הסיסמה חייבת להכיל לפחות 6 תווים, אות גדולה, אות קטנה וספרה");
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

        //                // שליפת הסטטוס והמורה הפיקטיבי המלאים מהשרת
        //                StatusList statuses = await service.GetAllStatus();
        //                Status defaultStatus = statuses != null ? statuses.Find(s => s.Id == DefaultStatusId) : null;

        //                if (defaultStatus == null)
        //                {
        //                    ShowError("לא נמצא סטטוס ברירת מחדל (Id=" + DefaultStatusId + ") במערכת");
        //                    return;
        //                }

        //                TeacherList teachers = await service.GetAllTeacher();
        //                Teacher placeholderTeacher = teachers != null ? teachers.Find(t => t.Id == PlaceholderTeacherId) : null;

        //                if (placeholderTeacher == null)
        //                {
        //                    ShowError("לא נמצא מורה פיקטיבי (Id=" + PlaceholderTeacherId + ") במערכת");
        //                    return;
        //                }

        //                // יצירת התלמיד עם כל שדות Person וכל שדות Student
        //                Student newStudent = new Student
        //                {
        //                    FirstName = firstName,
        //                    LastName = lastName,
        //                    Email = email,
        //                    PhoneNumber = phoneNumber,
        //                    Pass = password,

        //                    StartDate = DateTime.Today,
        //                    BirthDate = birthDate.Value.Date,
        //                    Status = defaultStatus,
        //                    IdTeacher = placeholderTeacher
        //                };

        //                int insertedId = await service.InsertStudent(newStudent);

        //                if (insertedId <= 0)
        //                {
        //                    ShowError("שגיאה בשמירת התלמיד בשרת");
        //                    return;
        //                }

        //                newStudent.Id = insertedId;

        //                ShowSuccess("שלום " + newStudent.FirstName + " " + newStudent.LastName + ", נרשמת בהצלחה!");

        //                //if (NavigationService != null)
        //                //{
        //                //    NavigationService.Navigate(new StudentHomePage(newStudent));
        //                //}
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

        private const int DefaultStatusId = 1;
        private const int PlaceholderTeacherId = 63;
        private const int MinimumAgeYears = 16;
        private const int MinimumAdditionalMonths = 6;

        private static readonly Regex NameRegex = new Regex(@"^[\u0590-\u05FFa-zA-Z]+(?:[ -][\u0590-\u05FFa-zA-Z]+)*$", RegexOptions.Compiled);

        private static readonly Regex PhoneRegex = new Regex(@"^05\d{8}$", RegexOptions.Compiled);

        private static readonly Regex EmailRegex = new Regex(@"^[\w.-]+@[\w.-]+\.[a-zA-Z]{3,}$", RegexOptions.Compiled);

        private static readonly Regex PasswordRegex = new Regex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{6,}$", RegexOptions.Compiled);

        public RegisterPage()
        {
            InitializeComponent();
        }

        private async void Register_Click(object sender, RoutedEventArgs e)
        {
            HideError();

            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string phoneNumber = txtPhoneNumber.Text.Trim();
            DateTime? birthDate = dpBirthDate.SelectedDate;
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Password.Trim();
            string confirmPassword = txtConfirmPassword.Password.Trim();

            if (string.IsNullOrWhiteSpace(firstName) ||
                string.IsNullOrWhiteSpace(lastName) ||
                string.IsNullOrWhiteSpace(phoneNumber) ||
                !birthDate.HasValue ||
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
            if (!NameRegex.IsMatch(firstName) || !NameRegex.IsMatch(lastName))
            {
                ShowError("שם פרטי ושם משפחה יכולים להכיל אותיות בלבד");
                return;
            }

            if (!PhoneRegex.IsMatch(phoneNumber))
            {
                ShowError("מספר הטלפון חייב להתחיל ב-05 ולהכיל 10 ספרות");
                return;
            }

            if (birthDate.Value.Date >= DateTime.Today)
            {
                ShowError("תאריך הלידה חייב להיות תאריך בעבר");
                return;
            }

            if (!IsAtLeastMinimumAge(birthDate.Value.Date, out DateTime eligibleDate))
            {
                ShowError($"ההרשמה מותרת מגיל 16.5 ומעלה בלבד. תהיה זכאי להירשם החל מתאריך {eligibleDate:dd/MM/yyyy}");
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

                StatusList statuses = await service.GetAllStatus();
                Status defaultStatus = statuses != null ? statuses.Find(s => s.Id == DefaultStatusId) : null;

                if (defaultStatus == null)
                {
                    ShowError("לא נמצא סטטוס ברירת מחדל (Id=" + DefaultStatusId + ") במערכת");
                    return;
                }

                TeacherList teachers = await service.GetAllTeacher();
                Teacher placeholderTeacher = teachers != null ? teachers.Find(t => t.Id == PlaceholderTeacherId) : null;

                if (placeholderTeacher == null)
                {
                    ShowError("לא נמצא מורה פיקטיבי (Id=" + PlaceholderTeacherId + ") במערכת");
                    return;
                }

                Student newStudent = new Student
                {
                    FirstName = firstName,
                    LastName = lastName,
                    Email = email,
                    PhoneNumber = phoneNumber,
                    Pass = password,

                    StartDate = DateTime.Today,
                    BirthDate = birthDate.Value.Date,
                    Status = defaultStatus,
                    IdTeacher = placeholderTeacher
                };

                int insertedId = await service.InsertStudent(newStudent);

                if (insertedId <= 0)
                {
                    ShowError("שגיאה בשמירת התלמיד בשרת");
                    return;
                }

                newStudent.Id = insertedId;

                ShowSuccess("שלום " + newStudent.FirstName + " " + newStudent.LastName + ", נרשמת בהצלחה!");

                //if (NavigationService != null)
                //{
                //    NavigationService.Navigate(new StudentHomePage(newStudent));
                //}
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

        private bool IsAtLeastMinimumAge(DateTime birthDate, out DateTime eligibleDate)
        {
            eligibleDate = birthDate.Date
                .AddYears(MinimumAgeYears)
                .AddMonths(MinimumAdditionalMonths);

            return DateTime.Today >= eligibleDate;
        }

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