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

                // Create indexes before showing the application.
                //db.CreateIndexesAsync().GetAwaiter().GetResult();

                //EmailService emailService = new EmailService();

                //EmailVerificationService verificationService = new EmailVerificationService(db, emailService);

                //AuthenticatorService authService = new AuthenticatorService(db, verificationService);

                ServiceHelper services = new ServiceHelper(db);

                //RegistrationForm registrationForm = new RegistrationForm(services);
                //LoginForm loginForm = new LoginForm(services, registrationForm);

                FormNavigator navigator = new FormNavigator(services);


                //Application.Run(navigator.RegistrationForm);
                //Application.Run(navigator.AdminDashboard);
                //Application.Run(navigator.UserDashboard);
                Application.Run(navigator.LoginForm);

                //Test Form UI
                //Application.Run(new VerifyEmailForm(services, "a", "b", "c"));
                //Application.Run(new LoginForm(services));
                //Application.Run(new AdminDashboardForm("admin", "12345678", true, services, loginForm));
                //Application.Run(new AdminDashboardContent());
                //Application.Run(new UserDashboardForm());



            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Startup Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
