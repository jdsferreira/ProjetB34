using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using Timesheet_II.model;
using System.Text.Json;

namespace Timesheet_II
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        App()
        {
            Login login = new Login();
            login.ShowDialog();
        }
    }
}
