namespace CourseRegistrationSystem;
internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        try
        {
            Database.Initialize();
            while (true)
            {
                using var login = new LoginForm();
                if (login.ShowDialog() != DialogResult.OK) return;
                using var main = new MainForm();
                Application.Run(main);
                if (!main.SignOut) return;
            }
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "University Management", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }
}
