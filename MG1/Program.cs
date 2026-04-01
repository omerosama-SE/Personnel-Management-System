

namespace PMapp
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        //[STAThread]
        //static void Main()
        //{
        //    // To customize application configuration such as set high DPI settings or default font,
        //    // see https://aka.ms/applicationconfiguration.
        
        //    //using (LoginForm login = new LoginForm())
        //    //{
        //    //    if (login.ShowDialog() == DialogResult.OK)
        //    //    {

        //    //        if (login.userRole == "commander")
        //    //            Application.Run(new Dashboard());
        //    //        else
        //    //        {
        //    //            Application.Run(new Entries());
        //    //        }
        //    //    }
        //    //    else
        //    //    {
        //    //        Application.Exit();
        //    //    }
        //    //}


        //}

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using (DBconn config = new DBconn())
            {
                if (config.ShowDialog() == DialogResult.OK)  // بعد ما يدوس OK
                {
                    Application.Run(new LoginForm()); // هنا يبقى اللوجين هو MainForm
                }
            }

            //Application.Run(new Units());
        }
    }
}