using MySql.Data.MySqlClient;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PMapp
{
    public class UnitForm : Form
    {
        // إضافة مستخدم
        private Label lblNewUser;
        private TextBox txtNewUser;
        private Button btnRegister;

        // معلومات المستخدم
        private Label lblUsernameStatic;
        private Label lblUsernameValue;
        private Label lblPasswordStatic;
        private Label lblPasswordValue;

        // إزالة وحدة
        private Label lblRemoveUnit;
        private ComboBox cmbRemoveUnit;
        private Button btnRemove;

        public UnitForm()
        {
            this.Text = "إدارة الوحدات";
            this.Size = new Size(500, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Font = new Font("Segoe UI", 11);
            this.Icon = AppIconsHelper.appIco;

            FlowLayoutPanel mainLayout = new FlowLayoutPanel();
            mainLayout.Dock = DockStyle.Fill;
            mainLayout.FlowDirection = FlowDirection.TopDown;
            mainLayout.Padding = new Padding(20);
            mainLayout.AutoScroll = true;

            // ======== إضافة مستخدم ========
            Panel addUserPanel = new Panel { AutoSize = true, Dock = DockStyle.Top };

            // Label لفصل القسم
            Label lblAddUnitSection = new Label
            {
                Text = "إضـافـة وحـدة",
                AutoSize = true,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(150, 0)
            };
            addUserPanel.Controls.Add(lblAddUnitSection);

            lblNewUser = new Label { Text = "اسم الوحدة:", AutoSize = true, TextAlign = ContentAlignment.MiddleRight };
            txtNewUser = new TextBox { Width = 200 };
            btnRegister = new Button { Text = "تسجيل", BackColor = Color.LightGreen, AutoSize = true, Margin = new Padding(0, 10, 0, 0) };
            btnRegister.Click += (s, e) =>
            {
                string unitName = txtNewUser.Text.Trim();

                if (string.IsNullOrEmpty(unitName))
                {
                    MessageBox.Show("⚠ يرجى إدخال اسم الوحدة قبل التسجيل.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string uCODE = "";
                Random rnd = new Random();

                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();

                    bool isUnique = false;
                    while (!isUnique)
                    {
                        uCODE = "U" + rnd.Next(1000, 10000).ToString();
                        string checkQuery = "SELECT COUNT(*) FROM UnitsUsers WHERE uCODE=@uCODE";
                        using (MySqlCommand cmd = new MySqlCommand(checkQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@uCODE", uCODE);
                            long count = (long)cmd.ExecuteScalar();
                            if (count == 0) isUnique = true;
                        }
                    }

                    string insertQuery = @"
            INSERT INTO UnitsUsers (uCODE, UnitName, Username, EntryCode, UserRole)
            VALUES (@uCODE, @UnitName, @LeaderUsername, @LeaderEntryCode, @LeaderRole),
                   (@uCODE, @UnitName, @SoldierUsername, @SoldierEntryCode, @SoldierRole)";

                    using (MySqlCommand cmd = new MySqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@uCODE", uCODE);
                        cmd.Parameters.AddWithValue("@UnitName", unitName);

                        // سجل القائد
                        string leaderUsername = $"Leader@{uCODE}";
                        string leaderEntryCode = $"{uCODE}@L";

                        cmd.Parameters.AddWithValue("@LeaderUsername", leaderUsername);
                        cmd.Parameters.AddWithValue("@LeaderEntryCode", leaderEntryCode);
                        cmd.Parameters.AddWithValue("@LeaderRole", "commander");

                        // سجل الجندي
                        string soldierUsername = $"Soldier@{uCODE}";
                        string soldierEntryCode = $"{uCODE}@S";

                        cmd.Parameters.AddWithValue("@SoldierUsername", soldierUsername);
                        cmd.Parameters.AddWithValue("@SoldierEntryCode", soldierEntryCode);
                        cmd.Parameters.AddWithValue("@SoldierRole", "soldier");

                        cmd.ExecuteNonQuery();

                        // بعد cmd.ExecuteNonQuery()
                        {
                            // تحديث Labels للقائد
                            lblUsernameValue.Text = leaderUsername;
                            lblPasswordValue.Text = leaderEntryCode;

                            // مسار الفولدر داخل مسار البرنامج
                            string folderPath = Path.Combine(Application.StartupPath, "بيانات تسجيل الدخول");

                            // إنشاء الفولدر إذا مش موجود
                            if (!Directory.Exists(folderPath))
                            {
                                Directory.CreateDirectory(folderPath);
                            }

                            // اسم الملف داخل الفولدر
                            string filePath = Path.Combine(folderPath, "اسم المستخدم وكلمة السر للوحدة.txt");

                            // نص البيانات المراد كتابتها
                            string textToSave = $"القائد\n" +
                                                $"------\n" +
                                                $"اسم المستخدم : {leaderUsername}\n" +
                                                $"كلمة السر     : {leaderEntryCode}\n\n" +
                                                $"العسكري (إضافة البيانات)\n" +
                                                $"------\n" +
                                                $"اسم المستخدم : {soldierUsername}\n" +
                                                $"كلمة السر     : {soldierEntryCode}\n" +
                                                $"---------------------------\n";

                            // كتابة البيانات في الملف (Append يعني لو الملف موجود يضيف فوق الموجود)
                            File.AppendAllText(filePath, textToSave);

                            MessageBox.Show($"✅ تم إضافة الوحدة '{unitName}' بنجاح.\nكود الوحدة: {uCODE}\n\nتم حفظ البيانات في الملف:\n{filePath}");
                            
                        }

                        // تحديث Labels بعد الإدخال
                        lblUsernameValue.Text = leaderUsername;       // نعرض اسم المستخدم للقائد
                        lblPasswordValue.Text = leaderEntryCode;      // نعرض EntryCode للقائد
                    }

                    MessageBox.Show($"✅ تم إضافة الوحدة '{unitName}' بنجاح.\nكود الوحدة: {uCODE}");
                    //this.Close();
                    
                }
            };



            addUserPanel.Controls.Add(lblNewUser);
            addUserPanel.Controls.Add(txtNewUser);
            addUserPanel.Controls.Add(btnRegister);

            lblNewUser.Location = new Point(250, 30);
            txtNewUser.Location = new Point(50, 30);
            btnRegister.Location = new Point(50, 65);

            mainLayout.Controls.Add(addUserPanel);

            // ======== معلومات المستخدم ========
            
            Panel userInfoPanel = new Panel { AutoSize = true, Dock = DockStyle.Top, Margin = new Padding(0, 20, 0, 0) };

            lblUsernameStatic = new Label { Text = "اسم المستخدم:", AutoSize = true, Location = new Point(250, 0) };
            lblUsernameValue = new Label {  AutoSize = true, Location = new Point(50, 0), ForeColor = Color.Blue };

            lblPasswordStatic = new Label { Text = "كلمة السر:", AutoSize = true, Location = new Point(250, 30) };
            lblPasswordValue = new Label {  AutoSize = true, Location = new Point(50, 30), ForeColor = Color.DarkRed };

            

            userInfoPanel.Controls.Add(lblUsernameStatic);
            userInfoPanel.Controls.Add(lblUsernameValue);
            userInfoPanel.Controls.Add(lblPasswordStatic);
            userInfoPanel.Controls.Add(lblPasswordValue);

            mainLayout.Controls.Add(userInfoPanel);

            // ======== إزالة وحدة ========
            Panel removePanel = new Panel { AutoSize = true, Dock = DockStyle.Top, Margin = new Padding(0, 30, 0, 0) };

            // Label لفصل القسم
            Label lblRemoveUnitSection = new Label
            {
                Text = "إزالـة وحـدة",
                AutoSize = true,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(150, 0)
            };
            removePanel.Controls.Add(lblRemoveUnitSection);

            lblRemoveUnit = new Label { Text = "الوحدة المراد إزالتها:", AutoSize = true, Location = new Point(250, 30) };
            cmbRemoveUnit = new ComboBox { Width = 200, Location = new Point(50, 30), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRemoveUnit.Items.AddRange(new string[] { "المجموعة", "الكتيبة", "المستودع" });
            btnRemove = new Button { Text = "إزالة", BackColor = Color.LightCoral, AutoSize = true, Location = new Point(50, 70) };
            btnRemove.Click += (s, e) =>
            {

            };

            removePanel.Controls.Add(lblRemoveUnit);
            removePanel.Controls.Add(cmbRemoveUnit);
            removePanel.Controls.Add(btnRemove);

            mainLayout.Controls.Add(removePanel);

            this.Controls.Add(mainLayout);
        }

    }
}
