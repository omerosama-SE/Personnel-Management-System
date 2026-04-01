using Org.BouncyCastle.Pqc.Crypto.Frodo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PMapp
{
    public partial class RecordAbsenceForm : Form
    {
        // Public properties to get selected date and hour
        //public DateTime SelectedDate { get; private set; }
        //public string SelectedHour { get; private set; }

        // Controls
        private Label lblInfo, lblYear, lblMonth, lblDay, lblHour;
        private TextBox txtYear, txtMonth, txtDay, txtHour;
        private Button btnRegister;

        private Form parentForm;

        public RecordAbsenceForm(Form frm)
        {
            InitializeComponent();

            this.Text = "تسجيل العودة";
            this.Size = new Size(350, 250);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            parentForm = frm;

            // Info label
            lblInfo = new Label()
            {
                Text = "تـاريـخ / سـعـت الـعـودة",
                Location = new Point(100, 10),
                Size = new Size(300, 25),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            this.Controls.Add(lblInfo);

            // Year
            lblYear = new Label() { Text = ": سـنـة", Location = new Point(220, 50), Size = new Size(60, 25),Font = new Font ("segoe ui",12) };
            txtYear = new TextBox() { Location = new Point(100, 50), Width = 100 };
            this.Controls.Add(lblYear);
            this.Controls.Add(txtYear);

            // Month
            lblMonth = new Label() { Text = ": شـهـر", Location = new Point(220, 80), Size = new Size(60, 25), Font = new Font("segoe ui", 12) };
            txtMonth = new TextBox() { Location = new Point(100, 80), Width = 100 };
            this.Controls.Add(lblMonth);
            this.Controls.Add(txtMonth);

            // Day
            lblDay = new Label() { Text = ": يـوم", Location = new Point(220, 110), Size = new Size(60, 25), Font = new Font("segoe ui", 12) };
            txtDay = new TextBox() { Location = new Point(100, 110), Width = 100 };
            this.Controls.Add(lblDay);
            this.Controls.Add(txtDay);

            // Hour
            lblHour = new Label() { Text = ": سـعـت", Location = new Point(220, 140), Size = new Size(60, 25), Font = new Font("segoe ui", 12) };
            txtHour = new TextBox() { Location = new Point(100, 140), Width = 100, MaxLength = 4 };
            this.Controls.Add(lblHour);
            this.Controls.Add(txtHour);

            // Register button
            btnRegister = new Button()
            {
                Text = "تسجيل",
                Location = new Point(100, 175),
                Size = new Size(150, 30),
                 Font = new Font("segoe ui", 12)
            };
            btnRegister.Click += BtnRegister_Click;
            this.Controls.Add(btnRegister);
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            // Validate inputs
            if (!int.TryParse(txtYear.Text, out int year) || year < 1900 || year > 2100)
            {
                MessageBox.Show("الرجاء إدخال سنة صحيحة بين 1900 و 2100", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtMonth.Text, out int month) || month < 1 || month > 12)
            {
                MessageBox.Show("الرجاء إدخال شهر صحيح بين 1 و 12", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtDay.Text, out int day) || day < 1 || day > DateTime.DaysInMonth(year, month))
            {
                MessageBox.Show($"الرجاء إدخال يوم صحيح بين 1 و {DateTime.DaysInMonth(year, month)}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtHour.Text, out int hour) || hour < 0 || hour > 2359)
            {
                MessageBox.Show("الرجاء إدخال ساعة صحيحة بصيغة 24h (مثال: 0900, 1400)", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Set properties
            GlobalVars.ComeAfterAbsenceDate = new DateTime(year, month, day);
            GlobalVars.AbsenceHour = txtHour.Text.PadLeft(4, '0'); // ensures 4 digits

            this.DialogResult = DialogResult.OK;
            this.Close();

            parentForm.DialogResult = DialogResult.OK;
            parentForm.Close();
        }
    }
}
