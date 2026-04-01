using MySql.Data.MySqlClient;
using Mysqlx.Session;
using System;
using static System.Windows.Forms.LinkLabel;



namespace PMapp
{

    public partial class LoginForm : Form
    {

        //public static int unitId { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
            this.Text = "تسجيل الدخول";
            this.Icon = AppIconsHelper.appIco;

            lnklbl1.LinkClicked += (s, e) =>
            {
                new UnitForm().ShowDialog();
            };

            CreateUnitsUsersTable();

            EnsureUnitCode();

        }

        private void CreateUnitsUsersTable()
        {
            string createTableQuery = @"
CREATE TABLE IF NOT EXISTS UnitsUsers (
    uCODE VARCHAR(10) NOT NULL,          
    UnitName VARCHAR(100) NOT NULL,      
    Username VARCHAR(50) NOT NULL,       
    EntryCode VARCHAR(255) NOT NULL,     
    UserRole VARCHAR(50) NOT NULL,       
    PRIMARY KEY (uCODE, UserRole)        
);";

            try
            {
                using (var conn = DbConnection.GetConnection()) // تأكد إنك عندك دالة GetConnection جاهزة
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(createTableQuery, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                //MessageBox.Show("✅ تم التأكد من وجود جدول UnitsUsers أو تم إنشاؤه بنجاح.");
            }
            catch (Exception ex)
            {
                //MessageBox.Show("❌ حدث خطأ أثناء إنشاء الجدول:\n" + ex.Message);
            }
        }

        public static void EnsureUnitCode()
        {
            string connStr = "Server=localhost;Database=alldb;Uid=root;Pwd=0202;";

            using (var conn = new MySqlConnection(connStr))
            {
                conn.Open();

                string[] tables = { "person", "judgement" };

                foreach (string table in tables)
                {
                    // Check if the UnitCode column exists
                    string checkColumnQuery = $@"
SELECT COUNT(*) 
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA = 'alldb' AND TABLE_NAME = '{table}' AND COLUMN_NAME = 'UnitCode';";

                    using (var cmdCheck = new MySqlCommand(checkColumnQuery, conn))
                    {
                        int columnExists = Convert.ToInt32(cmdCheck.ExecuteScalar());

                        if (columnExists == 0)
                        {
                            string addColumnQuery = $"ALTER TABLE {table} ADD COLUMN UnitCode VARCHAR(10) AFTER UnitId;";
                            using (var cmdAdd = new MySqlCommand(addColumnQuery, conn))
                            {
                                cmdAdd.ExecuteNonQuery();
                                Console.WriteLine($"Column 'UnitCode' added to {table}.");
                            }
                        }
                    }

                    // Update UnitCode for UnitId = 2
                    string updateQuery = $"UPDATE {table} SET UnitCode = 'U9267' WHERE UnitId = 2;";
                    using (var cmdUpdate = new MySqlCommand(updateQuery, conn))
                    {
                        int rowsAffected = cmdUpdate.ExecuteNonQuery();
                        Console.WriteLine($"{rowsAffected} rows updated in {table}.");
                    }
                }
            }
        }

        private void AddRanks()
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                string query = "INSERT INTO MilitaryRank (RankName, RankImage) VALUES (@name, @img)";

                string[] ranks = new string[]
                {
        "جندي", "عريف", "رقيب", "رقيب أول", "مساعد", "مساعد أول",
        "ملازم", "ملازم أول", "نقيب", "رائد", "مقدم", "عقيد", "عميد"
                };

                foreach (string rank in ranks)
                {
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", rank);

                        // Load image (you'll need separate images per rank ideally)
                        byte[] imgBytes = File.ReadAllBytes($@"C:\Users\ITOMAR\Desktop\assets\all\{rank}.png");

                        cmd.Parameters.Add("@img", MySqlDbType.LongBlob).Value = imgBytes;

                        cmd.ExecuteNonQuery();
                    }
                }
            }



        }


        private void loginBtn_Click(object sender, EventArgs e)
        {
            ImportButton_Click(null, null);  // calls the import

            string username = txtbx1.Text.Trim();
            string password = txtbx2.Text.Trim();

            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                //username = "Soldier@U9267";
                //password = "U9267@S";

                //username = "Leader@U9267";
                //password = "U9267@L";

                // جلب بيانات المستخدم حسب اسم المستخدم وكلمة السر
                string userQuery = "SELECT UserRole, uCODE, UnitName FROM UnitsUsers WHERE Username=@username AND EntryCode=@password";

                using (var cmd = new MySqlCommand(userQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // حفظ معلومات المستخدم
                            GlobalVars.userRole = reader["UserRole"].ToString();
                            string unitCode = reader["uCODE"].ToString();
                            GlobalVars.activeCode = unitCode;

                            GlobalVars.activeUnitName = reader["UnitName"].ToString();
                        }
                        else
                        {
                            MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                }

                // استعلام لعدادات الوحدة حسب UnitCode
                string statsQuery = @"
SELECT 
    UnitName,
    COUNT(*) AS TotalCount,
    SUM(CASE WHEN ExistOrNotExist = 'موجود' THEN 1 ELSE 0 END) AS TotalPresent,
    SUM(CASE WHEN ExistOrNotExist = 'خارج' THEN 1 ELSE 0 END) AS TotalAbsent
FROM Person
WHERE UnitCode = @unitCode
GROUP BY UnitName;";

                using (var statsCmd = new MySqlCommand(statsQuery, conn))
                {
                    statsCmd.Parameters.AddWithValue("@unitCode", GlobalVars.activeCode);

                    using (var statsReader = statsCmd.ExecuteReader())
                    {
                        while (statsReader.Read())
                        {
                            string unit = statsReader["UnitName"].ToString();
                            int total = Convert.ToInt32(statsReader["TotalCount"]);
                            int totalPresent = Convert.ToInt32(statsReader["TotalPresent"]);
                            int totalAbsent = Convert.ToInt32(statsReader["TotalAbsent"]);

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

                

                // فتح الفورم المناسب حسب الدور
                this.Hide();
                if (GlobalVars.userRole == "commander")
                {
                    int screenWidth = Screen.PrimaryScreen.Bounds.Width;
                    if (screenWidth >= 1920)
                        new HighResDashboard().ShowDialog();
                    else
                        new LowResDashboard().ShowDialog();
                }
                else if (GlobalVars.userRole == "super")
                {
                    new Units().ShowDialog();
                }
                else
                {
                    new Entries().ShowDialog();
                }
                this.Close();
            }
        }



        public static void LoadStats(string unitCode)
        {
            // Reset counters
            GlobalVars.unitTotal = 0;
            GlobalVars.unitTotalExist = 0;
            GlobalVars.unitTotalNonExist = 0;
            GlobalVars.unitAverageSuccessPercentFit = 0; // إضافة متغير جديد للمتوسط العام
            GlobalVars.unitAverageSuccessPercentSht = 0;

            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                // 1️⃣ حساب العدادات لكل Identifier
                string statsQuery = @"
SELECT 
    Identifier,
    COUNT(*) AS TotalCount,
    SUM(CASE WHEN ExistOrNotExist = 'موجود' THEN 1 ELSE 0 END) AS TotalPresent,
    SUM(CASE WHEN ExistOrNotExist = 'خارج' THEN 1 ELSE 0 END) AS TotalAbsent
FROM Person
WHERE UnitCode = @unitCode
GROUP BY Identifier;";

                using (var statsCmd = new MySqlCommand(statsQuery, conn))
                {
                    statsCmd.Parameters.AddWithValue("@unitCode", unitCode);

                    using (var reader = statsCmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string identifier = reader["Identifier"].ToString();
                            int total = Convert.ToInt32(reader["TotalCount"]);
                            int present = Convert.ToInt32(reader["TotalPresent"]);
                            int absent = Convert.ToInt32(reader["TotalAbsent"]);

                            switch (identifier)
                            {
                                case "ضباط":
                                    GlobalVars.unitTotalA = total;
                                    GlobalVars.unitTotalExistA = present;
                                    GlobalVars.unitTotalNonExistA = absent;
                                    break;
                                case "صف":
                                    GlobalVars.unitTotalB = total;
                                    GlobalVars.unitTotalExistB = present;
                                    GlobalVars.unitTotalNonExistB = absent;
                                    break;
                                case "جنود":
                                    GlobalVars.unitTotalC = total;
                                    GlobalVars.unitTotalExistC = present;
                                    GlobalVars.unitTotalNonExistC = absent;
                                    break;
                            }

                            GlobalVars.unitTotal += total;
                            GlobalVars.unitTotalExist += present;
                            GlobalVars.unitTotalNonExist += absent;
                        }
                    }
                }

                // متوسط نسبة النجاح في fitTests
                string avgQueryFit = @"
SELECT 
    AVG(TestSuccessPercent) AS UnitAveragePercent
FROM (
    SELECT 
        TestDate,
        (SUM(CASE WHEN TotalPercent >= 50 THEN 1 ELSE 0 END) / COUNT(*)) * 100 AS TestSuccessPercent
    FROM fitTests f
    LEFT JOIN Person p ON f.PersonID = p.PersonID
    WHERE p.UnitCode = @unitCode
    GROUP BY TestDate
) AS TestStats;";

                using (var avgCmd = new MySqlCommand(avgQueryFit, conn))
                {
                    avgCmd.Parameters.AddWithValue("@unitCode", unitCode);

                    var result = avgCmd.ExecuteScalar();
                    GlobalVars.unitAverageSuccessPercentFit = (result != DBNull.Value) ? Convert.ToDouble(result) : 0;
                }

                // متوسط نسبة النجاح في shootingTests
                string avgQueryShoot = @"
SELECT 
    AVG(TestSuccessPercent) AS UnitAveragePercent
FROM (
    SELECT 
        TestDate,
        (SUM(CASE WHEN Score >= 1 THEN 1 ELSE 0 END) / COUNT(*) * 1.0) * 100 AS TestSuccessPercent
    FROM shootingTests s
    LEFT JOIN Person p ON s.PersonID = p.PersonID
    WHERE p.UnitCode = @unitCode
    GROUP BY TestDate
) AS TestStats;";

                using (var avgCmd = new MySqlCommand(avgQueryShoot, conn))
                {
                    avgCmd.Parameters.AddWithValue("@unitCode", unitCode);

                    var result = avgCmd.ExecuteScalar();
                    GlobalVars.unitAverageSuccessPercentSht = (result != DBNull.Value) ? Convert.ToDouble(result) : 0;
                }
            }
        }













        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtbx1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtbx2_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void lnklbl1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            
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


