using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PMapp
{
    public partial class Units : Form
    {
        public Units()
        {
            InitializeComponent();

            // 🔹 Form settings
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.Text = "وحدات إدارة الوقود";
            this.Icon = AppIconsHelper.appIco;

            // 🔹 Load app icons from DB
            Dictionary<string, Image> appIcons = new Dictionary<string, Image>();
            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT IconName, IconImg FROM AppIcons";
                    using (var cmd = new MySqlCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string iconName = reader["IconName"].ToString();
                            byte[] imgBytes = (byte[])reader["IconImg"];
                            using (MemoryStream ms = new MemoryStream(imgBytes))
                            {
                                Image iconImage = Image.FromStream(ms);
                                appIcons[iconName] = iconImage;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء تحميل أيقونات التطبيق: " + ex.Message);
            }

            // 🔹 Labels
            Label lbl1 = new Label
            {
                Text = "وحدات ومستودعات الوقود",
                Location = new Point(200, 12),
                AutoSize = true,
                RightToLeft = RightToLeft.Yes,
                Font = new Font("PT Bold Heading", 16)
            };
            this.Controls.Add(lbl1);

            Label lbl2 = new Label
            {
                Text = "اختر الوحدة :",
                Location = new Point(450, 100),
                AutoSize = true,
                RightToLeft = RightToLeft.Yes,
                Font = new Font("PT Bold Heading", 14)
            };
            this.Controls.Add(lbl2);

            // 🔹 ComboBox for units
            ComboBox comboBox = new ComboBox
            {
                Location = new Point(150, 105),
                Size = new Size(300, 30),
                RightToLeft = RightToLeft.Yes,
                Font = new Font("Arial", 12, FontStyle.Bold),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            this.Controls.Add(comboBox);

            // 🔹 Load units from DB into ComboBox
            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT UnitId, UnitName FROM units ORDER BY UnitName";
                    using (var cmd = new MySqlCommand(query, conn))
                    using (var adapter = new MySqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        comboBox.DataSource = dt;
                        comboBox.DisplayMember = "UnitName";
                        comboBox.ValueMember = "UnitId";
                        comboBox.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء تحميل الوحدات: " + ex.Message);
            }

            // 🔹 OK Button
            Button btnOk = new Button
            {
                Text = "بحث",
                Location = new Point(30, 100),
                Size = new Size(100, 30),
                Font = new Font("Arial", 14, FontStyle.Bold)
            };
            this.Controls.Add(btnOk);

            // 🔹 PictureBox for badge
            if (appIcons.ContainsKey("badge"))
            {
                PictureBox pictureBox1 = new PictureBox
                {
                    BackColor = Color.Transparent,
                    BackgroundImage = appIcons["badge"],
                    BackgroundImageLayout = ImageLayout.Center,
                    Location = new Point(0, 1),
                    Name = "pictureBox1",
                    Size = new Size(130, 101),
                    TabIndex = 7,
                    TabStop = false
                };
                this.Controls.Add(pictureBox1);
            }

            // 🔹 Button click handler
            btnOk.Click += (s, e) =>
            {
                if (comboBox.SelectedValue == null)
                {
                    MessageBox.Show("من فضلك اختر وحدة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Set the selected UnitId globally
                GlobalVars.activeIndex = Convert.ToInt32(comboBox.SelectedValue);
                GlobalVars.activeUnitName = comboBox.Text;

                
                try
                {
                    using (var conn = DbConnection.GetConnection())
                    {
                        conn.Open();
                        string statsQuery = @"
                    SELECT 
                        UnitName,
                        COUNT(*) AS TotalCount,
                        SUM(CASE WHEN ExistOrNotExist = 'موجود' THEN 1 ELSE 0 END) AS TotalPresent,
                        SUM(CASE WHEN ExistOrNotExist = 'خارج' THEN 1 ELSE 0 END) AS TotalAbsent
                    FROM Person
                    WHERE UnitId = @unitId
                    GROUP BY UnitName";
                        using (var cmd = new MySqlCommand(statsQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@unitId", GlobalVars.activeIndex);
                            using (var reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    string unit = reader["UnitName"].ToString();
                                    int total = Convert.ToInt32(reader["TotalCount"]);
                                    int totalPresent = Convert.ToInt32(reader["TotalPresent"]);
                                    int totalAbsent = Convert.ToInt32(reader["TotalAbsent"]);

                                    switch (unit)
                                    {
                                        case "المجموعة":
                                            GlobalVars.mgTot = total;
                                            GlobalVars.mgExi = totalPresent;
                                            GlobalVars.mgAbs = totalAbsent;
                                            break;
                                        case "الكتيبة":
                                            GlobalVars.ktTot = total;
                                            GlobalVars.ktExi = totalPresent;
                                            GlobalVars.ktAbs = totalAbsent;
                                            break;
                                        case "المستودع":
                                            GlobalVars.msTot = total;
                                            GlobalVars.msExi = totalPresent;
                                            GlobalVars.msAbs = totalAbsent;
                                            break;
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("خطأ أثناء تحميل الإحصائيات: " + ex.Message);
                }

                // Close current form and open dashboard
                this.Hide();
                HighResDashboard dash = new HighResDashboard();
                dash.ShowDialog();
                this.Close();
            };
        }


        private void LoadUnitsIntoComboBox(ComboBox combo)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string query = "SELECT UnitId, UnitName FROM units ORDER BY UnitId;";

                using (var cmd = new MySqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    combo.Items.Clear(); // مسح أي عناصر قديمة

                    while (reader.Read())
                    {
                        string unitName = reader["UnitName"].ToString();
                        if (!string.IsNullOrWhiteSpace(unitName))
                        {
                            combo.Items.Add(unitName); // ببساطة نضيف الاسم
                        }
                    }

                    combo.SelectedIndex = -1; // يبدأ فارغ
                }
            }
        }
    }
}
