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
    public partial class TeacherHomePage : Page
    {
        private Teacher currentTeacher;
        public TeacherHomePage(Teacher teacher)
        {
            InitializeComponent();
            currentTeacher = teacher;
            txtWelcome.Text = $"שלום, {currentTeacher.FirstName} {currentTeacher.LastName}";
        }
    }
}