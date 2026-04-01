using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace PMapp
{
    public partial class search : Form
    {
        //public static string iD = "";
        DataGridView personDGV;
        Label lbl2;
        Label lbl1;
        Button RemovalBtn;

        public string SelectedPersonID { get; private set; }  
        public string selectedMethod { get; private set; }

        public search(string method = "")
        {
            InitializeComponent();
            selectedMethod = method;

            this.FormBorderStyle = FormBorderStyle.FixedSingle;  // Set the form border style to fixed single cannot be resized
            this.StartPosition = FormStartPosition.CenterParent; // Center the form on the parent
            this.MaximizeBox = false; // Disable maximize button in the title bar
            this.Text = GlobalVars.activeUnitName;
            this.Icon = AppIconsHelper.appIco;
            this.Load += search_Load;

            //Label lbl2 = new Label
            //{
            //    Text = "اكتب الاسم هنا :",
            //    Location = new Point(870, 15),
            //    Size = new Size(120, 25),
            //    RightToLeft = RightToLeft.Yes,
            //    Font = new Font("Segoe UI", 12),

            //};
            


            //Label lbl1 = new Label
            //{
            //    Text = "( اضغط علي الصف مرتين لاختيار الفرد )",
            //    Location = new Point(120, 15),
            //    Size = new Size(350, 25),
            //    RightToLeft = RightToLeft.Yes,
            //    Font = new Font("Segoe UI", 12),
            //};
           
            
        }

        private void search_Load(object sender, EventArgs e)
        {
            switch (selectedMethod)
            {
                case "":
                    GetPersons();
                    break;

                case "personRemoval":
                    GetPersonsToRemove();
                    break;

                case "breaks":
                    GetBreaks();
                    break;

                case "breaksRemove":
                    GetBreaksToRemove();
                    break;

                case "missions":
                    GetMissions();
                    break;
                
                case "missionsRemove":
                    GetMissionsToRemove();
                    break;
                case "missionsINRemove":
                    MissionINRemoval();
                    break;

                case "judge":
                    GetINJudgements();
                    break;
                case "judgeRemoval":
                    GetINJudgesToRemove();
                    break;

                case "judgeOUT":
                    GetOUTJudgements();
                    break;
                case "judgeOUTRemoval":
                    GetOUTJudgesToRemove();
                    break;

                case "absence":
                    RegisterAbsence();
                    break;

                case "things":
                    GetThings();
                    break;
                case "thingsRemoval":
                    GetThingsToRemove();
                    break;

                case "fit":
                    GetFitTests();
                    break;

                case "fitRemoval":
                    GetFitTestsToRemove();
                    break;

                case "shoot":
                    GetShootingTests();
                    break;
                case "shootRemoval":
                    GetShootingToRemove();
                    break;

                default:
                    break;
            }

        }

        private void GetPersons()
        {
            lbl2 = new Label();
            lbl2.Text = "اكتب الاسم هنا :";
            lbl2.Location = new Point(870, 15);
            lbl2.Size = new Size(120, 25);
            lbl2.Font = new Font("Segoe UI", 12);
            this.Controls.Add(lbl2);

            lbl1 = new Label();
            lbl1.Text = "( اضغط علي الصف مرتين لاختيار الفرد )";
            lbl1.Location = new Point(120, 15);
            lbl1.Size = new Size(350, 25);
            lbl1.Font = new Font("Segoe UI", 12);
            this.Controls.Add(lbl1);

            txtSearch = new TextBox
            {
                Location = new Point(500, 15),
                Size = new Size(350, 50),
                RightToLeft = RightToLeft.Yes,
                Font = new Font("Segoe UI", 12),

            };
            this.Controls.Add(txtSearch);

            personDGV = CreateDataGridView(10, 60, 980, 580);
            personDGV.AllowUserToAddRows = false;
            personDGV.ReadOnly = true;

            personDGV.Columns.Add("ID", "الرقم العسكري");
            personDGV.Columns.Add("Rank", "درجة / رتبة");
            personDGV.Columns.Add("Name", "الاسـم الكامل");
            personDGV.Columns.Add("personId", "personId");
            personDGV.Columns["ID"].Width = 250;
            personDGV.Columns["Rank"].Width = 150;
            personDGV.Columns["Name"].Width = 550;
            personDGV.Columns["personId"].Visible = false;

            personDGV.ColumnHeadersDefaultCellStyle.Font = new Font("PT Bold Heading", 12);
            personDGV.DefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            personDGV.ColumnHeadersHeight = 40;
            personDGV.RowTemplate.Height = 40;
            personDGV.AllowUserToResizeColumns = false;
            personDGV.AllowUserToResizeRows = false;
            personDGV.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            personDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            personDGV.EnableHeadersVisualStyles = false;
            personDGV.RowHeadersWidth = 5;

            personDGV.RightToLeft = RightToLeft.Yes;

            txtSearch.TextChanged += (s, e) =>
            {
                GridViewSearch(txtSearch.Text, "Name");
            };

            personDGV.Rows.Clear(); // clear existing rows


            // Load persons from the database
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string query = @"
SELECT 
    p.MilitaryID, 
    p.FullName,
    p.PersonID,
    r.RankName,
    r.RankImage
FROM Person p
LEFT JOIN MilitaryRank r ON p.RankID = r.RankID
WHERE p.UnitCode = @uniId AND p.CurrentORBench = 'فعلي';";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@uniId", GlobalVars.activeCode);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string rankName = reader["RankName"].ToString();

                            personDGV.Rows.Add(
                                reader["MilitaryID"].ToString(),
                                rankName,
                                reader["FullName"].ToString(),
                                reader["PersonID"].ToString()

                            );
                        }
                    }

                }
            }

            personDGV.CellDoubleClick += (s, e) =>
            {
                Dgv_CellDoubleClick(personDGV, e.RowIndex, "persons");
            };

           
        }

        private void GetPersonsToRemove()
        {
            // --- Keep existing searchBtn box and labels ---
            lbl2 = new Label();
            lbl2.Text = "اكتب الاسم هنا :";
            lbl2.Location = new Point(870, 15);
            lbl2.Size = new Size(120, 25);
            lbl2.Font = new Font("Segoe UI", 12);
            this.Controls.Add(lbl2);

            lbl1 = new Label();
            lbl1.Text = "** ( بعد تحديد الافراد المراد حذفها أو نقلها إضغط علي حـذف ) **";
            lbl1.Location = new Point(50, 20);
            lbl1.Size = new Size(450, 25);
            lbl1.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            this.Controls.Add(lbl1);

            txtSearch = new TextBox
            {
                Location = new Point(500, 15),
                Size = new Size(350, 50),
                RightToLeft = RightToLeft.Yes,
                Font = new Font("Segoe UI", 12),
            };
            this.Controls.Add(txtSearch);

            // --- Setup DataGridView ---
            personDGV = CreateDataGridView(10, 70, 980, 520);
            personDGV.AllowUserToAddRows = false;
            personDGV.ReadOnly = false;

            DataGridViewCheckBoxColumn chk = new DataGridViewCheckBoxColumn();
            chk.HeaderText = "اختيار";
            chk.Name = "chk";
            chk.Width = 70;
            personDGV.Columns.Insert(0, chk);

            personDGV.Columns.Add("ID", "الرقم العسكري");
            personDGV.Columns.Add("Rank", "درجة / رتبة");
            personDGV.Columns.Add("Name", "الاسـم الكامل");
            personDGV.Columns.Add("personId", "personId");
            personDGV.Columns["ID"].Width = 250;
            personDGV.Columns["Rank"].Width = 150;
            personDGV.Columns["Name"].Width = 550;
            personDGV.Columns["personId"].Visible = false;

            personDGV.ColumnHeadersDefaultCellStyle.Font = new Font("PT Bold Heading", 13);
            personDGV.DefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            personDGV.ColumnHeadersHeight = 40;
            personDGV.RowTemplate.Height = 40;
            personDGV.AllowUserToResizeColumns = false;
            personDGV.AllowUserToResizeRows = false;
            personDGV.RowHeadersWidth = 5;
            personDGV.RightToLeft = RightToLeft.Yes;
            personDGV.EnableHeadersVisualStyles = false;

            this.Controls.Add(personDGV);

            txtSearch.TextChanged += (s, e) =>
            {
                GridViewSearch(txtSearch.Text, "Name");
            };

            // --- Fill the grid ---
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string query = @"
SELECT 
    p.MilitaryID, 
    p.FullName,
    p.PersonID,
    r.RankName,
    r.RankImage
FROM Person p
LEFT JOIN MilitaryRank r ON p.RankID = r.RankID
WHERE p.UnitCode = @uniId AND p.CurrentORBench = 'فعلي';";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@uniId", GlobalVars.activeCode);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string rankName = reader["RankName"].ToString();

                            personDGV.Rows.Add(
                                false,
                                reader["MilitaryID"].ToString(),
                                rankName,
                                reader["FullName"].ToString(),
                                reader["PersonID"].ToString()

                            );
                        }
                    }

                }
            }

            // --- Delete / Transfer button ---
            RemovalBtn = CreateInsertBtn(400, 600, 250, 50, "حـذف", this);
            RemovalBtn.Click += (s, e) =>
            {
                List<int> selectedIds = new List<int>();
                foreach (DataGridViewRow row in personDGV.Rows)
                {
                    bool isChecked = Convert.ToBoolean(row.Cells["chk"].Value);
                    if (isChecked)
                        selectedIds.Add(Convert.ToInt32(row.Cells["PersonID"].Value));
                }

                if (selectedIds.Count == 0)
                {
                    MessageBox.Show("من فضلك اختر فرد واحد علي الأقل", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int choice = ConfirmationForm.Show(
                    "هل تريد نقل الأفراد المحددين إلى قوة الاحتياط أم إزالتهم نهائياً؟",
                    "إزالة نهائية",
                    "قوة الاحتياط"
                );

                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();

                    if (choice == 1)
                    {
                        // Permanent delete
                        string[] childTables = {
                    "absent", "breaks", "fittests", "judgement", "judges",
                    "missions", "shootingtests", "things"
                };

                        using (var cmd = new MySqlCommand())
                        {
                            cmd.Connection = conn;
                            foreach (int id in selectedIds)
                            {
                                foreach (var table in childTables)
                                {
                                    cmd.CommandText = $"DELETE FROM {table} WHERE PersonID = @pid";
                                    cmd.Parameters.Clear();
                                    cmd.Parameters.AddWithValue("@pid", id);
                                    cmd.ExecuteNonQuery();
                                }

                                cmd.CommandText = "DELETE FROM Person WHERE PersonID = @pid";
                                cmd.Parameters.Clear();
                                cmd.Parameters.AddWithValue("@pid", id);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        MessageBox.Show("تمت الإزالة النهائية للأفراد المحددين", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (choice == 2)
                    {
                        // Move to 13 تعبئة
                        using (var cmd = new MySqlCommand())
                        {
                            cmd.Connection = conn;
                            foreach (int id in selectedIds)
                            {
                                cmd.CommandText = "UPDATE Person SET CurrentORBench = @val WHERE PersonID = @pid";
                                cmd.Parameters.Clear();
                                cmd.Parameters.AddWithValue("@val", "۱۳ تعبئة");
                                cmd.Parameters.AddWithValue("@pid", id);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        MessageBox.Show("تم نقل الأفراد المحددين إلى قوة الاحتياط", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                // Refresh grid
                personDGV.Rows.Clear();
                // --- Fill the grid ---
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();

                    string query = @"
SELECT 
    p.MilitaryID, 
    p.FullName,
    p.PersonID,
    r.RankName,
    r.RankImage
FROM Person p
LEFT JOIN MilitaryRank r ON p.RankID = r.RankID
WHERE p.UnitCode = @uniId AND p.CurrentORBench = 'فعلي';";

                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@uniId", GlobalVars.activeIndex);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string rankName = reader["RankName"].ToString();

                                personDGV.Rows.Add(
                                    false,
                                    reader["MilitaryID"].ToString(),
                                    rankName,
                                    reader["FullName"].ToString(),
                                    reader["PersonID"].ToString()

                                );
                            }
                        }

                    }
                }
            };
        }

        private void GetBreaks()
        {
            lbl2 = new Label();
            lbl2.Text = "الاجـــازات";
            lbl2.Location = new Point(850, 5);
            lbl2.Size = new Size(150, 50);
            lbl2.Font = new Font("PT Bold Heading", 20);
            this.Controls.Add(lbl2);


            lbl1 = new Label();
            lbl1.Text = "** ( إضـغـط علـي الصـف مرتيـن لتعديـل الاجـازة ) **";
            lbl1.Location = new Point(500, 20);
            lbl1.Size = new Size(350, 25);
            lbl1.Font = new Font("Segoe UI", 12,FontStyle.Bold);
            this.Controls.Add(lbl1);

            personDGV = CreateDataGridView(10, 70, 980, 580);
            personDGV.AllowUserToAddRows = false;
            personDGV.ReadOnly = true;

            personDGV.Columns.Add("BreakID", "BreakID");
            personDGV.Columns.Add("BreakType", "نوع الاجازة");
            personDGV.Columns.Add("From", "مــن");
            personDGV.Columns.Add("To", "إلــي");
            personDGV.Columns.Add("Reward", "مـنـحـة");
            personDGV.Columns.Add("Pen", "خـصـم");
            personDGV.Columns.Add("Comm", "الآمـر بالمنـحـة / بالخـصـم");
            personDGV.Columns["BreakType"].Width = 150;
            personDGV.Columns["From"].Width = 110;
            personDGV.Columns["To"].Width = 110;
            personDGV.Columns["Reward"].Width = 200;
            personDGV.Columns["Pen"].Width = 200;
            personDGV.Columns["Comm"].Width = 200;
            personDGV.Columns["BreakID"].Visible = false;

            personDGV.ColumnHeadersDefaultCellStyle.Font = new Font("PT Bold Heading", 13);
            personDGV.DefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            personDGV.ColumnHeadersHeight = 40;
            personDGV.RowTemplate.Height = 40;
            personDGV.AllowUserToResizeColumns = false;
            personDGV.AllowUserToResizeRows = false;
            personDGV.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            personDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            personDGV.EnableHeadersVisualStyles = false;
            personDGV.RowHeadersWidth = 5;

            personDGV.RightToLeft = RightToLeft.Yes;



            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string query = @"
    SELECT 
        b.BreakID,
        b.VacationType, 
        b.DateFrom,
        b.DateTo, 
        b.Reward,
        b.Penalty, 
        b.commander
    FROM breaks b
    WHERE PersonID = @personID;";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@personID", GlobalVars.personID);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            GlobalVars.fromYear = Convert.ToDateTime(reader["DateFrom"]).Year.ToString();
                            GlobalVars.fromMonth = Convert.ToDateTime(reader["DateFrom"]).Month.ToString();
                            GlobalVars.fromDay = Convert.ToDateTime(reader["DateFrom"]).Day.ToString();
                            GlobalVars.toYear = Convert.ToDateTime(reader["DateTo"]).Year.ToString();
                            GlobalVars.toMonth = Convert.ToDateTime(reader["DateTo"]).Month.ToString();
                            GlobalVars.toDay = Convert.ToDateTime(reader["DateTo"]).Day.ToString();
                            personDGV.Rows.Add(
                                reader["BreakID"].ToString(),
                                reader["VacationType"].ToString(),
                                Convert.ToDateTime(reader["DateFrom"]).ToString("yyyy-MM-dd"),
                                Convert.ToDateTime(reader["DateTo"]).ToString("yyyy-MM-dd"),
                                reader["Reward"].ToString(),
                                reader["Penalty"].ToString(),
                                reader["commander"].ToString()
                            );
                        }
                    }
                }
            }


            personDGV.CellDoubleClick += (s, e) =>
            {
                Dgv_CellDoubleClick(personDGV, e.RowIndex, "breaks");
            };

        }

        private void GetBreaksToRemove()
        {
            lbl2 = new Label();
            lbl2.Text = "الاجـــازات";
            lbl2.Location = new Point(850, 5);
            lbl2.Size = new Size(150, 50);
            lbl2.Font = new Font("PT Bold Heading", 20);
            this.Controls.Add(lbl2);

            lbl1 = new Label();
            lbl1.Text = "** ( بعد الإنتهاء من تحديد الصفوف المراد حذفها إضغط علي حـذف ) **";
            lbl1.Location = new Point(350, 20);
            lbl1.Size = new Size(500, 25);
            lbl1.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            this.Controls.Add(lbl1);

            personDGV = CreateDataGridView(10, 70, 980, 520);
            personDGV.AllowUserToAddRows = false;
            personDGV.ReadOnly = false; // allow checkbox clicks

            // Checkbox column
            DataGridViewCheckBoxColumn chk = new DataGridViewCheckBoxColumn();
            chk.HeaderText = "اختيار";
            chk.Name = "chk";
            chk.Width = 50;
            personDGV.Columns.Insert(0, chk);

            // Other columns
            personDGV.Columns.Add("BreakID", "BreakID");
            personDGV.Columns.Add("BreakType", "نوع الاجازة");
            personDGV.Columns.Add("From", "مــن");
            personDGV.Columns.Add("To", "إلــي");
            personDGV.Columns.Add("Reward", "مـنـحـة");
            personDGV.Columns.Add("Pen", "خـصـم");
            personDGV.Columns.Add("Comm", "الآمـر بالمنـحـة / بالخـصـم");

            personDGV.Columns["BreakType"].Width = 150;
            personDGV.Columns["From"].Width = 110;
            personDGV.Columns["To"].Width = 110;
            personDGV.Columns["Reward"].Width = 200;
            personDGV.Columns["Pen"].Width = 200;
            personDGV.Columns["Comm"].Width = 200;
            personDGV.Columns["BreakID"].Visible = false;

            personDGV.ColumnHeadersDefaultCellStyle.Font = new Font("PT Bold Heading", 13);
            personDGV.DefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            personDGV.ColumnHeadersHeight = 40;
            personDGV.RowTemplate.Height = 40;
            personDGV.AllowUserToResizeColumns = false;
            personDGV.AllowUserToResizeRows = false;
            personDGV.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            personDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            personDGV.EnableHeadersVisualStyles = false;
            personDGV.RowHeadersWidth = 5;
            personDGV.RightToLeft = RightToLeft.Yes;

            // Load data
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                string query = @"
        SELECT 
            b.BreakID,
            b.VacationType, 
            b.DateFrom,
            b.DateTo, 
            b.Reward,
            b.Penalty, 
            b.commander
        FROM breaks b
        WHERE PersonID = @personID;";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@personID", GlobalVars.personID);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            personDGV.Rows.Add(
                                false, // checkbox default unchecked
                                reader["BreakID"].ToString(),
                                reader["VacationType"].ToString(),
                                Convert.ToDateTime(reader["DateFrom"]).ToString("yyyy-MM-dd"),
                                Convert.ToDateTime(reader["DateTo"]).ToString("yyyy-MM-dd"),
                                reader["Reward"].ToString(),
                                reader["Penalty"].ToString(),
                                reader["commander"].ToString()
                            );
                        }
                    }
                }
                GlobalVars.iD = null;
                GlobalVars.personID = null;
                GlobalVars.name = null;
            }

            // Delete button
            RemovalBtn = CreateInsertBtn(400, 600, 250, 50, "حـذف", this);
            RemovalBtn.Click += (s, e) =>
            {
                List<int> selectedBreaks = new List<int>();

                // Collect IDs of checked rows
                foreach (DataGridViewRow row in personDGV.Rows)
                {
                    bool isChecked = Convert.ToBoolean(row.Cells["chk"].Value);
                    if (isChecked)
                    {
                        int breakId = Convert.ToInt32(row.Cells["BreakID"].Value);
                        selectedBreaks.Add(breakId);
                    }
                }

                if (selectedBreaks.Count == 0)
                {
                    MessageBox.Show("من فضلك اختر اجازة واحدة علي الأقل للحذف", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult confirm = MessageBox.Show(
                    "هل أنت متأكد من حذف الاجازات المحددة؟",
                    "تأكيد الحذف",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirm == DialogResult.Yes)
                {
                    using (var conn = DbConnection.GetConnection())
                    {
                        conn.Open();
                        foreach (int id in selectedBreaks)
                        {
                            string deleteQuery = "DELETE FROM breaks WHERE BreakID = @id";
                            using (var cmd = new MySqlCommand(deleteQuery, conn))
                            {
                                cmd.Parameters.AddWithValue("@id", id);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }

                    // Remove deleted rows from grid
                    foreach (DataGridViewRow row in personDGV.Rows.Cast<DataGridViewRow>().ToList())
                    {
                        bool isChecked = Convert.ToBoolean(row.Cells["chk"].Value);
                        if (isChecked)
                            personDGV.Rows.Remove(row);
                    }

                    MessageBox.Show("تم حذف البيانات بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    GlobalVars.iD = null;
                    GlobalVars.personID = null;
                    GlobalVars.name = null;
                    GlobalVars.selectedNum = null;

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            };
        }
        
        private void GetMissions()
        {
            lbl2 = new Label();
            lbl2.Text = "المأموريات";
            lbl2.Location = new Point(850, 5);
            lbl2.Size = new Size(150, 50);
            lbl2.Font = new Font("PT Bold Heading", 20);
            this.Controls.Add(lbl2);


            lbl1 = new Label();
            lbl1.Text = "** ( إضـغـط علـي الصـف مرتيـن لتعديـل المأمورية ) **";
            lbl1.Location = new Point(500, 20);
            lbl1.Size = new Size(350, 25);
            lbl1.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            this.Controls.Add(lbl1);

            personDGV = CreateDataGridView(10, 70, 980, 580);
            personDGV.AllowUserToAddRows = false;
            personDGV.ReadOnly = true;

            personDGV.Columns.Add("MissionID", "MissionID");
            personDGV.Columns.Add("Mission", "المأمورية");
            personDGV.Columns.Add("From", "مــن");
            personDGV.Columns.Add("To", "إلــي");
            personDGV.Columns["Mission"].Width = 450;
            personDGV.Columns["From"].Width = 250;
            personDGV.Columns["To"].Width = 250;
            personDGV.Columns["MissionID"].Visible = false;

            personDGV.ColumnHeadersDefaultCellStyle.Font = new Font("PT Bold Heading", 13);
            personDGV.DefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            personDGV.ColumnHeadersHeight = 40;
            personDGV.RowTemplate.Height = 40;
            personDGV.AllowUserToResizeColumns = false;
            personDGV.AllowUserToResizeRows = false;
            personDGV.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            personDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            personDGV.EnableHeadersVisualStyles = false;
            personDGV.RowHeadersWidth = 5;

            personDGV.RightToLeft = RightToLeft.Yes;



            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string query = @"
    SELECT 
        m.MissionID,
        m.MissionType, 
        m.DateFrom,
        m.DateTo
    FROM missions m
    WHERE PersonID = @personID;";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@personID", GlobalVars.personID);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            GlobalVars.fromYear = Convert.ToDateTime(reader["DateFrom"]).Year.ToString();
                            GlobalVars.fromMonth = Convert.ToDateTime(reader["DateFrom"]).Month.ToString();
                            GlobalVars.fromDay = Convert.ToDateTime(reader["DateFrom"]).Day.ToString();
                            GlobalVars.toYear = Convert.ToDateTime(reader["DateTo"]).Year.ToString();
                            GlobalVars.toMonth = Convert.ToDateTime(reader["DateTo"]).Month.ToString();
                            GlobalVars.toDay = Convert.ToDateTime(reader["DateTo"]).Day.ToString();
                            personDGV.Rows.Add(
                                reader["MissionID"].ToString(),
                                reader["MissionType"].ToString(),
                                Convert.ToDateTime(reader["DateFrom"]).ToString("yyyy-MM-dd"),
                                Convert.ToDateTime(reader["DateTo"]).ToString("yyyy-MM-dd")
                            );
                        }
                    }
                }
            }


            personDGV.CellDoubleClick += (s, e) =>
            {
                Dgv_CellDoubleClick(personDGV, e.RowIndex, "missions");
            };

        }

        private void GetMissionsToRemove()
        {
            lbl2 = new Label();
            lbl2.Text = "المأموريات";
            lbl2.Location = new Point(850, 5);
            lbl2.Size = new Size(150, 50);
            lbl2.Font = new Font("PT Bold Heading", 20);
            this.Controls.Add(lbl2);

            lbl1 = new Label();
            lbl1.Text = "** ( بعد الإنتهاء من تحديد الصفوف المراد حذفها إضغط علي حـذف ) **";
            lbl1.Location = new Point(350, 20);
            lbl1.Size = new Size(500, 25);
            lbl1.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            this.Controls.Add(lbl1);

            personDGV = CreateDataGridView(10, 70, 980, 520);
            personDGV.AllowUserToAddRows = false;
            personDGV.ReadOnly = false; // allow checkbox clicks

            // Checkbox column
            DataGridViewCheckBoxColumn chk = new DataGridViewCheckBoxColumn();
            chk.HeaderText = "اختيار";
            chk.Name = "chk";
            chk.Width = 70;
            personDGV.Columns.Insert(0, chk);

            // Other columns
            personDGV.Columns.Add("MissionID", "MissionID");
            personDGV.Columns.Add("Mission", "المأمورية");
            personDGV.Columns.Add("From", "مــن");
            personDGV.Columns.Add("To", "إلــي");
            personDGV.Columns["Mission"].Width = 450;
            personDGV.Columns["From"].Width = 250;
            personDGV.Columns["To"].Width = 250;
            personDGV.Columns["MissionID"].Visible = false;

            personDGV.ColumnHeadersDefaultCellStyle.Font = new Font("PT Bold Heading", 13);
            personDGV.DefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            personDGV.ColumnHeadersHeight = 40;
            personDGV.RowTemplate.Height = 40;
            personDGV.AllowUserToResizeColumns = false;
            personDGV.AllowUserToResizeRows = false;
            personDGV.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            personDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            personDGV.EnableHeadersVisualStyles = false;
            personDGV.RowHeadersWidth = 5;

            personDGV.RightToLeft = RightToLeft.Yes;

            // Load data
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                string query = @"
    SELECT 
        m.MissionID,
        m.MissionType, 
        m.DateFrom,
        m.DateTo
    FROM missions m
    WHERE PersonID = @personID;";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@personID", GlobalVars.personID);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            personDGV.Rows.Add(
                                false, // checkbox default unchecked
                                reader["MissionID"].ToString(),
                                reader["MissionType"].ToString(),
                                Convert.ToDateTime(reader["DateFrom"]).ToString("yyyy-MM-dd"),
                                Convert.ToDateTime(reader["DateTo"]).ToString("yyyy-MM-dd")
                            );
                        }
                    }
                }
                GlobalVars.iD = null;
                GlobalVars.personID = null;
                GlobalVars.name = null;
            }

            // Delete button
            RemovalBtn = CreateInsertBtn(400, 600, 250, 50, "حـذف", this);
            RemovalBtn.Click += (s, e) =>
            {
                List<int> selectedMissions = new List<int>();

                // Collect IDs of checked rows
                foreach (DataGridViewRow row in personDGV.Rows)
                {
                    bool isChecked = Convert.ToBoolean(row.Cells["chk"].Value);
                    if (isChecked)
                    {
                        int MissionId = Convert.ToInt32(row.Cells["MissionID"].Value);
                        selectedMissions.Add(MissionId);
                    }
                }

                if (selectedMissions.Count == 0)
                {
                    MessageBox.Show("من فضلك اختر مأمورية واحدة علي الأقل للحذف", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult confirm = MessageBox.Show(
                    "هل أنت متأكد من حذف المأموريات المحددة؟",
                    "تأكيد الحذف",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirm != DialogResult.Yes) return;

                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();

                    foreach (int missionId in selectedMissions)
                    {
                        // 1️⃣ Get PersonID from missions table
                        int personId = 0;
                        string getPersonIdSql = "SELECT PersonID FROM missions WHERE MissionID = @missionId";
                        using (var cmdGetPerson = new MySqlCommand(getPersonIdSql, conn))
                        {
                            cmdGetPerson.Parameters.AddWithValue("@missionId", missionId);
                            object result = cmdGetPerson.ExecuteScalar();
                            if (result != null)
                                personId = Convert.ToInt32(result);
                        }

                        if (personId != 0)
                        {
                            // 2️⃣ Check goneDate in Person table
                            string checkDateSql = "SELECT goneDate FROM Person WHERE PersonID = @personId";
                            using (var cmdCheckDate = new MySqlCommand(checkDateSql, conn))
                            {
                                cmdCheckDate.Parameters.AddWithValue("@personId", personId);
                                object dateResult = cmdCheckDate.ExecuteScalar();
                                if (dateResult != DBNull.Value && dateResult != null)
                                {
                                    DateTime goneDate = Convert.ToDateTime(dateResult);
                                    if (goneDate > GlobalVars.manualDate)
                                    {
                                        // 3️⃣ Set ExistOrNotExist, goneWhere, goneDate to NULL
                                        string updatePersonSql = @"
UPDATE Person
SET 
    ExistOrNotExist = NULL,
    goneWhere = NULL,
    goneDate = NULL
WHERE PersonID = @personId";

                                        using (var cmdUpdatePerson = new MySqlCommand(updatePersonSql, conn))
                                        {
                                            cmdUpdatePerson.Parameters.AddWithValue("@personId", personId);
                                            cmdUpdatePerson.ExecuteNonQuery();
                                        }
                                    }
                                }
                            }

                            // 4️⃣ Delete the mission
                            string deleteMissionSql = "DELETE FROM missions WHERE MissionID = @missionId";
                            using (var cmdDeleteMission = new MySqlCommand(deleteMissionSql, conn))
                            {
                                cmdDeleteMission.Parameters.AddWithValue("@missionId", missionId);
                                cmdDeleteMission.ExecuteNonQuery();
                            }
                        }
                    }
                }

                // Remove deleted rows from grid
                foreach (DataGridViewRow row in personDGV.Rows.Cast<DataGridViewRow>().ToList())
                {
                    bool isChecked = Convert.ToBoolean(row.Cells["chk"].Value);
                    if (isChecked)
                        personDGV.Rows.Remove(row);
                }

                MessageBox.Show("تم حذف البيانات بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                GlobalVars.iD = null;
                GlobalVars.personID = null;
                GlobalVars.name = null;
                GlobalVars.selectedNum = null;

                this.DialogResult = DialogResult.OK;
                this.Close();
            };


        }


        private void MissionINRemoval()
        {
            lbl2 = new Label();
            lbl2.Text = "المأموريات الداخلية";
            lbl2.Location = new Point(850, 5);
            lbl2.Size = new Size(150, 50);
            lbl2.Font = new Font("PT Bold Heading", 20);
            this.Controls.Add(lbl2);

            lbl1 = new Label();
            lbl1.Text = "** ( بعد الإنتهاء من تحديد الصفوف المراد حذفها إضغط علي حـذف ) **";
            lbl1.Location = new Point(350, 20);
            lbl1.Size = new Size(500, 25);
            lbl1.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            this.Controls.Add(lbl1);

            personDGV = CreateDataGridView(10, 70, 980, 520);
            personDGV.AllowUserToAddRows = false;
            personDGV.ReadOnly = false;

            // Checkbox column
            DataGridViewCheckBoxColumn chk = new DataGridViewCheckBoxColumn();
            chk.HeaderText = "اختيار";
            chk.Name = "chk";
            chk.Width = 70;
            personDGV.Columns.Insert(0, chk);

            // Other columns
            
            personDGV.Columns.Add("name", "الاسـم");
            personDGV.Columns.Add("mission", "مكان المأمورية");
            personDGV.Columns.Add("missionDT", "تاريخ المأمورية");
            personDGV.Columns.Add("militaryID", "militaryID");
            personDGV.Columns["name"].Width = 450;
            personDGV.Columns["mission"].Width = 250;
            personDGV.Columns["missionDT"].Width = 250;
            personDGV.Columns["militaryID"].Visible = false;

            personDGV.ColumnHeadersDefaultCellStyle.Font = new Font("PT Bold Heading", 13);
            personDGV.DefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            personDGV.ColumnHeadersHeight = 40;
            personDGV.RowTemplate.Height = 40;
            personDGV.AllowUserToResizeColumns = false;
            personDGV.AllowUserToResizeRows = false;
            personDGV.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            personDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            personDGV.EnableHeadersVisualStyles = false;
            personDGV.RowHeadersWidth = 5;
            personDGV.RightToLeft = RightToLeft.Yes;

            // Load internal missions (MilitaryID ending with 0009)
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                string query = @"
SELECT * FROM Person
WHERE MilitaryID LIKE '%0009'";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            personDGV.Rows.Add(
                                false, // checkbox
                                reader["FullName"].ToString(),
                                reader["SubUnit"].ToString(),
                                reader["SubUnitDate"] != DBNull.Value ? Convert.ToDateTime(reader["SubUnitDate"]).ToString("yyyy-MM-dd") : "",
                                reader["MilitaryID"].ToString()
                            );
                        }
                    }
                }
            }

            // Delete button
            RemovalBtn = CreateInsertBtn(400, 600, 250, 50, "حـذف", this);
            RemovalBtn.Click += (s, e) =>
            {
                List<string> selectedMilitaryIDs = new List<string>();

                // Collect MilitaryIDs of checked rows
                foreach (DataGridViewRow row in personDGV.Rows)
                {
                    bool isChecked = Convert.ToBoolean(row.Cells["chk"].Value);
                    if (isChecked)
                    {
                        string milID = row.Cells["militaryID"].Value?.ToString();
                        if (!string.IsNullOrEmpty(milID))
                            selectedMilitaryIDs.Add(milID);
                    }
                }

                if (selectedMilitaryIDs.Count == 0)
                {
                    MessageBox.Show("من فضلك اختر مأمورية واحدة علي الأقل للحذف", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult confirm = MessageBox.Show(
                    "هل أنت متأكد من حذف المأموريات الداخلية المحددة؟",
                    "تأكيد الحذف",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirm != DialogResult.Yes) return;

                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();

                    foreach (string cloneMilID in selectedMilitaryIDs)
                    {
                        // 1️⃣ Get the cloned record's UnitName
                        string clonedUnitName = "";
                        string getCloneSql = "SELECT UnitName FROM Person WHERE MilitaryID = @milID";
                        using (var cmdGet = new MySqlCommand(getCloneSql, conn))
                        {
                            cmdGet.Parameters.AddWithValue("@milID", cloneMilID);
                            object result = cmdGet.ExecuteScalar();
                            if (result != null)
                                clonedUnitName = result.ToString();
                        }

                        // 2️⃣ Compute original MilitaryID by stripping last 4 digits
                        string originalMilID = cloneMilID.Length > 4 ? cloneMilID.Substring(0, cloneMilID.Length - 4) : cloneMilID;

                        // 3️⃣ Update the original person's UnitName with the cloned record's UnitName
                        string updateOriginalSql = "UPDATE Person SET UnitName = @unitName WHERE MilitaryID = @origMilID";
                        using (var cmdUpdate = new MySqlCommand(updateOriginalSql, conn))
                        {
                            cmdUpdate.Parameters.AddWithValue("@unitName", clonedUnitName);
                            cmdUpdate.Parameters.AddWithValue("@origMilID", originalMilID);
                            cmdUpdate.ExecuteNonQuery();
                        }

                        // 4️⃣ Delete the cloned record
                        string deleteSql = "DELETE FROM Person WHERE MilitaryID = @milID";
                        using (var cmdDelete = new MySqlCommand(deleteSql, conn))
                        {
                            cmdDelete.Parameters.AddWithValue("@milID", cloneMilID);
                            cmdDelete.ExecuteNonQuery();
                        }

                       

                    }
                }

                // Remove deleted rows from grid
                foreach (DataGridViewRow row in personDGV.Rows.Cast<DataGridViewRow>().ToList())
                {
                    bool isChecked = Convert.ToBoolean(row.Cells["chk"].Value);
                    if (isChecked)
                        personDGV.Rows.Remove(row);
                }

                MessageBox.Show("تم حذف المأموريات الداخلية واسترجاع الوحدة الأصلية بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                GlobalVars.iD = null;
                GlobalVars.personID = null;
                GlobalVars.name = null;
                GlobalVars.selectedNum = null;

                this.DialogResult = DialogResult.OK;
                this.Close();
            };



        }


        private void GetFitTests()
        {
            lbl2 = new Label();
            lbl2.Text = "اختبارات اللياقة";
            lbl2.Location = new Point(800, 5);
            lbl2.Size = new Size(300, 50);
            lbl2.Font = new Font("PT Bold Heading", 20);
            this.Controls.Add(lbl2);


            lbl1 = new Label();
            lbl1.Text = "** ( إضـغـط علـي الصـف مرتيـن لتعديـل الاختبار ) **";
            lbl1.Location = new Point(400, 20);
            lbl1.Size = new Size(350, 25);
            lbl1.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            this.Controls.Add(lbl1);

            personDGV = CreateDataGridView(10, 70, 980, 580);
            personDGV.AllowUserToAddRows = false;
            personDGV.ReadOnly = true;

            personDGV.Columns.Add("TestID", "TestID");
            personDGV.Columns.Add("TestDate", "تاريخ الاختبار");
            personDGV.Columns.Add("PushUps", "ضـغـط");
            personDGV.Columns.Add("SitUps", "بـطـن");
            personDGV.Columns.Add("Running", "جري معدل");
            personDGV.Columns.Add("PullUps", "عقلة");
            personDGV.Columns.Add("TotalPercent", "النسبة الكلية");
            personDGV.Columns["TestDate"].Width = 250;
            personDGV.Columns["PushUps"].Width = 140;
            personDGV.Columns["SitUps"].Width = 140;
            personDGV.Columns["Running"].Width = 140;
            personDGV.Columns["PullUps"].Width = 140;
            personDGV.Columns["TotalPercent"].Width = 200;
            personDGV.Columns["TestID"].Visible = false;

            personDGV.ColumnHeadersDefaultCellStyle.Font = new Font("PT Bold Heading", 13);
            personDGV.DefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            personDGV.ColumnHeadersHeight = 40;
            personDGV.RowTemplate.Height = 40;
            personDGV.AllowUserToResizeColumns = false;
            personDGV.AllowUserToResizeRows = false;
            personDGV.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            personDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            personDGV.EnableHeadersVisualStyles = false;
            personDGV.RowHeadersWidth = 5;

            personDGV.RightToLeft = RightToLeft.Yes;



            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string query = @"
    SELECT 
        f.TestID,
        f.TestDate, 
        f.PushUps,
        f.SitUps, 
        f.Running,
        f.PullUps, 
        f.TotalPercent
    FROM fittests f
    WHERE PersonID = @personID;";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@personID", GlobalVars.personID);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            GlobalVars.fromYear = Convert.ToDateTime(reader["TestDate"]).Year.ToString();
                            GlobalVars.fromMonth = Convert.ToDateTime(reader["TestDate"]).Month.ToString();
                            GlobalVars.fromDay = Convert.ToDateTime(reader["TestDate"]).Day.ToString();
                            personDGV.Rows.Add(
                                reader["TestID"].ToString(),
                                Convert.ToDateTime(reader["TestDate"]).ToString("yyyy-MM-dd"),
                                reader["PushUps"].ToString(),
                                reader["SitUps"].ToString(),
                                reader["Running"].ToString(),
                                reader["PullUps"].ToString(),
                                reader["TotalPercent"].ToString()
                            );
                        }
                    }
                }
            }


            personDGV.CellDoubleClick += (s, e) =>
            {
                Dgv_CellDoubleClick(personDGV, e.RowIndex, "fit");
            };

        }

        private void GetFitTestsToRemove()
        {
            lbl2 = new Label();
            lbl2.Text = "اختبارات اللياقة";
            lbl2.Location = new Point(800, 5);
            lbl2.Size = new Size(300, 50);
            lbl2.Font = new Font("PT Bold Heading", 20);
            this.Controls.Add(lbl2);

            lbl1 = new Label();
            lbl1.Text = "** ( بعد الإنتهاء من تحديد الصفوف المراد حذفها إضغط علي حـذف ) **";
            lbl1.Location = new Point(350, 20);
            lbl1.Size = new Size(500, 25);
            lbl1.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            this.Controls.Add(lbl1);

            personDGV = CreateDataGridView(10, 70, 980, 520);
            personDGV.AllowUserToAddRows = false;
            personDGV.ReadOnly = false; // allow checkbox clicks

            // Checkbox column
            DataGridViewCheckBoxColumn chk = new DataGridViewCheckBoxColumn();
            chk.HeaderText = "اختيار";
            chk.Name = "chk";
            chk.Width = 70;
            personDGV.Columns.Insert(0, chk);

            // Other columns
            personDGV.Columns.Add("TestID", "TestID");
            personDGV.Columns.Add("TestDate", "تاريخ الاختبار");
            personDGV.Columns.Add("PushUps", "ضـغـط");
            personDGV.Columns.Add("SitUps", "بـطـن");
            personDGV.Columns.Add("Running", "جري معدل");
            personDGV.Columns.Add("PullUps", "عقلة");
            personDGV.Columns.Add("TotalPercent", "النسبة الكلية");
            personDGV.Columns["TestDate"].Width = 200;
            personDGV.Columns["PushUps"].Width = 140;
            personDGV.Columns["SitUps"].Width = 140;
            personDGV.Columns["Running"].Width = 140;
            personDGV.Columns["PullUps"].Width = 140;
            personDGV.Columns["TotalPercent"].Width = 200;
            personDGV.Columns["TestID"].Visible = false;

            personDGV.ColumnHeadersDefaultCellStyle.Font = new Font("PT Bold Heading", 13);
            personDGV.DefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            personDGV.ColumnHeadersHeight = 40;
            personDGV.RowTemplate.Height = 40;
            personDGV.AllowUserToResizeColumns = false;
            personDGV.AllowUserToResizeRows = false;
            personDGV.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            personDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            personDGV.EnableHeadersVisualStyles = false;
            personDGV.RowHeadersWidth = 5;

            personDGV.RightToLeft = RightToLeft.Yes;

            // Load data
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string query = @"
    SELECT 
        f.TestID,
        f.TestDate, 
        f.PushUps,
        f.SitUps, 
        f.Running,
        f.PullUps, 
        f.TotalPercent
    FROM fittests f
    WHERE PersonID = @personID;";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@personID", GlobalVars.personID);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            GlobalVars.fromYear = Convert.ToDateTime(reader["TestDate"]).Year.ToString();
                            GlobalVars.fromMonth = Convert.ToDateTime(reader["TestDate"]).Month.ToString();
                            GlobalVars.fromDay = Convert.ToDateTime(reader["TestDate"]).Day.ToString();
                            personDGV.Rows.Add(
                                false,
                                reader["TestID"].ToString(),
                                Convert.ToDateTime(reader["TestDate"]).ToString("yyyy-MM-dd"),
                                reader["PushUps"].ToString(),
                                reader["SitUps"].ToString(),
                                reader["Running"].ToString(),
                                reader["PullUps"].ToString(),
                                reader["TotalPercent"].ToString()
                            );
                        }
                    }
                }
            }

            // Delete button
            RemovalBtn = CreateInsertBtn(400, 600, 250, 50, "حـذف", this);
            RemovalBtn.Click += (s, e) =>
            {
                List<int> selectedFitTests = new List<int>();

                // Collect IDs of checked rows
                foreach (DataGridViewRow row in personDGV.Rows)
                {
                    bool isChecked = Convert.ToBoolean(row.Cells["chk"].Value);
                    if (isChecked)
                    {
                        int fitTestId = Convert.ToInt32(row.Cells["TestID"].Value);
                        selectedFitTests.Add(fitTestId);
                    }
                }

                if (selectedFitTests.Count == 0)
                {
                    MessageBox.Show("من فضلك اختر اختبار واحد علي الأقل للحذف", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult confirm = MessageBox.Show(
                    "هل أنت متأكد من حذف الاختبارات المحددة؟",
                    "تأكيد الحذف",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirm == DialogResult.Yes)
                {
                    using (var conn = DbConnection.GetConnection())
                    {
                        conn.Open();
                        foreach (int id in selectedFitTests)
                        {
                            string deleteQuery = "DELETE FROM fittests WHERE TestID = @id";
                            using (var cmd = new MySqlCommand(deleteQuery, conn))
                            {
                                cmd.Parameters.AddWithValue("@id", id);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }

                    // Remove deleted rows from grid
                    foreach (DataGridViewRow row in personDGV.Rows.Cast<DataGridViewRow>().ToList())
                    {
                        bool isChecked = Convert.ToBoolean(row.Cells["chk"].Value);
                        if (isChecked)
                            personDGV.Rows.Remove(row);
                    }

                    MessageBox.Show("تم حذف البيانات بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    GlobalVars.iD = null;
                    GlobalVars.personID = null;
                    GlobalVars.name = null;
                    GlobalVars.selectedNum = null;

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            };
        }

        private void GetShootingTests()
        {
            lbl2 = new Label();
            lbl2.Text = "اختبارات الرماية";
            lbl2.Location = new Point(800, 5);
            lbl2.Size = new Size(300, 50);
            lbl2.Font = new Font("PT Bold Heading", 20);
            this.Controls.Add(lbl2);


            lbl1 = new Label();
            lbl1.Text = "** ( إضـغـط علـي الصـف مرتيـن لتعديـل الاختبار ) **";
            lbl1.Location = new Point(400, 20);
            lbl1.Size = new Size(350, 25);
            lbl1.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            this.Controls.Add(lbl1);

            personDGV = CreateDataGridView(10, 70, 980, 580);
            personDGV.AllowUserToAddRows = false;
            personDGV.ReadOnly = true;

            personDGV.Columns.Add("TestID", "TestID");
            personDGV.Columns.Add("TestDate", "تاريخ الاختبار");
            personDGV.Columns.Add("Score", "النتيجة");
            personDGV.Columns.Add("ScoreDescri", "التقدير");
            personDGV.Columns["TestDate"].Width = 250;
            personDGV.Columns["Score"].Width = 200;
            personDGV.Columns["ScoreDescri"].Width = 200;
            personDGV.Columns["TestID"].Visible = false;

            personDGV.ColumnHeadersDefaultCellStyle.Font = new Font("PT Bold Heading", 13);
            personDGV.DefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            personDGV.ColumnHeadersHeight = 40;
            personDGV.RowTemplate.Height = 40;
            personDGV.AllowUserToResizeColumns = false;
            personDGV.AllowUserToResizeRows = false;
            personDGV.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            personDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            personDGV.EnableHeadersVisualStyles = false;
            personDGV.RowHeadersWidth = 5;

            personDGV.RightToLeft = RightToLeft.Yes;



            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string query = @"
    SELECT 
        s.TestID,
        s.TestDate, 
        s.Score,
        s.ScoreDescri
    FROM shootingtests s
    WHERE PersonID = @personID;";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@personID", GlobalVars.personID);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            GlobalVars.fromYear = Convert.ToDateTime(reader["TestDate"]).Year.ToString();
                            GlobalVars.fromMonth = Convert.ToDateTime(reader["TestDate"]).Month.ToString();
                            GlobalVars.fromDay = Convert.ToDateTime(reader["TestDate"]).Day.ToString();
                            personDGV.Rows.Add(
                                reader["TestID"].ToString(),
                                Convert.ToDateTime(reader["TestDate"]).ToString("yyyy-MM-dd"),
                                reader["Score"].ToString(),
                                reader["ScoreDescri"].ToString()
                            );
                        }
                    }
                }
            }


            personDGV.CellDoubleClick += (s, e) =>
            {
                Dgv_CellDoubleClick(personDGV, e.RowIndex, "shoot");
            };

        }

        private void GetShootingToRemove()
        {
            lbl2 = new Label();
            lbl2.Text = "اختبارات الرماية";
            lbl2.Location = new Point(800, 5);
            lbl2.Size = new Size(300, 50);
            lbl2.Font = new Font("PT Bold Heading", 20);
            this.Controls.Add(lbl2);

            lbl1 = new Label();
            lbl1.Text = "** ( بعد الإنتهاء من تحديد الصفوف المراد حذفها إضغط علي حـذف ) **";
            lbl1.Location = new Point(350, 20);
            lbl1.Size = new Size(500, 25);
            lbl1.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            this.Controls.Add(lbl1);

            personDGV = CreateDataGridView(10, 70, 980, 520);
            personDGV.AllowUserToAddRows = false;
            personDGV.ReadOnly = false; // allow checkbox clicks

            // Checkbox column
            DataGridViewCheckBoxColumn chk = new DataGridViewCheckBoxColumn();
            chk.HeaderText = "اختيار";
            chk.Name = "chk";
            chk.Width = 70;
            personDGV.Columns.Insert(0, chk);

            // Other columns
            personDGV.Columns.Add("TestID", "TestID");
            personDGV.Columns.Add("TestDate", "تاريخ الاختبار");
            personDGV.Columns.Add("Score", "النتيجة");
            personDGV.Columns.Add("ScoreDescri", "التقدير");
            personDGV.Columns["TestDate"].Width = 250;
            personDGV.Columns["Score"].Width = 200;
            personDGV.Columns["ScoreDescri"].Width = 200;
            personDGV.Columns["TestID"].Visible = false;

            personDGV.ColumnHeadersDefaultCellStyle.Font = new Font("PT Bold Heading", 13);
            personDGV.DefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            personDGV.ColumnHeadersHeight = 40;
            personDGV.RowTemplate.Height = 40;
            personDGV.AllowUserToResizeColumns = false;
            personDGV.AllowUserToResizeRows = false;
            personDGV.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            personDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            personDGV.EnableHeadersVisualStyles = false;
            personDGV.RowHeadersWidth = 5;

            personDGV.RightToLeft = RightToLeft.Yes;

            // Load data
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string query = @"
    SELECT 
        s.TestID,
        s.TestDate, 
        s.Score,
        s.ScoreDescri
    FROM shootingtests s
    WHERE PersonID = @personID;";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@personID", GlobalVars.personID);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            GlobalVars.fromYear = Convert.ToDateTime(reader["TestDate"]).Year.ToString();
                            GlobalVars.fromMonth = Convert.ToDateTime(reader["TestDate"]).Month.ToString();
                            GlobalVars.fromDay = Convert.ToDateTime(reader["TestDate"]).Day.ToString();
                            personDGV.Rows.Add(
                                false,
                                reader["TestID"].ToString(),
                                Convert.ToDateTime(reader["TestDate"]).ToString("yyyy-MM-dd"),
                                reader["Score"].ToString(),
                                reader["ScoreDescri"].ToString()
                            );
                        }
                    }
                }
            }

            // Delete button
            RemovalBtn = CreateInsertBtn(400, 600, 250, 50, "حـذف", this);
            RemovalBtn.Click += (s, e) =>
            {
                List<int> selectedShootingests = new List<int>();

                // Collect IDs of checked rows
                foreach (DataGridViewRow row in personDGV.Rows)
                {
                    bool isChecked = Convert.ToBoolean(row.Cells["chk"].Value);
                    if (isChecked)
                    {
                        int shootingTestId = Convert.ToInt32(row.Cells["TestID"].Value);
                        selectedShootingests.Add(shootingTestId);
                    }
                }

                if (selectedShootingests.Count == 0)
                {
                    MessageBox.Show("من فضلك اختر اختبار واحد علي الأقل للحذف", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult confirm = MessageBox.Show(
                    "هل أنت متأكد من حذف الاختبارات المحددة؟",
                    "تأكيد الحذف",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirm == DialogResult.Yes)
                {
                    using (var conn = DbConnection.GetConnection())
                    {
                        conn.Open();
                        foreach (int id in selectedShootingests)
                        {
                            string deleteQuery = "DELETE FROM shootingtests WHERE TestID = @id";
                            using (var cmd = new MySqlCommand(deleteQuery, conn))
                            {
                                cmd.Parameters.AddWithValue("@id", id);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }

                    // Remove deleted rows from grid
                    foreach (DataGridViewRow row in personDGV.Rows.Cast<DataGridViewRow>().ToList())
                    {
                        bool isChecked = Convert.ToBoolean(row.Cells["chk"].Value);
                        if (isChecked)
                            personDGV.Rows.Remove(row);
                    }

                    MessageBox.Show("تم حذف البيانات بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    GlobalVars.iD = null;
                    GlobalVars.personID = null;
                    GlobalVars.name = null;
                    GlobalVars.selectedNum = null;

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            };
        }


        private void GetINJudgements()
        {
            lbl2 = new Label();
            lbl2.Text = "العـقـوبـات";
            lbl2.Location = new Point(800, 5);
            lbl2.Size = new Size(300, 50);
            lbl2.Font = new Font("PT Bold Heading", 20);
            this.Controls.Add(lbl2);


            lbl1 = new Label();
            lbl1.Text = "** ( إضـغـط علـي الصـف مرتيـن لتعديـل العـقـوبـة ) **";
            lbl1.Location = new Point(400, 20);
            lbl1.Size = new Size(350, 25);
            lbl1.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            this.Controls.Add(lbl1);

            personDGV = CreateDataGridView(10, 70, 980, 580);
            personDGV.AllowUserToAddRows = false;
            personDGV.ReadOnly = true;

            personDGV.Columns.Add("JID", "JID");
            personDGV.Columns.Add("Name", "الاســم");
            personDGV.Columns.Add("ExUnit", "الوحدة التابع لها");

            personDGV.Columns.Add("Jidentifier", "النوع");
            personDGV.Columns.Add("Jreason", "السبب");
            personDGV.Columns.Add("JudgementPeriod", "المدة");
            personDGV.Columns.Add("FromDate", "مـن");
            personDGV.Columns.Add("ToDate", "إلـي");
            personDGV.Columns.Add("JComma", "الآمر");
            personDGV.Columns.Add("Notes", "ملاحظات");

            personDGV.Columns.Add("personID", "personID");

            personDGV.Columns["Jidentifier"].Width = 70;
            personDGV.Columns["Jreason"].Width = 250;
            personDGV.Columns["JudgementPeriod"].Width = 70;
            personDGV.Columns["FromDate"].Width = 100;
            personDGV.Columns["ToDate"].Width = 100;
            personDGV.Columns["JComma"].Width = 200;
            personDGV.Columns["Name"].Width = 250;
            personDGV.Columns["ExUnit"].Width = 200;
            personDGV.Columns["Notes"].Width = 220;

            personDGV.Columns["JID"].Visible = false;
            personDGV.Columns["Name"].Visible = false;
            personDGV.Columns["ExUnit"].Visible = false;
            personDGV.Columns["personID"].Visible = false;

            personDGV.ColumnHeadersDefaultCellStyle.Font = new Font("PT Bold Heading", 13);
            personDGV.DefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            personDGV.ColumnHeadersHeight = 60;
            personDGV.RowTemplate.Height = 40;
            personDGV.AllowUserToResizeColumns = false;
            personDGV.AllowUserToResizeRows = false;
            personDGV.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            personDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            personDGV.EnableHeadersVisualStyles = false;
            personDGV.RowHeadersWidth = 5;

            personDGV.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            personDGV.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;


            personDGV.RightToLeft = RightToLeft.Yes;

            personDGV.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;


            personDGV.RightToLeft = RightToLeft.Yes;

            personDGV.DefaultCellStyle.Padding = new Padding(5);



            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string query = @"
    SELECT 
        JudgementID,
        JudgementReason, 
        JudgementPeriod,
        FromDate, 
        ToDate,
        JudgementCommander, 
        FullName,
        ExternalUnit,
        notes,
        Identifier
    FROM judgement 
    WHERE PersonID = @personID;";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@personID", GlobalVars.personID);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            GlobalVars.fromYear = Convert.ToDateTime(reader["FromDate"]).Year.ToString();
                            GlobalVars.fromMonth = Convert.ToDateTime(reader["FromDate"]).Month.ToString();
                            GlobalVars.fromDay = Convert.ToDateTime(reader["FromDate"]).Day.ToString();
                            GlobalVars.toYear = Convert.ToDateTime(reader["ToDate"]).Year.ToString();
                            GlobalVars.toMonth = Convert.ToDateTime(reader["ToDate"]).Month.ToString();
                            GlobalVars.toDay = Convert.ToDateTime(reader["ToDate"]).Day.ToString();
                            personDGV.Rows.Add(
                                reader["JudgementID"].ToString(),
                                reader["FullName"].ToString(),
                                reader["ExternalUnit"].ToString(),
                                reader["Identifier"].ToString(),
                                reader["JudgementReason"].ToString(),
                                reader["JudgementPeriod"].ToString(),
                                Convert.ToDateTime(reader["FromDate"]).ToString("yyyy-MM-dd"),
                                Convert.ToDateTime(reader["ToDate"]).ToString("yyyy-MM-dd"),
                                reader["JudgementCommander"].ToString(),
                                reader["notes"].ToString()
                            );
                        }
                    }
                }
            }


            personDGV.CellDoubleClick += (s, e) =>
            {
                Dgv_CellDoubleClick(personDGV, e.RowIndex, "judgements");
            };

        }

        private void GetOUTJudgements()
        {
            lbl2 = new Label();
            lbl2.Text = "العـقـوبـات";
            lbl2.Location = new Point(800, 5);
            lbl2.Size = new Size(300, 50);
            lbl2.Font = new Font("PT Bold Heading", 20);
            this.Controls.Add(lbl2);


            lbl1 = new Label();
            lbl1.Text = "** ( إضـغـط علـي الصـف مرتيـن لتعديـل العـقـوبـة ) **";
            lbl1.Location = new Point(400, 20);
            lbl1.Size = new Size(350, 25);
            lbl1.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            this.Controls.Add(lbl1);

            personDGV = CreateDataGridView(10, 70, 980, 580);
            personDGV.AllowUserToAddRows = false;
            personDGV.ReadOnly = true;

            personDGV.Columns.Add("JID", "JID");
            personDGV.Columns.Add("Name", "الاســم");
            personDGV.Columns.Add("ExUnit", "الوحدة التابع لها");

            personDGV.Columns.Add("Jidentifier", "النوع");
            personDGV.Columns.Add("Jreason", "السبب");
            personDGV.Columns.Add("JudgementPeriod", "المدة");
            personDGV.Columns.Add("FromDate", "مـن");
            personDGV.Columns.Add("ToDate", "إلـي");
            personDGV.Columns.Add("JComma", "الآمر");
            personDGV.Columns.Add("Notes", "ملاحظات");

            personDGV.Columns["Jidentifier"].Width = 70;
            personDGV.Columns["Jreason"].Width = 250;
            personDGV.Columns["JudgementPeriod"].Width = 70;
            personDGV.Columns["FromDate"].Width = 100;
            personDGV.Columns["ToDate"].Width = 100;
            personDGV.Columns["JComma"].Width = 150;
            personDGV.Columns["Name"].Width = 200;
            personDGV.Columns["ExUnit"].Width = 150;
            personDGV.Columns["Notes"].Width = 150;

            personDGV.Columns["JID"].Visible = false;
            personDGV.Columns["Name"].Visible = true;
            personDGV.Columns["ExUnit"].Visible = true;

            personDGV.ColumnHeadersDefaultCellStyle.Font = new Font("PT Bold Heading", 13);
            personDGV.DefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            personDGV.ColumnHeadersHeight = 60;
            personDGV.RowTemplate.Height = 40;
            personDGV.AllowUserToResizeColumns = false;
            personDGV.AllowUserToResizeRows = false;
            personDGV.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            personDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            personDGV.EnableHeadersVisualStyles = false;
            personDGV.RowHeadersWidth = 5;

            personDGV.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            personDGV.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            personDGV.DefaultCellStyle.Padding = new Padding(5);

            personDGV.RightToLeft = RightToLeft.Yes;

            



            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string query = @"
SELECT 
    JudgementID,
    JudgementReason, 
    JudgementPeriod,
    FromDate, 
    ToDate,
    JudgementCommander, 
    FullName,
    ExternalUnit,
    notes,
    Identifier
FROM judgement 
WHERE PersonID IS NULL;";


                using (var cmd = new MySqlCommand(query, conn))
                {
                    

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            GlobalVars.fromYear = Convert.ToDateTime(reader["FromDate"]).Year.ToString();
                            GlobalVars.fromMonth = Convert.ToDateTime(reader["FromDate"]).Month.ToString();
                            GlobalVars.fromDay = Convert.ToDateTime(reader["FromDate"]).Day.ToString();
                            GlobalVars.toYear = Convert.ToDateTime(reader["ToDate"]).Year.ToString();
                            GlobalVars.toMonth = Convert.ToDateTime(reader["ToDate"]).Month.ToString();
                            GlobalVars.toDay = Convert.ToDateTime(reader["ToDate"]).Day.ToString();
                            personDGV.Rows.Add(
                                reader["JudgementID"].ToString(),
                                reader["FullName"].ToString(),
                                reader["ExternalUnit"].ToString(),
                                reader["Identifier"].ToString(),
                                reader["JudgementReason"].ToString(),
                                reader["JudgementPeriod"].ToString(),
                                Convert.ToDateTime(reader["FromDate"]).ToString("yyyy-MM-dd"),
                                Convert.ToDateTime(reader["ToDate"]).ToString("yyyy-MM-dd"),
                                reader["JudgementCommander"].ToString(),
                                reader["notes"].ToString()
                            );
                        }
                    }
                }
            }


            personDGV.CellDoubleClick += (s, e) =>
            {
                Dgv_CellDoubleClick(personDGV, e.RowIndex, "judgements");
            };

        }

        private void GetINJudgesToRemove()
        {
            lbl2 = new Label();
            lbl2.Text = "العـقـوبـات";
            lbl2.Location = new Point(800, 5);
            lbl2.Size = new Size(300, 50);
            lbl2.Font = new Font("PT Bold Heading", 20);
            this.Controls.Add(lbl2);

            lbl1 = new Label();
            lbl1.Text = "** ( بعد تحديد الصفوف المراد حذفها إضغط علي حـذف ) **";
            lbl1.Location = new Point(350, 20);
            lbl1.Size = new Size(500, 25);
            lbl1.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            this.Controls.Add(lbl1);

            personDGV = CreateDataGridView(10, 70, 980, 520);
            personDGV.AllowUserToAddRows = false;
            personDGV.ReadOnly = false; // allow checkbox clicks

            // Checkbox column
            DataGridViewCheckBoxColumn chk = new DataGridViewCheckBoxColumn();
            chk.HeaderText = "اختيار";
            chk.Name = "chk";
            chk.Width = 70;
            personDGV.Columns.Insert(0, chk);

            // Other columns
            personDGV.Columns.Add("JID", "JID");
            personDGV.Columns.Add("Name", "الاســم");
            personDGV.Columns.Add("ExUnit", "الوحدة التابع لها");

            personDGV.Columns.Add("Jidentifier", "النوع");
            personDGV.Columns.Add("Jreason", "السبب");
            personDGV.Columns.Add("JudgementPeriod", "المدة");
            personDGV.Columns.Add("FromDate", "مـن");
            personDGV.Columns.Add("ToDate", "إلـي");
            personDGV.Columns.Add("JComma", "الآمر");
            personDGV.Columns.Add("Notes", "ملاحظات");

            personDGV.Columns.Add("personID", "personID");

            personDGV.Columns["Jidentifier"].Width = 70;
            personDGV.Columns["Jreason"].Width = 250;
            personDGV.Columns["JudgementPeriod"].Width = 70;
            personDGV.Columns["FromDate"].Width = 100;
            personDGV.Columns["ToDate"].Width = 100;
            personDGV.Columns["JComma"].Width = 200;
            personDGV.Columns["Name"].Width = 250;
            personDGV.Columns["ExUnit"].Width = 200;
            personDGV.Columns["Notes"].Width = 220;

            personDGV.Columns["JID"].Visible = false;
            personDGV.Columns["Name"].Visible = false;
            personDGV.Columns["ExUnit"].Visible = false;
            personDGV.Columns["personID"].Visible = false;

            personDGV.ColumnHeadersDefaultCellStyle.Font = new Font("PT Bold Heading", 13);
            personDGV.DefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            personDGV.ColumnHeadersHeight = 40;
            personDGV.RowTemplate.Height = 40;
            personDGV.AllowUserToResizeColumns = false;
            personDGV.AllowUserToResizeRows = false;
            personDGV.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            personDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            personDGV.EnableHeadersVisualStyles = false;
            personDGV.RowHeadersWidth = 5;

            personDGV.RightToLeft = RightToLeft.Yes;

            personDGV.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            personDGV.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            personDGV.DefaultCellStyle.Padding = new Padding(5);

            // Load data
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string query = @"
    SELECT 
        JudgementID,
        JudgementReason, 
        JudgementPeriod,
        FromDate, 
        ToDate,
        JudgementCommander, 
        FullName,
        ExternalUnit,
        notes,
        Identifier
    FROM judgement 
    WHERE PersonID = @personID;";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@personID", GlobalVars.personID);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            personDGV.Rows.Add(
                                false,
                                reader["JudgementID"].ToString(),
                                reader["FullName"].ToString(),
                                reader["ExternalUnit"].ToString(),
                                reader["Identifier"].ToString(),
                                reader["JudgementReason"].ToString(),
                                reader["JudgementPeriod"].ToString(),
                                Convert.ToDateTime(reader["FromDate"]).ToString("yyyy-MM-dd"),
                                Convert.ToDateTime(reader["ToDate"]).ToString("yyyy-MM-dd"),
                                reader["JudgementCommander"].ToString(),
                                reader["notes"].ToString()
                            );
                        }
                    }
                }
            }

            // Delete button
            RemovalBtn = CreateInsertBtn(400, 600, 250, 50, "حـذف", this);
            RemovalBtn.Click += (s, e) =>
            {
                List<int> selectedjudges = new List<int>();

                // Collect IDs of checked rows
                foreach (DataGridViewRow row in personDGV.Rows)
                {
                    bool isChecked = Convert.ToBoolean(row.Cells["chk"].Value);
                    if (isChecked)
                    {
                        int judgeId = Convert.ToInt32(row.Cells["JID"].Value);
                        selectedjudges.Add(judgeId);
                    }
                }

                if (selectedjudges.Count == 0)
                {
                    MessageBox.Show("من فضلك اختر عقوبة واحدة علي الأقل للحذف", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult confirm = MessageBox.Show(
                    "هل أنت متأكد من حذف العقوبات المحددة؟",
                    "تأكيد الحذف",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirm == DialogResult.Yes)
                {
                    using (var conn = DbConnection.GetConnection())
                    {
                        conn.Open();
                        foreach (int id in selectedjudges)
                        {
                            string deleteQuery = "DELETE FROM judgement WHERE JudgementID = @id";
                            using (var cmd = new MySqlCommand(deleteQuery, conn))
                            {
                                cmd.Parameters.AddWithValue("@id", id);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }

                    // Remove deleted rows from grid
                    foreach (DataGridViewRow row in personDGV.Rows.Cast<DataGridViewRow>().ToList())
                    {
                        bool isChecked = Convert.ToBoolean(row.Cells["chk"].Value);
                        if (isChecked)
                            personDGV.Rows.Remove(row);
                    }

                    MessageBox.Show("تم حذف البيانات بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    GlobalVars.iD = null;
                    GlobalVars.personID = null;
                    GlobalVars.name = null;
                    GlobalVars.selectedNum = null;

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            };
        }

        private void GetOUTJudgesToRemove()
        {
            lbl2 = new Label();
            lbl2.Text = "العـقـوبـات";
            lbl2.Location = new Point(800, 5);
            lbl2.Size = new Size(300, 50);
            lbl2.Font = new Font("PT Bold Heading", 20);
            this.Controls.Add(lbl2);

            lbl1 = new Label();
            lbl1.Text = "** ( بعد تحديد الصفوف المراد حذفها إضغط علي حـذف ) **";
            lbl1.Location = new Point(350, 20);
            lbl1.Size = new Size(500, 25);
            lbl1.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            this.Controls.Add(lbl1);

            personDGV = CreateDataGridView(10, 70, 980, 520);
            personDGV.AllowUserToAddRows = false;
            personDGV.ReadOnly = false; // allow checkbox clicks

            // Checkbox column
            DataGridViewCheckBoxColumn chk = new DataGridViewCheckBoxColumn();
            chk.HeaderText = "اختيار";
            chk.Name = "chk";
            chk.Width = 70;
            personDGV.Columns.Insert(0, chk);

            // Other columns
            personDGV.Columns.Add("JID", "JID");
            personDGV.Columns.Add("Name", "الاســم");
            personDGV.Columns.Add("ExUnit", "الوحدة التابع لها");

            personDGV.Columns.Add("Jidentifier", "النوع");
            personDGV.Columns.Add("Jreason", "السبب");
            personDGV.Columns.Add("JudgementPeriod", "المدة");
            personDGV.Columns.Add("FromDate", "مـن");
            personDGV.Columns.Add("ToDate", "إلـي");
            personDGV.Columns.Add("JComma", "الآمر");
            personDGV.Columns.Add("Notes", "ملاحظات");

            personDGV.Columns["Jidentifier"].Width = 70;
            personDGV.Columns["Jreason"].Width = 250;
            personDGV.Columns["JudgementPeriod"].Width = 70;
            personDGV.Columns["FromDate"].Width = 100;
            personDGV.Columns["ToDate"].Width = 100;
            personDGV.Columns["JComma"].Width = 150;
            personDGV.Columns["Name"].Width = 200;
            personDGV.Columns["ExUnit"].Width = 150;
            personDGV.Columns["Notes"].Width = 150;

            personDGV.Columns["JID"].Visible = false;
            personDGV.Columns["Name"].Visible = true;
            personDGV.Columns["ExUnit"].Visible = true;

            personDGV.ColumnHeadersDefaultCellStyle.Font = new Font("PT Bold Heading", 13);
            personDGV.DefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            personDGV.ColumnHeadersHeight = 40;
            personDGV.RowTemplate.Height = 40;
            personDGV.AllowUserToResizeColumns = false;
            personDGV.AllowUserToResizeRows = false;
            personDGV.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            personDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            personDGV.EnableHeadersVisualStyles = false;
            personDGV.RowHeadersWidth = 5;

            personDGV.RightToLeft = RightToLeft.Yes;

            personDGV.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            personDGV.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            personDGV.DefaultCellStyle.Padding = new Padding(5);

            // Load data
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string query = @"
SELECT 
    JudgementID,
    JudgementReason, 
    JudgementPeriod,
    FromDate, 
    ToDate,
    JudgementCommander, 
    FullName,
    ExternalUnit,
    notes,
    Identifier
FROM judgement 
WHERE PersonID IS NULL;";


                using (var cmd = new MySqlCommand(query, conn))
                {


                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            GlobalVars.fromYear = Convert.ToDateTime(reader["FromDate"]).Year.ToString();
                            GlobalVars.fromMonth = Convert.ToDateTime(reader["FromDate"]).Month.ToString();
                            GlobalVars.fromDay = Convert.ToDateTime(reader["FromDate"]).Day.ToString();
                            GlobalVars.toYear = Convert.ToDateTime(reader["ToDate"]).Year.ToString();
                            GlobalVars.toMonth = Convert.ToDateTime(reader["ToDate"]).Month.ToString();
                            GlobalVars.toDay = Convert.ToDateTime(reader["ToDate"]).Day.ToString();
                            personDGV.Rows.Add(
                                false,
                                reader["JudgementID"].ToString(),
                                reader["FullName"].ToString(),
                                reader["ExternalUnit"].ToString(),
                                reader["Identifier"].ToString(),
                                reader["JudgementReason"].ToString(),
                                reader["JudgementPeriod"].ToString(),
                                Convert.ToDateTime(reader["FromDate"]).ToString("yyyy-MM-dd"),
                                Convert.ToDateTime(reader["ToDate"]).ToString("yyyy-MM-dd"),
                                reader["JudgementCommander"].ToString(),
                                reader["notes"].ToString()
                            );
                        }
                    }
                }
            }

            // Delete button
            RemovalBtn = CreateInsertBtn(400, 600, 250, 50, "حـذف", this);
            RemovalBtn.Click += (s, e) =>
            {
                List<int> selectedjudges = new List<int>();

                // Collect IDs of checked rows
                foreach (DataGridViewRow row in personDGV.Rows)
                {
                    bool isChecked = Convert.ToBoolean(row.Cells["chk"].Value);
                    if (isChecked)
                    {
                        int judgeId = Convert.ToInt32(row.Cells["JID"].Value);
                        selectedjudges.Add(judgeId);
                    }
                }

                if (selectedjudges.Count == 0)
                {
                    MessageBox.Show("من فضلك اختر عقوبة واحدة علي الأقل للحذف", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult confirm = MessageBox.Show(
                    "هل أنت متأكد من حذف العقوبات المحددة؟",
                    "تأكيد الحذف",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirm == DialogResult.Yes)
                {
                    using (var conn = DbConnection.GetConnection())
                    {
                        conn.Open();
                        foreach (int id in selectedjudges)
                        {
                            string deleteQuery = "DELETE FROM judgement WHERE JudgementID = @id";
                            using (var cmd = new MySqlCommand(deleteQuery, conn))
                            {
                                cmd.Parameters.AddWithValue("@id", id);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }

                    // Remove deleted rows from grid
                    foreach (DataGridViewRow row in personDGV.Rows.Cast<DataGridViewRow>().ToList())
                    {
                        bool isChecked = Convert.ToBoolean(row.Cells["chk"].Value);
                        if (isChecked)
                            personDGV.Rows.Remove(row);
                    }

                    MessageBox.Show("تم حذف البيانات بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    GlobalVars.iD = null;
                    GlobalVars.personID = null;
                    GlobalVars.name = null;
                    GlobalVars.selectedNum = null;

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            };
        }


        private void GetThings()
        {
            lbl2 = new Label();
            lbl2.Text = "المواقف العائلية";
            lbl2.Location = new Point(800, 5);
            lbl2.Size = new Size(300, 50);
            lbl2.Font = new Font("PT Bold Heading", 20);
            this.Controls.Add(lbl2);


            lbl1 = new Label();
            lbl1.Text = "** ( إضـغـط علـي الصـف مرتيـن لتعديـل الموقف ) **";
            lbl1.Location = new Point(400, 20);
            lbl1.Size = new Size(350, 25);
            lbl1.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            this.Controls.Add(lbl1);

            personDGV = CreateDataGridView(10, 70, 980, 580);
            personDGV.AllowUserToAddRows = false;
            personDGV.ReadOnly = true;

            personDGV.Columns.Add("tID", "tID");
            personDGV.Columns.Add("WorkIN", "العمل بالوحدة");
            personDGV.Columns.Add("WorkOUT", "العمل خارج الوحدة");
            personDGV.Columns.Add("Level", "المستوي الثقافي");
            personDGV.Columns.Add("Martial", "الحالة الاجتماعية");
            personDGV.Columns.Add("Cause", "الموقف");
            personDGV.Columns.Add("CauseSolu", "الاجراء المتخذ");
            personDGV.Columns["WorkIN"].Width = 150;
            personDGV.Columns["WorkOUT"].Width = 150;
            personDGV.Columns["Level"].Width = 150;
            personDGV.Columns["Martial"].Width = 150;
            personDGV.Columns["Cause"].Width = 200;
            personDGV.Columns["CauseSolu"].Width = 200;
            personDGV.Columns["tID"].Visible = false;

            personDGV.ColumnHeadersDefaultCellStyle.Font = new Font("PT Bold Heading", 13);
            personDGV.DefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            personDGV.ColumnHeadersHeight = 60;
            personDGV.RowTemplate.Height = 40;
            personDGV.AllowUserToResizeColumns = false;
            personDGV.AllowUserToResizeRows = false;
            personDGV.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            personDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            personDGV.EnableHeadersVisualStyles = false;
            personDGV.RowHeadersWidth = 5;

            personDGV.RightToLeft = RightToLeft.Yes;

            personDGV.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            personDGV.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            personDGV.DefaultCellStyle.Padding = new Padding(0, 5, 0, 5);



            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string query = @"
    SELECT 
        ThingID,
        WorkIn,
        WorkOut,
        ClutLevel,
        MartialStatus,
        Cause,
        CauseSituation
    FROM things 
    WHERE PersonID = @personID;";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@personID", GlobalVars.personID);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            personDGV.Rows.Add(
                                reader["ThingID"].ToString(),
                                reader["WorkIn"].ToString(),
                                reader["WorkOut"].ToString(),
                                reader["ClutLevel"].ToString(),
                                reader["MartialStatus"].ToString(),
                                reader["Cause"].ToString(),
                                reader["CauseSituation"].ToString()
                            );
                        }
                    }
                }
            }


            personDGV.CellDoubleClick += (s, e) =>
            {
                Dgv_CellDoubleClick(personDGV, e.RowIndex, "things");
            };

        }


        private void GetThingsToRemove()
        {
            lbl2 = new Label();
            lbl2.Text = "المواقف العائلية";
            lbl2.Location = new Point(800, 5);
            lbl2.Size = new Size(300, 50);
            lbl2.Font = new Font("PT Bold Heading", 20);
            this.Controls.Add(lbl2);

            lbl1 = new Label();
            lbl1.Text = "** ( بعد تحديد الصفوف المراد حذفها إضغط علي حـذف ) **";
            lbl1.Location = new Point(350, 20);
            lbl1.Size = new Size(500, 25);
            lbl1.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            this.Controls.Add(lbl1);

            personDGV = CreateDataGridView(10, 70, 980, 520);
            personDGV.AllowUserToAddRows = false;
            personDGV.ReadOnly = false; // allow checkbox clicks

            // Checkbox column
            DataGridViewCheckBoxColumn chk = new DataGridViewCheckBoxColumn();
            chk.HeaderText = "اختيار";
            chk.Name = "chk";
            chk.Width = 70;
            personDGV.Columns.Insert(0, chk);

            // Other columns
            personDGV.Columns.Add("tID", "tID");
            personDGV.Columns.Add("WorkIN", "العمل بالوحدة");
            personDGV.Columns.Add("WorkOUT", "العمل خارج الوحدة");
            personDGV.Columns.Add("Level", "المستوي الثقافي");
            personDGV.Columns.Add("Martial", "الحالة الاجتماعية");
            personDGV.Columns.Add("Cause", "الموقف");
            personDGV.Columns.Add("CauseSolu", "الاجراء المتخذ");
            personDGV.Columns["WorkIN"].Width = 150;
            personDGV.Columns["WorkOUT"].Width = 150;
            personDGV.Columns["Level"].Width = 150;
            personDGV.Columns["Martial"].Width = 150;
            personDGV.Columns["Cause"].Width = 200;
            personDGV.Columns["CauseSolu"].Width = 200;
            personDGV.Columns["tID"].Visible = false;

            personDGV.ColumnHeadersDefaultCellStyle.Font = new Font("PT Bold Heading", 13);
            personDGV.DefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            personDGV.ColumnHeadersHeight = 60;
            personDGV.RowTemplate.Height = 40;
            personDGV.AllowUserToResizeColumns = false;
            personDGV.AllowUserToResizeRows = false;
            personDGV.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            personDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            personDGV.EnableHeadersVisualStyles = false;
            personDGV.RowHeadersWidth = 5;

            personDGV.RightToLeft = RightToLeft.Yes;
            personDGV.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            personDGV.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            personDGV.DefaultCellStyle.Padding = new Padding(0, 5, 0, 5);

            // Load data
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string query = @"
    SELECT 
        ThingID,
        WorkIn,
        WorkOut,
        ClutLevel,
        MartialStatus,
        Cause,
        CauseSituation
    FROM things 
    WHERE PersonID = @personID;";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@personID", GlobalVars.personID);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            personDGV.Rows.Add(
                                false,
                                reader["ThingID"].ToString(),
                                reader["WorkIn"].ToString(),
                                reader["WorkOut"].ToString(),
                                reader["ClutLevel"].ToString(),
                                reader["MartialStatus"].ToString(),
                                reader["Cause"].ToString(),
                                reader["CauseSituation"].ToString()
                            );
                        }
                    }
                }
            }

            // Delete button
            RemovalBtn = CreateInsertBtn(400, 600, 250, 50, "حـذف", this);
            RemovalBtn.Click += (s, e) =>
            {
                List<int> selectedThings = new List<int>();

                // Collect IDs of checked rows
                foreach (DataGridViewRow row in personDGV.Rows)
                {
                    bool isChecked = Convert.ToBoolean(row.Cells["chk"].Value);
                    if (isChecked)
                    {
                        int thingId = Convert.ToInt32(row.Cells["tID"].Value);
                        selectedThings.Add(thingId);
                    }
                }

                if (selectedThings.Count == 0)
                {
                    MessageBox.Show("من فضلك اختر موقف واحد علي الأقل للحذف", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult confirm = MessageBox.Show(
                    "هل أنت متأكد من حذف الاختبارات المحددة؟",
                    "تأكيد الحذف",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirm == DialogResult.Yes)
                {
                    using (var conn = DbConnection.GetConnection())
                    {
                        conn.Open();
                        foreach (int id in selectedThings)
                        {
                            string deleteQuery = "DELETE FROM things WHERE ThingID = @id";
                            using (var cmd = new MySqlCommand(deleteQuery, conn))
                            {
                                cmd.Parameters.AddWithValue("@id", id);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }

                    // Remove deleted rows from grid
                    foreach (DataGridViewRow row in personDGV.Rows.Cast<DataGridViewRow>().ToList())
                    {
                        bool isChecked = Convert.ToBoolean(row.Cells["chk"].Value);
                        if (isChecked)
                            personDGV.Rows.Remove(row);
                    }

                    MessageBox.Show("تم حذف البيانات بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    GlobalVars.iD = null;
                    GlobalVars.personID = null;
                    GlobalVars.name = null;
                    GlobalVars.selectedNum = null;

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            };
        }


        private void RegisterAbsence()
        {
            lbl2 = new Label();
            lbl2.Text = "الـغـيـاب";
            lbl2.Location = new Point(850, 5);
            lbl2.Size = new Size(300, 50);
            lbl2.Font = new Font("PT Bold Heading", 20);
            this.Controls.Add(lbl2);

            lbl1 = new Label();
            lbl1.Text = "** ( إضـغـط علـي الصـف مرتيـن لتسجيل العودة ) **";
            lbl1.Location = new Point(450, 20);
            lbl1.Size = new Size(350, 25);
            lbl1.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            this.Controls.Add(lbl1);

            personDGV = CreateDataGridView(10, 70, 980, 520);
            personDGV.AllowUserToAddRows = false;
            personDGV.ReadOnly = false; // allow checkbox clicks
             

            // Other columns
            personDGV.Columns.Add("absID", "absID");
            personDGV.Columns.Add("AbsDate", "تـاريـخ الـغـيـاب");
            personDGV.Columns.Add("AbsHour", "سـعـت الـغـيـاب");
            personDGV.Columns["AbsDate"].Width = 500;
            personDGV.Columns["AbsHour"].Width = 500;
            personDGV.Columns["absID"].Visible = false;

            personDGV.ColumnHeadersDefaultCellStyle.Font = new Font("PT Bold Heading", 13);
            personDGV.DefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            personDGV.ColumnHeadersHeight = 60;
            personDGV.RowTemplate.Height = 40;
            personDGV.AllowUserToResizeColumns = false;
            personDGV.AllowUserToResizeRows = false;
            personDGV.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            personDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            personDGV.EnableHeadersVisualStyles = false;
            personDGV.RowHeadersWidth = 5;

            personDGV.RightToLeft = RightToLeft.Yes;
            personDGV.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            personDGV.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            personDGV.DefaultCellStyle.Padding = new Padding(0, 5, 0, 5);

            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string query = @"
    SELECT 
        AbsID,
        AbsDate,
        AbsHour
    FROM absent 
    WHERE PersonID = @personID;";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@personID", GlobalVars.personID);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            personDGV.Rows.Add(
                                reader["AbsID"].ToString(),
                                Convert.ToDateTime(reader["AbsDate"]).ToString("yyyy-MM-dd"),
                                reader["AbsHour"].ToString()
                            );
                        }
                    }
                }
            }

            personDGV.CellDoubleClick += (s, e) =>
            {
                Dgv_CellDoubleClick(personDGV, e.RowIndex, "absence");
            };
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            //LoadPersons(txtSearch.Text);
        }

        private void Dgv_CellDoubleClick(DataGridView dgv, int rowIndex,string selectedEvent)
        {
            if (rowIndex >= 0)
            {
                switch (selectedEvent)
                {
                    case "persons":
                        GlobalVars.iD = dgv.Rows[rowIndex].Cells["ID"].Value.ToString();
                        GlobalVars.name = dgv.Rows[rowIndex].Cells["Name"].Value.ToString();
                        GlobalVars.personID = dgv.Rows[rowIndex].Cells["personId"].Value.ToString();

                        this.DialogResult = DialogResult.OK;
                        this.Close();
                        break;

                    case "breaks":
                        GlobalVars.selectedNum = dgv.Rows[rowIndex].Cells["BreakID"].Value.ToString();
                        GlobalVars.selectedBreakType = dgv.Rows[rowIndex].Cells["BreakType"].Value.ToString();
                        GlobalVars.selectedBreakReward = dgv.Rows[rowIndex].Cells["Reward"].Value.ToString();
                        GlobalVars.selectedBreakPen = dgv.Rows[rowIndex].Cells["Pen"].Value.ToString();
                        GlobalVars.selectedBreakComm = dgv.Rows[rowIndex].Cells["Comm"].Value.ToString();

                        this.DialogResult = DialogResult.OK;
                        this.Close();

                        break;

                    case "missions":
                        GlobalVars.selectedNum = dgv.Rows[rowIndex].Cells["MissionID"].Value.ToString();
                        GlobalVars.selectedBreakType = dgv.Rows[rowIndex].Cells["Mission"].Value.ToString();

                        this.DialogResult = DialogResult.OK;
                        this.Close();
                        break;

                    case "judgements":

                        GlobalVars.selectedNum = dgv.Rows[rowIndex].Cells["JID"].Value.ToString();
                        GlobalVars.selectedJReason = dgv.Rows[rowIndex].Cells["Jreason"].Value.ToString();
                        GlobalVars.selectedJPeriod = dgv.Rows[rowIndex].Cells["JudgementPeriod"].Value.ToString();
                        GlobalVars.selectedJComm = dgv.Rows[rowIndex].Cells["JComma"].Value.ToString();
                        GlobalVars.selectedJName = dgv.Rows[rowIndex].Cells["Name"].Value.ToString();
                        GlobalVars.selectedJXunit = dgv.Rows[rowIndex].Cells["ExUnit"].Value.ToString();
                        GlobalVars.selectedJIdent = dgv.Rows[rowIndex].Cells["Jidentifier"].Value.ToString();
                        GlobalVars.selectedJNotes = dgv.Rows[rowIndex].Cells["Notes"].Value.ToString();



                        this.DialogResult = DialogResult.OK;
                        this.Close();

                        break;

                    case "absence":
                        new RecordAbsenceForm(this).ShowDialog();
                        GlobalVars.selectedNum = dgv.Rows[rowIndex].Cells["absID"].Value.ToString();
                        GlobalVars.AbsenceVSbackDate = Convert.ToDateTime(dgv.Rows[rowIndex].Cells["AbsDate"].Value);
                        break;

                    case "things":
                        GlobalVars.selectedNum = dgv.Rows[rowIndex].Cells["tID"].Value.ToString();
                        GlobalVars.selectedWorkIN = dgv.Rows[rowIndex].Cells["WorkIN"].Value.ToString();
                        GlobalVars.selectedWorkOUT = dgv.Rows[rowIndex].Cells["WorkOUT"].Value.ToString();
                        GlobalVars.selectedLevel = dgv.Rows[rowIndex].Cells["Level"].Value.ToString();
                        GlobalVars.selectedMartial = dgv.Rows[rowIndex].Cells["Martial"].Value.ToString();
                        GlobalVars.selectedCause = dgv.Rows[rowIndex].Cells["Cause"].Value.ToString();
                        GlobalVars.selectedCauseSolution = dgv.Rows[rowIndex].Cells["CauseSolu"].Value.ToString();

                        this.DialogResult = DialogResult.OK;
                        this.Close();
                        break;

                    case "fit":
                        GlobalVars.selectedNum = dgv.Rows[rowIndex].Cells["TestID"].Value.ToString();
                        GlobalVars.selectedTestParameter1 = dgv.Rows[rowIndex].Cells["PushUps"].Value.ToString();
                        GlobalVars.selectedTestParameter2 = dgv.Rows[rowIndex].Cells["SitUps"].Value.ToString();
                        GlobalVars.selectedTestParameter3 = dgv.Rows[rowIndex].Cells["Running"].Value.ToString();
                        GlobalVars.selectedTestParameter4 = dgv.Rows[rowIndex].Cells["PullUps"].Value.ToString();

                        this.DialogResult = DialogResult.OK;
                        this.Close();
                        break;

                    case "shoot":
                        GlobalVars.selectedNum = dgv.Rows[rowIndex].Cells["TestID"].Value.ToString();
                        GlobalVars.selectedTestParameter1 = dgv.Rows[rowIndex].Cells["Score"].Value.ToString();

                        this.DialogResult = DialogResult.OK;
                        this.Close();
                        break;

                    default:
                        break;
                }


            }
        }


        private DataGridView CreateDataGridView(int xLoc, int yLoc, int xSize, int ySize)
        {
            DataGridView dataGridView = new DataGridView
            {
                Location = new Point(xLoc, yLoc),
                Size = new Size(xSize, ySize),
                RightToLeft = RightToLeft.Yes,
            };



            this.Controls.Add(dataGridView);
            return dataGridView;
        }

        private string NormalizeArabic(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return "";

            return input
                .Replace("أ", "ا")
                .Replace("إ", "ا")
                .Replace("آ", "ا")
                .Replace("ى", "ي")
                .Replace("ة", "ه")
                .Replace("ؤ", "و")
                .Replace("ئ", "ي")
                .Replace("ٱ", "ا")
                .Replace(" ", "") // remove spaces for compound names
                .Trim();
        }

        private void GridViewSearch(string searchQuery, string cellName)
        {
            string normalizedSearch = NormalizeArabic(searchQuery);

            foreach (DataGridViewRow row in personDGV.Rows)
            {
                if (row.IsNewRow) continue;

                string cellValue = NormalizeArabic(row.Cells[cellName].Value?.ToString());

                if (!string.IsNullOrEmpty(cellValue) && cellValue.Contains(normalizedSearch))
                {
                    row.Visible = true;
                }
                else
                {
                    row.Visible = false;
                }
            }
        }


        private Button CreateInsertBtn(int xLoc, int yLoc, int xSize, int ySize, string txt, Form frm)
        {
            Button btn = new Button
            {
                Location = new Point(xLoc, yLoc),
                Size = new Size(xSize, ySize),
                Text = $"{txt}",
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                Font = new Font("segoe ui", 16, FontStyle.Bold),
                FlatStyle = FlatStyle.Standard,
                FlatAppearance = { BorderSize = 0, BorderColor = Color.White },
                // Assuming you have an image named addPerson in your resources
            };




            frm.Controls.Add(btn);
            return btn;
        }
    }
}
