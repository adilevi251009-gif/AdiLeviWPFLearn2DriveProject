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
    public partial class StudentHomePage : Page
    {
        private Student currentStudent;

        // בנאי ריק 
        public StudentHomePage()
        {
            InitializeComponent();
            SetTimeBasedGreeting("תלמיד");
        }

        // בנאי שמופעל לאחר התחברות
        public StudentHomePage(Student student)
        {
            InitializeComponent();
            currentStudent = student;
            LoadStudentData();
        }

        private void LoadStudentData()
        {
            if (currentStudent != null)
            {
                SetTimeBasedGreeting(currentStudent.FirstName);
            }
        }

        private void SetTimeBasedGreeting(string firstName)
        {
            int hour = DateTime.Now.Hour;
            string greeting;

            if (hour >= 6 && hour < 12)
            {
                greeting = "בוקר טוב";
            }
            else if (hour >= 12 && hour < 16)
            {
                greeting = "צהריים טובים";
            }
            else if (hour >= 16 && hour < 18)
            {
                greeting = "אחר צהריים טובים";
            }
            else if (hour >= 18 && hour < 22)
            {
                greeting = "ערב טוב";
            }
            else
            {
                greeting = "לילה טוב";
            }

            txtGreeting.Text = $"{greeting}, {firstName}";
        }

        // --- אירועי לחיצה (כפתורים מרכזיים) ---
        private void Lessons_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("עובר לדף שיעורים...");
        }

        private void Payments_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("עובר לדף תשלומים...");
        }

        private void Escort_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("עובר לדף מלווה...");
        }

        private void Checklist_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("עובר לדף צ'קליסט...");
        }

        // --- אירועי לחיצה (סרגל ניווט תחתון) ---
        private void HomeNav_Click(object sender, RoutedEventArgs e)
        {
            // אנחנו כבר בדף הבית, אפשר לרענן או פשוט לא לעשות כלום
        }

        private void Teachers_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("עובר לדף מורים...");
            // NavigationService.Navigate(new TeachersPage());
        }

        private void Profile_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("עובר לדף פרופיל אישי...");
            // NavigationService.Navigate(new ProfilePage(currentStudent));
        }
    }
}