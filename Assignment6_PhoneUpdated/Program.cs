using System;
using System.Windows.Forms;

namespace Assignment6_PhoneUpdated
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Switch between EF Core and List
            IPersonDataSource ds = new PersonContextDataSource();
            //IPersonDataSource ds = new PersonListDataSource();

            Application.Run(new MainForm(ds));
        }
    }
}