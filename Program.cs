namespace AutoTypeUtil2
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
            //Applies theme before the form is created
            Application.SetColorMode(Properties.Settings.Default.ColorMode switch
            {
                "Light" => SystemColorMode.Classic,
                "Dark" => SystemColorMode.Dark,
                _ => SystemColorMode.System
            });
            Application.Run(new AutoTypeUtilMain());
        }
    }
}