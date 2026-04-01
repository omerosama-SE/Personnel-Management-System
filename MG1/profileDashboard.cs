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
    public partial class ProfileDashboard : Form
    {
        public ProfileDashboard(int personID)
        {
            InitializeComponent();
            CenterToParent();

            // Optional: offset after center
            int offsetX = 0; // move 50px right
            int offsetY = 30; // move 30px down
            this.Location = new Point(this.Location.X + offsetX, this.Location.Y + offsetY);
            this.Text = GlobalVars.activeUnitName;
            this.Icon = AppIconsHelper.appIco;

            Panel profilePanel = new Panel();
            profilePanel.Location = new Point(0, 0);
            profilePanel.Size = new Size(this.Width, this.Height);
            profilePanel.BackColor = Color.White;
            

            int screenWidth = this.Width;
            int screenHeight = this.Height;

            int screenWdth = screenWidth - 703; // 615 is the width of the header label

            CreateHeadLbl(screenWdth / 2, 10, 703, 52, "الـمـلـف الـشـخـصـي", profilePanel);



            Panel photoPnl = new Panel
            {
                Location = new Point(30, 50),
                Size = new Size(180, 200),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            TabControl dataControl = new TabControl
            {
                Location = new Point(5, 80),
                Size = new Size(this.Width - 30, this.Height), // Adjust size as needed
                Name = "infoControl",
                //Dock = DockStyle.Fill,              // Stretch to fill form
                Alignment = TabAlignment.Top,       // Where tabs appear (Top, Bottom, Left, Right)
                Multiline = true,                   // Allow multiple rows of tabs
                SizeMode = TabSizeMode.Normal,      // Normal, FillToRight, Fixed
                ItemSize = new System.Drawing.Size(120, 30), // Tab size (when Fixed)
                Appearance = TabAppearance.Normal,  // Normal or Buttons
                RightToLeft = RightToLeft.Yes, // Right-to-left layout
                RightToLeftLayout = true,// Ensure content aligns correctly
                Font = new Font("Segoe UI", 12, FontStyle.Bold),


            };

            dataControl.Padding = new System.Drawing.Point(25, 4);

            
            TabPage  personalInfoTab = new TabPage
            {
                Text = "البيـانـات الشخصيـة",
                BackColor = Color.White,

            };

            TabPage FitInfoTab = new TabPage
            {
                Text = "نتائـج اختبـارات اللياقـة",
                BackColor = Color.White
            };


            TabPage ShootInfoTab = new TabPage
            {
                Text = "نتائـج الرمـايــة",
                BackColor = Color.White
            };


            TabPage FamilyInfoTab = new TabPage
            {
                Text = "المواقـف الاسريـة والعائليـة",
                BackColor = Color.White
            };

            TabPage BreaksTab = new TabPage
            {
                Text = "الأجـازات / المِنـح",
                BackColor = Color.White
            };

            TabPage PenaltiesGrantsTab = new TabPage
            {
                Text = "العقـوبـات",
                BackColor = Color.White
            };



            //personalTab
            CreateInfoLabels(1110, 20, "رقم عسكـري / تحقيق شخصيـة", personalInfoTab); //80 +
            CreateInfoLabels(1110, 100, "رتبـة / درجـة", personalInfoTab);
            CreateInfoLabels(1110, 180, "الاســم", personalInfoTab);
            CreateInfoLabels(1110, 260, "الســلاح", personalInfoTab);
            CreateInfoLabels(1110, 340, "الوحدة", personalInfoTab);
            CreateInfoLabels(1110, 420, "التسكين العملياتي", personalInfoTab);
            CreateInfoLabels(750, 20, "تاريـخ التجنيـد / التخـرج", personalInfoTab);
            CreateInfoLabels(750, 100, "تاريـخ التسريـح", personalInfoTab);
            CreateInfoLabels(750, 180, "المؤهـل الدراسـي", personalInfoTab);
            CreateInfoLabels(750, 260, "العمل القائم به بالوحدة", personalInfoTab);
            CreateInfoLabels(750, 340, "العمل القائم به بالخارج", personalInfoTab);
            CreateInfoLabels(650, 420, "مقاس القناع", personalInfoTab);
            //CreateInfoLabels(390, 20, "تاريـخ الميـلاد", personalInfoTab);
            CreateInfoLabels(390, 20, "جهـة الميـلاد", personalInfoTab);
            CreateInfoLabels(390, 100, "محـل الإقامـة", personalInfoTab);
            CreateInfoLabels(390, 180, "الحالـة الإجتمـاعيـة", personalInfoTab);
            CreateInfoLabels(390, 260, "مستوي دخل الأسرة", personalInfoTab);
            CreateInfoLabels(20, 260, "رقـم التليـفـون", personalInfoTab);
            CreateInfoLabels(390, 340, "الديـانـة", personalInfoTab);
            CreateInfoLabels(390, 420, "فصيلة الدم", personalInfoTab);
            CreateInfoLabels(1, 20, "صـورة شخـصـيـة", personalInfoTab);
            personalInfoTab.Controls.Add(photoPnl);
            //
            TextBox[] personalBoxes = new TextBox[19];


            (int x, int y, int width, string placeholder)[] boxData = new (int, int, int, string)[]
            {
(1010, 50, 300, ""),//رقم عسكري
(1010, 130, 300, ""),// رتبة
(1010, 210, 300, ""),// اسم
(1010, 290, 300, ""),// سلاح
(1010, 370, 300, ""),// وحدة



(650, 50, 300, ""),// تاريخ التجنيد
(650, 130, 300, ""),// تاريخ التسريح
(650, 210, 300, ""),// المؤهل الدراسي
(650, 290, 300, ""),// العمل القائم به بالوحدة
(650, 370, 300, ""),// العمل القائم به بالخارج



(240, 50, 350, ""),// جهة الميلاد
(240, 130, 350, ""),// محل الاقامة
(240, 210, 350, ""),// الحالة الاجتماعية
(240, 290, 350, ""),// مستوي دخل الأسرة

(240, 370, 350, ""),
(20, 290, 200, ""),

(910, 450, 400, ""),// تسكين عملياتي 16
(650, 450, 200, ""),// مقاس القناع 17 
(390 , 450, 200, ""),// 18 فصيلة الدم
            };



            for (int i = 0; i < boxData.Length; i++)
            {
                personalBoxes[i] = new TextBox
                {
                    Location = new Point(boxData[i].x, boxData[i].y),
                    Size = new Size(boxData[i].width, 40),
                    Font = new Font("Segoe UI", 12,FontStyle.Bold),
                    RightToLeft = RightToLeft.Yes,
                    BorderStyle = BorderStyle.Fixed3D,
                    PlaceholderText = boxData[i].placeholder,
                    Enabled = false
                };

                personalInfoTab.Controls.Add(personalBoxes[i]);
            }
            //
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string query = @"
            SELECT p.*, r.RankName, r.RankImage
            FROM Person p
            LEFT JOIN MilitaryRank r ON p.RankID = r.RankID
            WHERE p.PersonID = @personId";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@personId", personID);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int rankid = Convert.ToInt32(reader["RankID"]);

                        switch (rankid)
                        {
                            case 1:
                                personalBoxes[1].Text = "جندي";
                                break;
                            case 2:
                                personalBoxes[1].Text = "عريف";
                                break;
                            case 3:
                                personalBoxes[1].Text = "رقيب";
                                break;
                            case 4:
                                personalBoxes[1].Text = "رقيب أول";
                                break;
                            case 5:
                                personalBoxes[1].Text = "مساعد";
                                break;
                            case 6:
                                personalBoxes[1].Text = "مساعد أول";
                                break;
                            case 7:
                                personalBoxes[1].Text = "ملازم";
                                break;
                            case 8:
                                personalBoxes[1].Text = "ملازم أول";
                                break;
                            case 9:
                                personalBoxes[1].Text = "نقيب";
                                break;
                            case 10:
                                personalBoxes[1].Text = "رائد";
                                break;
                            case 11:
                                personalBoxes[1].Text = "مقدم";
                                break;
                            case 12:
                                personalBoxes[1].Text = "عقيد";
                                break;
                            case 13:
                                personalBoxes[1].Text = "عميد";
                                break;
                            case 14:
                                personalBoxes[1].Text = "لواء";
                                break;
                            case 15:
                                personalBoxes[1].Text = "نقيب أح";
                                break;
                            case 16:
                                personalBoxes[1].Text = "رائد أح";
                                break;
                            case 17:
                                personalBoxes[1].Text = "مقدم أح";
                                break;
                            case 18:
                                personalBoxes[1].Text = "عقيد أح";
                                break;
                            case 19:
                                personalBoxes[1].Text = "عميد أح";
                                break;
                            case 20:
                                personalBoxes[1].Text = "لواء أح";
                                break;
                            case 21:
                                personalBoxes[1].Text = "ملازم شرف";
                                break;
                            case 22:
                                personalBoxes[1].Text = "ملازم أول شرف";
                                break;
                            case 23:
                                personalBoxes[1].Text = "نقيب شرف";
                                break;
                            case 24:
                                personalBoxes[1].Text = "رائد شرف";
                                break;
                            default:
                                personalBoxes[1].Text = "غير معروف";
                                break;
                        }

                        // Fill textboxes
                        personalBoxes[2].Text = SafeGetString(reader, "FullName");
                        personalBoxes[0].Text = SafeGetString(reader, "MilitaryID");
                        personalBoxes[3].Text = SafeGetString(reader, "MilitarySpecial");
                        personalBoxes[4].Text = SafeGetString(reader, "UnitName");
                        personalBoxes[11].Text = SafeGetString(reader, "CurrentPlace");
                        personalBoxes[7].Text = SafeGetString(reader, "Qualification");
                        personalBoxes[12].Text = SafeGetString(reader, "MartialStatus");
                        personalBoxes[8].Text = SafeGetString(reader, "inWork");
                        personalBoxes[9].Text = SafeGetString(reader, "outWork");
                        personalBoxes[10].Text = SafeGetString(reader, "PlaceOfBirth");
                        personalBoxes[13].Text = SafeGetString(reader, "familyIncome");
                        personalBoxes[15].Text = SafeGetString(reader, "Phone");
                        personalBoxes[14].Text = SafeGetString(reader, "Religion");
                        personalBoxes[16].Text = SafeGetString(reader, "WarPosition");
                        personalBoxes[17].Text = SafeGetString(reader, "Mask");
                        personalBoxes[18].Text = SafeGetString(reader, "Blood");



                        // التواريخ
                        personalBoxes[5].Text = SafeGetDate(reader, "DateOfRecruitment");
                        personalBoxes[6].Text = SafeGetDate(reader, "DateOfRetirement", "متطوع");



                    }
                }
            }





            //// PenaltiesGrantsTab
            CreateInfoCustomLabels(1110, 20, "الحـجـز داخـل الوحـدة", PenaltiesGrantsTab, 16, FontStyle.Regular); //80 +
            DataGridView penaltiesDGV = new DataGridView();
            penaltiesDGV = CreateDataGridView(10, 60, 1300, 250, PenaltiesGrantsTab);
            penaltiesDGV.AllowUserToAddRows = false;
            penaltiesDGV.ReadOnly = true;
            penaltiesDGV.Columns.Add("Numbering", "م");
            penaltiesDGV.Columns.Add("Reason", "سـبـب العـقـوبـة");
            penaltiesDGV.Columns.Add("Period", "مـدة العـقـوبـة");
            penaltiesDGV.Columns.Add("From", "مــن");
            penaltiesDGV.Columns.Add("To", "إلـي");
            penaltiesDGV.Columns.Add("Judge", "الآمـر بالعـقـوبـة ");

            penaltiesDGV.Columns["Numbering"].Width = 50;
            penaltiesDGV.Columns["Reason"].Width = 600;
            penaltiesDGV.Columns["Period"].Width = 130;
            penaltiesDGV.Columns["From"].Width = 120;
            penaltiesDGV.Columns["To"].Width = 120;
            penaltiesDGV.Columns["Judge"].Width = 250;

            // control font
            penaltiesDGV.ColumnHeadersDefaultCellStyle.Font = new Font("PT Bold Heading", 14);
            penaltiesDGV.DefaultCellStyle.Font = new Font("Segoe UI", 14    , FontStyle.Regular);
            //---------------------------------------

            // control height
            penaltiesDGV.ColumnHeadersHeight = 60;
            penaltiesDGV.RowTemplate.Height = 80;
            penaltiesDGV.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            penaltiesDGV.AllowUserToResizeRows = false;
            penaltiesDGV.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            penaltiesDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            ////------------------------------

            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string penaltiesQuery = @"
SELECT *
FROM Judges
WHERE PersonID = @personId";

                using (var cmd = new MySqlCommand(penaltiesQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@personId", personID);

                    using (var reader = cmd.ExecuteReader())
                    {
                        int counter = 1;
                        penaltiesDGV.Rows.Clear();

                        while (reader.Read())
                        {
                            penaltiesDGV.Rows.Add(
    counter++,  // Numbering
    SafeGetString(reader, "JudgeReason"),
    SafeGetString(reader, "JudgePeriod"),
    SafeGetDate(reader, "FromDate"),
    SafeGetDate(reader, "ToDate"),
    SafeGetString(reader, "JudgeCommander")
);

                        }
                    }
                }
            }

            Label emptylbl4 = new Label
            {
                Location = new Point(500, 70),
                AutoSize = true,
                Text = "لا يــوجــد",
                Font = new Font("PT Bold Heading", 60, FontStyle.Bold),
                ForeColor = Color.Black,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter
            };

            if (penaltiesDGV.Rows.Count == 0)
            {
                emptylbl4.Visible = true;
            }
            else
            {
                emptylbl4.Visible = false;
            }
            penaltiesDGV.Controls.Add(emptylbl4);


            CreateInfoCustomLabels(1110, 320, "الحـبـس", PenaltiesGrantsTab, 16, FontStyle.Regular);
            DataGridView prisonDGV = new DataGridView();
            prisonDGV = CreateDataGridView(10, 360, 1300, 250, PenaltiesGrantsTab);

            prisonDGV.AllowUserToAddRows = false;
            prisonDGV.ReadOnly = true;
            prisonDGV.Columns.Add("Numbering", "م");
            prisonDGV.Columns.Add("Reason", "سـبـب العـقـوبـة");
            prisonDGV.Columns.Add("Period", "مـدة العـقـوبـة");
            prisonDGV.Columns.Add("From", "مــن");
            prisonDGV.Columns.Add("To", "إلـي");
            prisonDGV.Columns.Add("Judge", "الآمـر بالعـقـوبـة ");

            prisonDGV.Columns["Numbering"].Width = 50;
            prisonDGV.Columns["Reason"].Width = 500;
            prisonDGV.Columns["Period"].Width = 150;
            prisonDGV.Columns["From"].Width = 150;
            prisonDGV.Columns["To"].Width = 150;
            prisonDGV.Columns["Judge"].Width = 257;

            // control font
            prisonDGV.ColumnHeadersDefaultCellStyle.Font = new Font("PT Bold Heading", 12);
            prisonDGV.DefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Regular);
            //---------------------------------------
            prisonDGV.ColumnHeadersHeight = 60;
            prisonDGV.RowTemplate.Height = 80;
            prisonDGV.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            // control height
            prisonDGV.ColumnHeadersHeight = 40;
            prisonDGV.AllowUserToResizeRows = false;
            prisonDGV.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            prisonDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;



            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string query = @"
            SELECT *
            FROM Judgement
            WHERE PersonID = @personId";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@personId", personID);

                    using (var reader = cmd.ExecuteReader())
                    {
                        int counter = 1;

                        while (reader.Read())
                        {
                            prisonDGV.Rows.Add(
     counter++,                                        // Numbering
     SafeGetString(reader, "JudgementReason"),         // Reason
     SafeGetString(reader, "JudgementPeriod"),         // Period
     SafeGetDate(reader, "FromDate"),                  // From
     SafeGetDate(reader, "ToDate"),                    // To
     SafeGetString(reader, "JudgementCommander")       // Judge
 );

                        }
                    }
                }
            }


            Label emptylbl5 = new Label
            {
                Location = new Point(500, 70),
                AutoSize = true,
                Text = "لا يــوجــد",
                Font = new Font("PT Bold Heading", 60, FontStyle.Bold),
                ForeColor = Color.Black,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter
            };

            if (prisonDGV.Rows.Count == 0)
            {
                emptylbl5.Visible = true;
            }
            else
            {
                emptylbl5.Visible = false;
            }
            prisonDGV.Controls.Add(emptylbl5);

            // fitTab

            CreateInfoCustomLabels(1110, 20, "نتائـج الاختبـارات", FitInfoTab, 16, FontStyle.Regular); //80 +
            Label pVlbl1 = new Label
            {
                Location = new Point(780, 20),
                Size = new Size(250, 40),
                Text = "ضــغــط",
                Font = new Font("pt bold heading", 18, FontStyle.Regular),
                ForeColor = ColorTranslator.FromHtml("#5D8AA8"),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label pVlbl2 = new Label
            {
                Location = new Point(580, 20),
                Size = new Size(250, 40),
                Text = "بــطــن",
                Font = new Font("pt bold heading", 18, FontStyle.Regular),
                ForeColor = ColorTranslator.FromHtml("#D4A373"),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label pVlbl3 = new Label
            {
                Location = new Point(385, 20),
                Size = new Size(250, 40),
                Text = "جـري مـعـدل",
                Font = new Font("pt bold heading", 18, FontStyle.Regular),
                ForeColor = ColorTranslator.FromHtml("#7FB77E"),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label pVlbl4= new Label
            {
                Location = new Point(180, 20),
                Size = new Size(250, 40),
                Text = "عـقـلـة",
                Font = new Font("pt bold heading", 18, FontStyle.Regular),
                ForeColor = ColorTranslator.FromHtml("#A084CA"),
                TextAlign = ContentAlignment.MiddleCenter
            };
            DataGridView fitDGV = new DataGridView();
            fitDGV = CreateDataGridView(10, 60, 1300, 550, FitInfoTab);

            fitDGV.AllowUserToAddRows = false;
            fitDGV.ReadOnly = true;
            fitDGV.Columns.Add("Numbering", "م");
            fitDGV.Columns.Add("tstDate", "تاريخ الاختبار");

            fitDGV.Columns.Add("1Count", "عدد");
            fitDGV.Columns.Add("1Percent", "نسبة");

            fitDGV.Columns.Add("2Count", "عدد");
            fitDGV.Columns.Add("2Percent", "نسبة");

            fitDGV.Columns.Add("3Count", "عدد");
            fitDGV.Columns.Add("3Percent", "نسبة");

            fitDGV.Columns.Add("4Count", "عدد");
            fitDGV.Columns.Add("4Percent", "نسبة");


            fitDGV.Columns.Add("TotalPercent", "النسبة الكلية");

            fitDGV.Columns["Numbering"].Width = 50;
            fitDGV.Columns["tstDate"].Width = 250;
            fitDGV.Columns["1Count"].Width = 100;
            fitDGV.Columns["1Percent"].Width = 100;
            fitDGV.Columns["2Count"].Width = 100;
            fitDGV.Columns["2Percent"].Width = 100;
            fitDGV.Columns["3Count"].Width = 100;
            fitDGV.Columns["3Percent"].Width = 100;
            fitDGV.Columns["4Count"].Width = 100;
            fitDGV.Columns["4Percent"].Width = 100;
            fitDGV.Columns["TotalPercent"].Width = 190;


            // control font
            fitDGV.ColumnHeadersDefaultCellStyle.Font = new Font("PT Bold Heading", 14);
            fitDGV.DefaultCellStyle.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            //---------------------------------------

            // control height
            fitDGV.ColumnHeadersHeight = 50;
            fitDGV.AllowUserToResizeRows = false;
            fitDGV.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            fitDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            fitDGV.RowHeadersWidth = 5;
            //--------

            fitDGV.DefaultCellStyle.SelectionBackColor = fitDGV.DefaultCellStyle.BackColor;
            fitDGV.DefaultCellStyle.SelectionForeColor = fitDGV.DefaultCellStyle.ForeColor;
            fitDGV.ClearSelection();

            fitDGV.EnableHeadersVisualStyles = false;
            fitDGV.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            
            fitDGV.Columns[2].HeaderCell.Style.BackColor = ColorTranslator.FromHtml("#5D8AA8");
            fitDGV.Columns[3].HeaderCell.Style.BackColor = ColorTranslator.FromHtml("#5D8AA8");
            fitDGV.Columns[2].DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#5D8AA8");
            fitDGV.Columns[3].DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#5D8AA8");

            fitDGV.Columns[4].HeaderCell.Style.BackColor = ColorTranslator.FromHtml("#D4A373");
            fitDGV.Columns[5].HeaderCell.Style.BackColor = ColorTranslator.FromHtml("#D4A373");
            fitDGV.Columns[4].DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#D4A373");
            fitDGV.Columns[5].DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#D4A373");

            fitDGV.Columns[6].HeaderCell.Style.BackColor = ColorTranslator.FromHtml("#7FB77E");
            fitDGV.Columns[7].HeaderCell.Style.BackColor = ColorTranslator.FromHtml("#7FB77E");
            fitDGV.Columns[6].DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#7FB77E");
            fitDGV.Columns[7].DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#7FB77E");

            fitDGV.Columns[8].HeaderCell.Style.BackColor = ColorTranslator.FromHtml("#A084CA");
            fitDGV.Columns[9].HeaderCell.Style.BackColor = ColorTranslator.FromHtml("#A084CA");
            fitDGV.Columns[8].DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#A084CA");
            fitDGV.Columns[9].DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#A084CA");

            fitDGV.Columns[10].DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#DAA520");
            fitDGV.Columns[10].HeaderCell.Style.BackColor = ColorTranslator.FromHtml("#DAA520");

            //fitDGV.Columns[0].HeaderCell.Style.BackColor = Color.LightGray;
            //fitDGV.Columns[0].DefaultCellStyle.BackColor = Color.LightGray;

            //fitDGV.Columns[1].HeaderCell.Style.BackColor = Color.LightGray;
            //fitDGV.Columns[1].DefaultCellStyle.BackColor = Color.LightGray;

            foreach (DataGridViewColumn col in fitDGV.Columns)
            {
                // تجاهل العمود الأول والأخير
                if (col.Index == 0 ||  col.Index == 1 || col.Index == 10 )
                    continue;

                col.DefaultCellStyle.ForeColor = Color.White;
            }

            foreach (DataGridViewColumn col in fitDGV.Columns)
            {
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }


            fitDGV.RowTemplate.Height = 40;


            FitInfoTab.Controls.Add(pVlbl1);
            FitInfoTab.Controls.Add(pVlbl2);
            FitInfoTab.Controls.Add(pVlbl3);
            FitInfoTab.Controls.Add(pVlbl4);

            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string breaksQuery = @"
SELECT *
FROM fittests
WHERE PersonID = @personId
ORDER BY TestDate ASC";

                using (var cmd = new MySqlCommand(breaksQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@personId", personID);

                    using (var reader = cmd.ExecuteReader())
                    {
                        int counter = 1;
                        fitDGV.Rows.Clear();

                        while (reader.Read())
                        {
                            fitDGV.Rows.Add(
     counter++,                                        // Numbering
     SafeGetDate(reader, "TestDate"),                  // Date (yyyy-MM-dd) – هيتعامل مع NULL أو 1000-01-01 تلقائياً

     SafeGetString(reader, "PushUps"),                 // PushUps
     SafeGetString(reader, "PushUpsPercent"),          // PushUps %

     SafeGetString(reader, "SitUps"),                  // SitUps
     SafeGetString(reader, "SitUpsPercent"),           // SitUps %

     SafeGetString(reader, "Running"),                 // Running
     SafeGetString(reader, "RunningPercent"),          // Running %

     SafeGetString(reader, "PullUps"),                 // PullUps
     SafeGetString(reader, "PullUpsPercent"),          // PullUps %

     SafeGetString(reader, "TotalPercent")             // Total %
 );

                        }
                    }
                }
            }


            Label emptylbl = new Label
            {
                Location = new Point(350, 150),
                AutoSize = true,
                Text = "لا يــوجــد",
                Font = new Font("PT Bold Heading", 100, FontStyle.Bold),
                ForeColor = Color.Black,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter
            };

            if (fitDGV.Rows.Count == 0)
            {
                emptylbl.Visible = true;
            }
            else
            {
                emptylbl.Visible = false;
            }
            fitDGV.Controls.Add(emptylbl);

            //
            //shoot tab
            // fitTab

            CreateInfoCustomLabels(1110, 20, "نتائـج الاختبارات", ShootInfoTab, 16, FontStyle.Regular); //80 +
            
            DataGridView shootDGV = new DataGridView();
            shootDGV = CreateDataGridView(360, 60, 970, 550, ShootInfoTab);

            shootDGV.AllowUserToAddRows = false;
            shootDGV.ReadOnly = true;
            shootDGV.Columns.Add("Numbering", "م");
            shootDGV.Columns.Add("tstDate", "تاريخ الاختبار");

            shootDGV.Columns.Add("Score", "النتيجة");
            shootDGV.Columns.Add("Result", "التقدير");


            shootDGV.Columns["Numbering"].Width = 60;
            shootDGV.Columns["tstDate"].Width = 305;
            shootDGV.Columns["Score"].Width = 305;
            shootDGV.Columns["Result"].Width = 300;


            // control font
            shootDGV.ColumnHeadersDefaultCellStyle.Font = new Font("PT Bold Heading", 15);
            shootDGV.DefaultCellStyle.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            //---------------------------------------

            // control height
            shootDGV.ColumnHeadersHeight = 50;
            shootDGV.AllowUserToResizeRows = false;
            shootDGV.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            shootDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            shootDGV.RowHeadersWidth = 5;
            //--------

            shootDGV.DefaultCellStyle.SelectionBackColor = shootDGV.DefaultCellStyle.BackColor;
            shootDGV.DefaultCellStyle.SelectionForeColor = shootDGV.DefaultCellStyle.ForeColor;
            shootDGV.ClearSelection();

            shootDGV.EnableHeadersVisualStyles = false;
            shootDGV.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

          

            foreach (DataGridViewColumn col in shootDGV.Columns)
            {
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }


            shootDGV.RowTemplate.Height = 40;


          

            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string shootingQuery = @"
SELECT *
FROM shootingTests
WHERE PersonID = @personId
ORDER BY TestDate ASC";

                using (var cmd = new MySqlCommand(shootingQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@personId", personID);

                    using (var reader = cmd.ExecuteReader())
                    {
                        int counter = 1;
                        shootDGV.Rows.Clear();

                        while (reader.Read())
                        {
                            shootDGV.Rows.Add(
                                         counter++,                                       
                                       SafeGetDate(reader, "TestDate"),               

                                       SafeGetString(reader, "Score"),              
                                       SafeGetString(reader, "ScoreDescri")         

                                         );

                        }
                    }
                }
            }




            Label emptylbl1 = new Label
            {
                Location = new Point(250, 150),
                AutoSize = true,
                Text = "لا يــوجــد",
                Font = new Font("PT Bold Heading", 100, FontStyle.Bold),
                ForeColor = Color.Black,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter
            };

            if (shootDGV.Rows.Count == 0)
            {
                emptylbl1.Visible = true;
            }
            else
            {
                emptylbl1.Visible = false;
            }
            shootDGV.Controls.Add(emptylbl1);




            //


            //// Assume your date column name is "TestDate"
            //fitDGV.Sort(fitDGV.Columns["tstDate"], ListSortDirection.Ascending);

            // thingsTab
            CreateInfoCustomLabels(1110, 20, "المواقف الأسرية", FamilyInfoTab, 16, FontStyle.Regular); //80 +
          
            DataGridView thingsDGV = new DataGridView();
            thingsDGV = CreateDataGridView(10, 60, 1300, 550, FamilyInfoTab);

            thingsDGV.AllowUserToAddRows = false;
            thingsDGV.ReadOnly = true;
            thingsDGV.Columns.Add("Numbering", "م");
            thingsDGV.Columns.Add("WorkIn", "العمل القائم به بالوحدة");
            thingsDGV.Columns.Add("WorkOut", "المهنة قبل التجنيد");
            thingsDGV.Columns.Add("Level", "المستوي الثقافي");
            thingsDGV.Columns.Add("Martial", "الحالة الاجتماعية");
            thingsDGV.Columns.Add("Place", "محل الاقامة");
            thingsDGV.Columns.Add("Cause", "موقف الجندي");
            thingsDGV.Columns.Add("Order", "الاجراء المنفذ\nمن قائد الوحدة");

            thingsDGV.Columns["Numbering"].Width = 50;
            thingsDGV.Columns["WorkIn"].Width = 150;
            thingsDGV.Columns["WorkOut"].Width = 150;
            thingsDGV.Columns["Level"].Width = 150;
            thingsDGV.Columns["Martial"].Width = 150;
            thingsDGV.Columns["Place"].Width = 150;
            thingsDGV.Columns["Cause"].Width = 250;
            thingsDGV.Columns["Order"].Width = 243;


            // control font
            thingsDGV.ColumnHeadersDefaultCellStyle.Font = new Font("PT Bold Heading", 14);
            thingsDGV.DefaultCellStyle.Font = new Font("Segoe UI", 14, FontStyle.Regular);
            //---------------------------------------

            // control height
            thingsDGV.ColumnHeadersHeight = 110;
            thingsDGV.RowTemplate.Height = 40; // Applies to all rows
            thingsDGV.AllowUserToResizeColumns = false;
            thingsDGV.AllowUserToResizeRows = false;
            thingsDGV.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            thingsDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            thingsDGV.EnableHeadersVisualStyles = false;

            thingsDGV.RowHeadersWidth = 5;

            thingsDGV.EnableHeadersVisualStyles = false;
            thingsDGV.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            thingsDGV.ColumnHeadersDefaultCellStyle.BackColor = Color.LightGray;

            // Make all cells wrap text
            thingsDGV.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            // Optional: center text vertically (for nicer appearance)
            thingsDGV.DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopLeft;

            // Make row height auto-size to fit content
            thingsDGV.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            thingsDGV.DefaultCellStyle.SelectionBackColor = thingsDGV.DefaultCellStyle.BackColor;
            thingsDGV.DefaultCellStyle.SelectionForeColor = thingsDGV.DefaultCellStyle.ForeColor;
            thingsDGV.ClearSelection();

            

            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string query = @"
SELECT *
FROM Things t
LEFT JOIN Person p ON t.PersonID = p.PersonID
WHERE t.PersonID = @personId";


                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@personId", personID);

                    using (var reader = cmd.ExecuteReader())
                    {
                        int counter = 1;
                        thingsDGV.Rows.Clear();

                        while (reader.Read())
                        {
                            thingsDGV.Rows.Add(
     counter++,
     SafeGetString(reader, "WorkIn"),           // Work In
     SafeGetString(reader, "WorkOut"),          // Work Out
     SafeGetString(reader, "ClutLevel"),        // Cultural Level
     SafeGetString(reader, "MartialStatus"),    // Martial Status
     SafeGetString(reader, "PlaceOfBirth"),     // Place of Birth
     SafeGetString(reader, "Cause"),            // Cause
     SafeGetString(reader, "CauseSituation")    // Cause Situation
 );

                        }
                    }
                }
            }


            Label emptylbl2 = new Label
            {
                Location = new Point(350, 150),
                AutoSize = true,
                Text = "لا يــوجــد",
                Font = new Font("PT Bold Heading", 100, FontStyle.Bold),
                ForeColor = Color.Black,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter
            };

            if (thingsDGV.Rows.Count == 0)
            {
                emptylbl2.Visible = true;
            }
            else
            {
                emptylbl2.Visible = false;
            }
            thingsDGV.Controls.Add(emptylbl2);

            //


            //// breaksTab
            CreateInfoCustomLabels(1110, 20, "الأجـازات", BreaksTab, 16, FontStyle.Regular); //80 +
            DataGridView breaksDGV = new DataGridView();
            breaksDGV = CreateDataGridView(10, 60, 1300, 520, BreaksTab);

            breaksDGV.AllowUserToAddRows = false;
            breaksDGV.ReadOnly = true;
            breaksDGV.Columns.Add("Numbering", "م");
            breaksDGV.Columns.Add("Reason", "نــوع الأجــازة");
            //breaksDGV.Columns.Add("Period", "مـدة الأجــازة");
            breaksDGV.Columns.Add("From", "مــن");
            breaksDGV.Columns.Add("To", "إلـي");
            breaksDGV.Columns.Add("Reward", "مِـنـحـة");
            breaksDGV.Columns.Add("Rival", "جـِـزاء");
            breaksDGV.Columns.Add("comma", "الآمـر بالمنحـة / الجـزاء");

            breaksDGV.Columns["Numbering"].Width = 50;
            breaksDGV.Columns["Reason"].Width = 250;
            //breaksDGV.Columns["Period"].Width = 100;
            breaksDGV.Columns["From"].Width = 150;
            breaksDGV.Columns["To"].Width = 150;
            breaksDGV.Columns["Reward"].Width = 200;
            breaksDGV.Columns["Rival"].Width = 200;
            breaksDGV.Columns["comma"].Width = 255;

            // control font
            breaksDGV.ColumnHeadersDefaultCellStyle.Font = new Font("PT Bold Heading", 14);
            breaksDGV.DefaultCellStyle.Font = new Font("Segoe UI", 14, FontStyle.Regular);
            //---------------------------------------
           
            breaksDGV.RowTemplate.Height = 40; // Applies to all rows

            // control height
            breaksDGV.ColumnHeadersHeight = 50;
            breaksDGV.AllowUserToResizeRows = false;
            breaksDGV.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            breaksDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;



            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string breaksQuery = @"
SELECT *
FROM Breaks
WHERE PersonID = @personId
ORDER BY DateFrom ASC;";



                using (var cmd = new MySqlCommand(breaksQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@personId", personID);

                    using (var reader = cmd.ExecuteReader())
                    {

                        int counter = 1;
                        breaksDGV.Rows.Clear();

                        while (reader.Read())
                        {

                            //DateTime fromDate = Convert.ToDateTime(reader["DateFrom"]);
                            //DateTime toDate = Convert.ToDateTime(reader["DateTo"]);

                            //// الفرق
                            //TimeSpan diff = toDate - fromDate;

                            //// عدد الأيام
                            //int days = diff.Days;

                            //string daysText = days == 1 ? $"{days} يوم" : $"{days} أيام";

                            breaksDGV.Rows.Add(
     counter++,                                    // Numbering
     SafeGetString(reader, "VacationType"),         // Vacation Type
     SafeGetDate(reader, "DateFrom"),               // From Date
     SafeGetDate(reader, "DateTo"),                 // To Date
     SafeGetString(reader, "Reward"),               // Reward
     SafeGetString(reader, "Penalty"),              // Penalty
     SafeGetString(reader, "commander")             // Commander
 );

                        }
                    }
                }
            }



            Label emptylbl3 = new Label
            {
                Location = new Point(350, 150),
                AutoSize = true,
                Text = "لا يــوجــد",
                Font = new Font("PT Bold Heading", 100, FontStyle.Bold),
                ForeColor = Color.Black,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter
            };

            if (breaksDGV.Rows.Count == 0)
            {
                emptylbl3.Visible = true;
            }
            else
            {
                emptylbl3.Visible = false;
            }
            breaksDGV.Controls.Add(emptylbl3);

            //CreateInfoCustomLabels(1110, 320, "المِـنـح", BreaksTab, 16, FontStyle.Regular); //80 +
            //DataGridView grantsDGV = new DataGridView();
            //grantsDGV = CreateDataGridView(10, 360, 1300, 250, BreaksTab);

            //grantsDGV.AllowUserToAddRows = false;
            //grantsDGV.ReadOnly = true;
            //grantsDGV.Columns.Add("Numbering", "م");
            //grantsDGV.Columns.Add("Reason", "سـبـب الـمِـنـحـة");
            //grantsDGV.Columns.Add("Period", "مـدة الـمِـنـحـة");
            //grantsDGV.Columns.Add("From", "مــن");
            //grantsDGV.Columns.Add("To", "إلـي");
            //grantsDGV.Columns.Add("Judge", "الآمـر بالـمِـنـحـة");

            //grantsDGV.Columns["Numbering"].Width = 50;
            //grantsDGV.Columns["Reason"].Width = 500;
            //grantsDGV.Columns["Period"].Width = 150;
            //grantsDGV.Columns["From"].Width = 150;
            //grantsDGV.Columns["To"].Width = 150;
            //grantsDGV.Columns["Judge"].Width = 257;

            //// control font
            //grantsDGV.ColumnHeadersDefaultCellStyle.Font = new Font("PT Bold Heading", 14);
            //grantsDGV.DefaultCellStyle.Font = new Font("Segoe UI", 14, FontStyle.Regular);
            ////---------------------------------------

            //grantsDGV.RowTemplate.Height = 40; // Applies to all rows

            //// control height
            //grantsDGV.ColumnHeadersHeight = 50;
            //grantsDGV.AllowUserToResizeRows = false;
            //grantsDGV.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            //grantsDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;


            //using (var conn = DbConnection.GetConnection())
            //{
            //    conn.Open();

            //    string grantsQuery = @"
            //SELECT *
            //FROM Rewards
            //WHERE PersonID = @personId";

            //    using (var cmd = new MySqlCommand(grantsQuery, conn))
            //    {
            //        cmd.Parameters.AddWithValue("@personId", personID);

            //        using (var reader = cmd.ExecuteReader())
            //        {
            //            int counter = 1;
            //            grantsDGV.Rows.Clear();

            //            while (reader.Read())
            //            {
            //                grantsDGV.Rows.Add(
            //                    counter++,                                      // Numbering
            //                    reader["GrantReason"].ToString(),              // Reason
            //                    reader["GrantPeriod"].ToString(),              // Period
            //                    reader["FromDate"] is DBNull ? "" : Convert.ToDateTime(reader["FromDate"]).ToString("yyyy-MM-dd"),  // From
            //                    reader["ToDate"] is DBNull ? "" : Convert.ToDateTime(reader["ToDate"]).ToString("yyyy-MM-dd"),      // To
            //                    reader["GrantCommander"].ToString()            // Commander
            //                );
            //            }
            //        }
            //    }
            //}
            ////------------------------------





            dataControl.TabPages.Add(personalInfoTab);
            dataControl.TabPages.Add(FitInfoTab);
            dataControl.TabPages.Add(ShootInfoTab);
            dataControl.TabPages.Add(FamilyInfoTab);
            dataControl.TabPages.Add(BreaksTab);
            dataControl.TabPages.Add(PenaltiesGrantsTab);

            profilePanel.Controls.Add(dataControl);

            this.Controls.Add(profilePanel);
        }

        private void CreateHeadLbl(int xLoc, int yLoc, int xSize, int ySize, string lbl, Panel pnl)
        {
            Label lable6 = new Label
            {
                Location = new Point(xLoc, yLoc),
                Size = new Size(xSize, ySize),
                Text = $"{lbl}",
                Font = new Font("PT Bold Heading", 22),
                ForeColor = Color.Black,
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnl.Controls.Add(lable6);
        }
        private void CreateInfoLabels(int xLoc, int yLoc, string txt, TabPage tabCtrl)
        {
            Label infoLbls = new Label
            {
                Location = new Point(xLoc, yLoc),
                Size = new Size(200, 30),
                Text = $"{txt}",
                Font = new Font("segoe ui", 12, FontStyle.Regular),
                ForeColor = Color.Black,
                RightToLeft = RightToLeft.Yes,

            };


            tabCtrl.Controls.Add(infoLbls);


        }

        private void CreateInfoCustomLabels(int xLoc, int yLoc, string txt, TabPage tabCtrl, int fntSize, FontStyle fntStyle, int xSize = 200)
        {
            Label infoCustomLbls = new Label
            {
                Location = new Point(xLoc, yLoc),
                Size = new Size(xSize, 30),
                Text = $"{txt}",
                Font = new Font("segoe ui", fntSize, fntStyle),
                ForeColor = Color.Black,
                RightToLeft = RightToLeft.Yes,

            };


            tabCtrl.Controls.Add(infoCustomLbls);


        }

        private DataGridView CreateDataGridView(int xLoc, int yLoc, int xSize, int ySize, TabPage tbPG = null)
        {
            DataGridView dataGridView = new DataGridView
            {
                Location = new Point(xLoc, yLoc),
                Size = new Size(xSize, ySize),
                RightToLeft = RightToLeft.Yes,
            };

            tbPG.Controls.Add(dataGridView);

            return dataGridView;
        }

        private string SafeGetString(MySqlDataReader reader, string columnName)
        {
            return reader[columnName] == DBNull.Value ? "" : reader[columnName].ToString();
        }

        private string SafeGetDate(MySqlDataReader reader, string columnName, string specialCase = "")
        {
            if (reader[columnName] == DBNull.Value) return "";

            var date = Convert.ToDateTime(reader[columnName]).ToString("yyyy-MM-dd");
            // لو فيه تاريخ 1000-01-01 اعتبره فاضي
            if (date.Contains("1000-01-01")) return "";
            // لو فيه حالة خاصة زي متطوع
            if (!string.IsNullOrEmpty(specialCase) && date.Contains("1000-11-11")) return specialCase;

            return date;
        }

    }



}





//            ////familyTab
//            CreateInfoLabels(1110, 20, "اسـم الوالـد", familyInfoTab); //80 +
//            CreateInfoLabels(1110, 100, "ديانـة الوالـد", familyInfoTab);
//            CreateInfoLabels(1110, 180, "جنـسـيـة الوالـد", familyInfoTab);
//            CreateInfoLabels(1110, 260, "وظـيفـة الوالـد", familyInfoTab);
//            CreateInfoLabels(1110, 340, "تاريـخ ميـلاد الوالـد", familyInfoTab);
//            CreateInfoLabels(1110, 420, "محـل إقامـة الوالـد", familyInfoTab);
//            CreateInfoLabels(780, 20, "اسـم الوالـدة", familyInfoTab); //80 +
//            CreateInfoLabels(780, 100, "ديانـة الوالـدة", familyInfoTab);
//            CreateInfoLabels(780, 180, "جنـسـيـة الوالـدة", familyInfoTab);
//            CreateInfoLabels(780, 260, "وظـيفـة الوالـدة", familyInfoTab);
//            CreateInfoLabels(780, 340, "تاريـخ ميـلاد الوالـدة", familyInfoTab);
//            CreateInfoLabels(780, 420, "محـل إقامـة الوالـدة", familyInfoTab);
//            CreateInfoLabels(440, 20, "اسـم جـد الوالـد", familyInfoTab); //80 +
//            CreateInfoLabels(440, 100, "ديانـة جـد الوالـد", familyInfoTab);
//            CreateInfoLabels(440, 180, "جنـسـيـة جـد الوالـد", familyInfoTab);
//            CreateInfoLabels(440, 260, "وظـيفـة جـد الوالـد", familyInfoTab);
//            CreateInfoLabels(440, 340, "تاريـخ ميـلاد جـد الوالـد", familyInfoTab);
//            CreateInfoLabels(440, 420, "محـل إقامـة جـد الوالـد", familyInfoTab);
//            CreateInfoLabels(110, 20, "اسـم جـد الوالـدة", familyInfoTab); //80 +
//            CreateInfoLabels(110, 100, "ديانـة جـد الوالـدة", familyInfoTab);
//            CreateInfoLabels(110, 180, "جنـسـيـة جـد الوالـدة", familyInfoTab);
//            CreateInfoLabels(110, 260, "وظـيفـة جـد الوالـدة", familyInfoTab);
//            CreateInfoLabels(110, 340, "تاريـخ ميـلاد جـد الوالـدة", familyInfoTab);
//            CreateInfoLabels(110, 420, "محـل إقامـة جـد الوالـدة", familyInfoTab);


//            TextBox[] familyBoxes = new TextBox[24];

//            (int x, int y, int width, string placeholder)[] familyBoxData = new (int, int, int, string)[]
//            {
//    (1010, 50, 300, ""),
//    (1010, 130, 300, ""),
//    (1010, 210, 300, ""),
//    (1010, 290, 300, ""),
//    (1010, 370, 300, ""),
//    (1010, 450, 300, ""),

//    (680, 50, 300, ""),
//    (680, 130, 300, ""),
//    (680, 210, 300, ""),
//    (680, 290, 300, ""),
//    (680, 370, 300, ""),
//    (680, 450, 300, ""),

//    (350, 50, 300, ""),
//    (350, 130, 300, ""),
//    (350, 210, 300, ""),
//    (350, 290, 300, ""),
//    (350, 370, 300, ""),
//    (350, 450, 300, ""),

//    (20, 50, 300, ""),
//    (20, 130, 300, ""),
//    (20, 210, 300, ""),
//    (20, 290, 300, ""),
//    (20, 370, 300, ""),
//    (20, 450, 300, "")
//            };

//            for (int i = 0; i < familyBoxData.Length; i++)
//            {
//                familyBoxes[i] = new TextBox
//                {
//                    Location = new Point(familyBoxData[i].x, familyBoxData[i].y),
//                    Size = new Size(familyBoxData[i].width, 40),
//                    Font = new Font("Segoe UI", 12),
//                    RightToLeft = RightToLeft.Yes,
//                    BorderStyle = BorderStyle.Fixed3D,
//                    PlaceholderText = familyBoxData[i].placeholder,
//                    Enabled = false
//                };

//                familyInfoTab.Controls.Add(familyBoxes[i]);
//            }

//            using (var conn = DbConnection.GetConnection())
//            {
//                conn.Open();

//                string parentsQuery = @"
//SELECT *
//FROM Parents
//WHERE PersonID = @personId";

//                using (var cmd = new MySqlCommand(parentsQuery, conn))
//                {
//                    cmd.Parameters.AddWithValue("@personId", personID);

//                    using (var reader = cmd.ExecuteReader())
//                    {
//                        if (reader.Read())
//                        {
//                            // Father
//                            familyBoxes[0].Text = reader["FatherName"].ToString();
//                            familyBoxes[1].Text = reader["FatherReligion"].ToString();
//                            familyBoxes[2].Text = reader["FatherNationality"].ToString();
//                            familyBoxes[3].Text = reader["FatherJob"].ToString();
//                            familyBoxes[4].Text = reader["FatherBirthDate"] is DBNull ? "" : Convert.ToDateTime(reader["FatherBirthDate"]).ToString("yyyy-MM-dd");
//                            familyBoxes[5].Text = reader["FatherResidence"].ToString();

//                            // Mother
//                            familyBoxes[6].Text = reader["MotherName"].ToString();
//                            familyBoxes[7].Text = reader["MotherReligion"].ToString();
//                            familyBoxes[8].Text = reader["MotherNationality"].ToString();
//                            familyBoxes[9].Text = reader["MotherJob"].ToString();
//                            familyBoxes[10].Text = reader["MotherBirthDate"] is DBNull ? "" : Convert.ToDateTime(reader["MotherBirthDate"]).ToString("yyyy-MM-dd");
//                            familyBoxes[11].Text = reader["MotherResidence"].ToString();

//                            // Paternal Grandfather
//                            familyBoxes[12].Text = reader["PaternalGrandfatherName"].ToString();
//                            familyBoxes[13].Text = reader["PaternalGrandfatherReligion"].ToString();
//                            familyBoxes[14].Text = reader["PaternalGrandfatherNationality"].ToString();
//                            familyBoxes[15].Text = reader["PaternalGrandfatherJob"].ToString();
//                            familyBoxes[16].Text = reader["PaternalGrandfatherBirthDate"] is DBNull ? "" : Convert.ToDateTime(reader["PaternalGrandfatherBirthDate"]).ToString("yyyy-MM-dd");
//                            familyBoxes[17].Text = reader["PaternalGrandfatherResidence"].ToString();

//                            // Maternal Grandfather
//                            familyBoxes[18].Text = reader["MaternalGrandfatherName"].ToString();
//                            familyBoxes[19].Text = reader["MaternalGrandfatherReligion"].ToString();
//                            familyBoxes[20].Text = reader["MaternalGrandfatherNationality"].ToString();
//                            familyBoxes[21].Text = reader["MaternalGrandfatherJob"].ToString();
//                            familyBoxes[22].Text = reader["MaternalGrandfatherBirthDate"] is DBNull ? "" : Convert.ToDateTime(reader["MaternalGrandfatherBirthDate"]).ToString("yyyy-MM-dd");
//                            familyBoxes[23].Text = reader["MaternalGrandfatherResidence"].ToString();
//                        }
//                    }
//                }
//            }

//            //// BrothersTab
//            CreateInfoCustomLabels(1010, 20, "بيانـات الأخـوة / الأخـوات", BrothersInfoTab, 16, FontStyle.Regular, 300); //80 +
//            DataGridView brothersDGV = new DataGridView();
//            brothersDGV = CreateDataGridView(10, 60, 1300, 550, BrothersInfoTab);

//            brothersDGV.AllowUserToAddRows = false;
//            brothersDGV.ReadOnly = true;
//            brothersDGV.Columns.Add("Numbering", "م");
//            brothersDGV.Columns.Add("Name", "الاســم");
//            brothersDGV.Columns.Add("Date", "تاريـخ الميـلاد");
//            brothersDGV.Columns.Add("Job", "الوظيفـة");
//            brothersDGV.Columns.Add("HusName", "اسـم الـزوج / الزوجـة");
//            brothersDGV.Columns.Add("Jobx", "الوظيفـة");
//            brothersDGV.Columns.Add("House", "محل الإقامة");

//            brothersDGV.Columns["Numbering"].Width = 50;
//            brothersDGV.Columns["Name"].Width = 250;
//            brothersDGV.Columns["Date"].Width = 167;
//            brothersDGV.Columns["Job"].Width = 150;
//            brothersDGV.Columns["HusName"].Width = 250;
//            brothersDGV.Columns["Jobx"].Width = 150;
//            brothersDGV.Columns["House"].Width = 240;

//            // control font
//            brothersDGV.ColumnHeadersDefaultCellStyle.Font = new Font("PT Bold Heading", 12);
//            brothersDGV.DefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Regular);
//            //---------------------------------------

//            // control height
//            brothersDGV.ColumnHeadersHeight = 40;
//            brothersDGV.AllowUserToResizeRows = false;
//            brothersDGV.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
//            brothersDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;


//            using (var conn = DbConnection.GetConnection())
//            {
//                conn.Open();

//                string brothersQuery = @"
//SELECT *
//FROM Brothers
//WHERE PersonID = @personId";

//                using (var cmd = new MySqlCommand(brothersQuery, conn))
//                {
//                    cmd.Parameters.AddWithValue("@personId", personID);

//                    using (var reader = cmd.ExecuteReader())
//                    {
//                        int counter = 1;

//                        while (reader.Read())
//                        {
//                            brothersDGV.Rows.Add(
//                                counter++,                                      // Numbering
//                                reader["SiblingName"].ToString(),              // Name
//                                reader["SiblingBirthDate"] is DBNull ? "" : Convert.ToDateTime(reader["SiblingBirthDate"]).ToString("yyyy-MM-dd"),  // Date
//                                reader["SiblingJob"].ToString(),               // Job
//                                reader["SpouseName"].ToString(),               // HusName
//                                reader["SpouseJob"].ToString(),                // Jobx
//                                reader["ResidencePlace"].ToString()            // House
//                            );
//                        }
//                    }
//                }
//            }