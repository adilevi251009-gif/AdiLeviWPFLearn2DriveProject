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
    public partial class ManagerHomePage : Page
    {
        private Person currentManager;

        public ManagerHomePage(Person manager)
        {
            InitializeComponent();
            currentManager = manager;
            txtWelcome.Text = $"שלום, {currentManager.FirstName} {currentManager.LastName}";
        }
    }
}
