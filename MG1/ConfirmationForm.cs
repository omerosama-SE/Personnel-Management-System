using System;
using System.Drawing;
using System.Windows.Forms;

namespace PMapp
{
    public partial class ConfirmationForm : Form
    {
        public int UserConfirmed { get; private set; } = -1;

        public enum MessageType
        {
            Info,      // Just "OK"
            Confirm    // "Yes / No"
        }

        public ConfirmationForm(string message, string yesText = "نعم", string noText = "لا", MessageType type = MessageType.Confirm,int width = 100)
        {
            InitializeComponent(); // required for WinForms designer

            // Form properties
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.Width = 400;
            this.Height = 180;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Icon = AppIconsHelper.appIco;
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = "التأكيد";

            // Message label
            Label lblMessage = new Label
            {
                Text = message,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            };
            this.Controls.Add(lblMessage);

            // Buttons panel
            FlowLayoutPanel panel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.RightToLeft,
                Dock = DockStyle.Bottom,
                Height = 60,
                Padding = new Padding(10)
            };
            this.Controls.Add(panel);

            // Buttons
            Button btnOk = new Button { Text = "تـمـام", Font  = new Font("Segoe UI", 12, FontStyle.Bold), Width = width, Height = 40 };
            btnOk.Click += (s, e) => { UserConfirmed = 1; this.DialogResult = DialogResult.OK; this.Close(); };

            Button btnYes = new Button { Text = yesText, Font = new Font("Segoe UI", 12, FontStyle.Bold), Width = width, Height = 40 };
            btnYes.Click += (s, e) => { UserConfirmed = 1; this.DialogResult = DialogResult.Yes; this.Close(); };

            Button btnNo = new Button { Text = noText, Font = new Font("Segoe UI", 12, FontStyle.Bold), Width = width, Height = 40 };
            btnNo.Click += (s, e) => { UserConfirmed = 2; this.DialogResult = DialogResult.No; this.Close(); };

            if (type == MessageType.Info)
                panel.Controls.Add(btnOk);
            else
            {
                panel.Controls.Add(btnNo);
                panel.Controls.Add(btnYes);
            }
        }

        /// <summary>
        /// Call the form in one line, like a normal MessageBox
        /// </summary>
        public static int Show(string message, string yesText = "نعم", string noText = "لا", int width = 100,MessageType type = MessageType.Confirm)
        {
            using (var form = new ConfirmationForm(message, yesText, noText, type,width))
            {
                form.ShowDialog();
                return form.UserConfirmed;
            }
        }
    }
}
