using PhoneManager.View;

namespace PhoneManager
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();


            FormPassword loginForm = new FormPassword();

            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new Form1(loginForm.MotDePasseSaisi));
            }
            else
            {
                Application.Exit();
            }
        }
    }
}