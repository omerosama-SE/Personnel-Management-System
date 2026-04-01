using System;
using System.Windows.Forms;

namespace PMapp
{
    public partial class DBconn : Form
    {
        public string ConnectionString { get; private set; }

        public DBconn()
        {
            InitializeComponent();
            CenterToParent();
            this.Width = 400;
            this.Height = 350;
            this.Text = "إعدادات قاعدة البيانات";
            this.Icon = AppIconsHelper.appIco;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            CenterToParent();

            // Server
            Label lblServer = new Label() { Text = "Server:", Top = 20, Left = 20, Width = 80 };
            TextBox txtServer = new TextBox() { Top = 20, Left = 120, Width = 200};
            txtServer.Text = "localhost";
            // Database
            Label lblDb = new Label() { Text = "Database:", Top = 60, Left = 20, Width = 80 };
            TextBox txtDb = new TextBox() { Top = 60, Left = 120, Width = 200};
            txtDb.Text = "alldb";
            // User
            Label lblUser = new Label() { Text = "User:", Top = 100, Left = 20, Width = 80 };
            TextBox txtUser = new TextBox() { Top = 100, Left = 120, Width = 200};
            txtUser.Text = "root";
            // Password
            Label lblPass = new Label() { Text = "Password:", Top = 140, Left = 20, Width = 80 };
            TextBox txtPass = new TextBox() { Top = 140, Left = 120, Width = 200, PasswordChar = '*'};
            txtPass.Text = "0202";
            // Manual Date
            Label lblDate = new Label() { Text = "Manual Date:", Top = 180, Left = 20, Width = 100 };
            DateTimePicker dtManualDate = new DateTimePicker()
            {
                Top = 180,
                Left = 120,
                Width = 200,
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Now
            };

            // OK Button
            Button btnOk = new Button() { Text = "OK", Top = 230, Left = 120, Width = 80 };
            btnOk.Click += (s, e) =>
            {
                ConnectionString = $"Server={txtServer.Text};Database={txtDb.Text};User Id={txtUser.Text};Password={txtPass.Text};";
                DbConnection.ConnectionString = ConnectionString;

                // Save manual date to global variable
                GlobalVars.manualDate = dtManualDate.Value;


                ImportButton_Click(null, null);  // calls the import
                //string batPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "setup_database.bat");

                //var psi = new System.Diagnostics.ProcessStartInfo()
                //{
                //    FileName = batPath,
                //    UseShellExecute = false,   // redirect required
                //    CreateNoWindow = true,     // hide CMD
                //    RedirectStandardOutput = true,
                //    RedirectStandardError = true,
                //    WorkingDirectory = AppDomain.CurrentDomain.BaseDirectory
                //};

                //using (var process = System.Diagnostics.Process.Start(psi))
                //{
                //    process.WaitForExit();
                //}


                this.DialogResult = DialogResult.OK;
                this.Close();
            };

            // Add controls
            this.Controls.Add(lblServer);
            this.Controls.Add(txtServer);
            this.Controls.Add(lblDb);
            this.Controls.Add(txtDb);
            this.Controls.Add(lblUser);
            this.Controls.Add(txtUser);
            this.Controls.Add(lblPass);
            this.Controls.Add(txtPass);
            this.Controls.Add(lblDate);
            this.Controls.Add(dtManualDate);
            this.Controls.Add(btnOk);
        }

        private void ImportButton_Click(object sender, EventArgs e)
        {
            string batPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "import.bat");

            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
            {
                FileName = batPath,
                UseShellExecute = false,  // مهم لتشغيل في الخلفية
                CreateNoWindow = true,    // يمنع ظهور نافذة CMD
                WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden
            });
        }
    }
}
