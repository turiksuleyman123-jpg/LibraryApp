using System;

namespace DvaDebilaEtoSila
{
    
    internal static class Program
    {
        static void apprun()
        {

            try
            {
                Application.Run(new LogInForm());
            }
            catch (Exception ex)
            {
                apprun();
            }
        }
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            //AdminUserForm form1 = new AdminUserForm();
            //form1.Show();
            //RegisterForm form2 = new RegisterForm();
            //form2.Show();
            apprun();
        }
    }
}