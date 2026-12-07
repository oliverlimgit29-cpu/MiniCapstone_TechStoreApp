using MiniCapstone_TechStoreApp.DatabaseMongoDB;
using MiniCapstone_TechStoreApp.Helper;
using MiniCapstone_TechStoreApp.FormsUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniCapstone_TechStoreApp
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {   
                MongoDBConnector db = new MongoDBConnector();
                ServiceHelper services = new ServiceHelper(db);
                FormNavigator navigator = new FormNavigator(services);

                //Application.Run(navigator.RegistrationForm);
                Application.Run(navigator.AdminDashboard);
                //Application.Run(navigator.UserDashboard);
                //Application.Run(navigator.LoginForm);
                //Application.Run(new VerifyEmailForm(services, navigator));
                //Application.Run(new ChangePasswordForm());
                //Application.Run(new UserProfile());
                //Application.Run(navigator.UserCart());


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Startup Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
