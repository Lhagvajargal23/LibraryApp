namespace LibraryApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            while (true)
            {
                using (FormLogin login = new FormLogin())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                    {
                        break;
                    }
                }

                Form1 main = new Form1();
                Application.Run(main);

                if (!main.LoggedOut)
                {
                    break;
                }
            }
        }
    }
}