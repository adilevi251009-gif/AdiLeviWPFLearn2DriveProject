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
    /// <summary>
    /// Interaction logic for StudentHomePage.xaml
    /// </summary>
    public partial class StudentHomePage : Page
    {
        private Student currentStudent;
        public StudentHomePage(Student student)
        {
            InitializeComponent();
            currentStudent = student;
            txtWelcome.Text = $"שלום, {currentStudent.FirstName} {currentStudent.LastName}";
        }
    }
}