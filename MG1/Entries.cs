using Google.Protobuf;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509.SigI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.DirectoryServices.ActiveDirectory;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Org.BouncyCastle.Asn1.Cmp.Challenge;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace PMapp
{
    public partial class Entries : Form
    {
        
        Panel homePnl = new Panel();
        Panel piPnl = new Panel();
        Panel breaksPnl = new Panel();
        Panel judgePnl = new Panel();
        Panel dailyPnl = new Panel();

        TabControl dataControl;

        Button PiTabAddBtn;
        Button PiTabEditBtn;

        Button parentsTabAddBtn;
        Button parentsTabEditBtn;

        Button brothersTabAddBtn;
        Button brothersTabEditBtn;

        Button breaksAddVacBtn;
        Button breaksMissEditBtn;
        Button breaksMissRemoveBtn;
        Button breaksAddBacBtn;

        Button goneAddBtn;

        Button judgeAddBtn;
        Button judgeEditBtn;
        Button judgeRemoveBtn;

        Button searchForGone;

        Button fitTabAddBtn;
        Button fitTabEditBtn;
        Button fitTabRemoveBtn;

        Button searchBtn;
        Button mentalTabAddBtn;
        Button mentalEditTabAddBtn;
        Button mentalRemovalTabAddBtn;

        Button judgeAddOutsiderBtn;

        Button MissingWarnAddBtn;
        Button BackWarnAddBtn;
        Button dailyUpdateBtn2;

        Button shootingAddBtn;
        Button shootingEditBtn;
        Button shootingRemoveBtn;
        Button PiTabRemoveBtn;


        //Add Personal Information Controls
        //ComboBox rankMenu;
        //ComboBox weaponMenu;
        //ComboBox unitMenu;
        //ComboBox QualiMenu;
        //ComboBox martialMenu;
        //ComboBox relgMenu;
        ////TextBox militaryIDBox;
        //TextBox name;
        //TextBox enterDay;
        //TextBox enterMonth;
        //TextBox enterYear;
        //TextBox leaveDay;
        //TextBox leaveMonth;
        //TextBox leaveYear;
        //TextBox collageName;
        //TextBox batchNum;
        //TextBox birthDay;
        //TextBox birthMonth;
        //TextBox birthYear;
        //TextBox placeOfBirth;
        //TextBox currentPlace;
        //TextBox qualiType;

        TabPage piTab;
        TabPage mentalTab;
        TabPage fitTab;
        //TabPage familyTab;
        //TabPage brothersTab;
        TabPage breaksTab;
        TabPage judgeTab;
        TabPage missingTab;
        TabPage shootTab;


        private int currentPersonId = -1;
        public Entries()
        {
            InitializeComponent();
            this.Load += Entries_Load!;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;  // Set the form border style to fixed single cannot be resized
            this.MaximizeBox = false; // Disable maximize button in the title bar
            this.Text = GlobalVars.activeUnitName;
            this.Icon = AppIconsHelper.appIco;
            this.FormClosing += ExportButton_Click;
        }

        private void Entries_Load(object sender, EventArgs e)
        {
            CenterToParent(); 
            CreateInsertionArea();


            // date logic
            DateTime currentDate = GlobalVars.manualDate;
            UpdateExistenceStatus(currentDate);


            // other ranks
            ExecuteOtherRanksOnce();

            // merge judges into judgement table
            MergeJudgesIntoJudgement_Safe();

            // update old data to avoid conflicts
            UpdateInitialIdentifiers(); // run this once


            AlterPlaceOfBirthColumnIfNeeded();

            AddSubUnitColumnsSafely();

            AdjustMilitaryIDColumn();

            EnsureUnitIdColumnExistsAndUpdate();



            // unit codes logic
            CreateUnitsUsersTable();

            EnsureUnitCode();


            // db
            

        }


        private void CreateInsertionArea()
        {
            dataControl = new TabControl
            {
                Location = new Point(5, 80),
                Size = new Size(this.Width - 30, this.Height), // Adjust size as needed
                Name = "infoControl",
                Dock = DockStyle.Fill,              // Stretch to fill form
                Alignment = TabAlignment.Top,       // Where tabs appear (Top, Bottom, Left, Right)
                Multiline = true,                   // Allow multiple rows of tabs
                SizeMode = TabSizeMode.Normal,      // Normal, FillToRight, Fixed
                ItemSize = new System.Drawing.Size(120, 50), // Tab size (when Fixed)
                Appearance = TabAppearance.Normal,  // Normal or Buttons
                RightToLeft = RightToLeft.Yes, // Right-to-left layout
                RightToLeftLayout = true,// Ensure content aligns correctly
                Font = new Font("Segoe UI", 12, FontStyle.Bold),


            };
            


            missingTab = new TabPage
            {
                Text = "إضافة غياب الافراد",
                BackColor = Color.White,

            };

            breaksTab = new TabPage
            {
                Text = "إضافة الاجازات / المأموريات",
                BackColor = Color.White,

            };

            mentalTab = new TabPage
            {
                Text = "إضافة المواقف العائلية",
                BackColor = Color.White,

            };

            fitTab = new TabPage
            {
                Text = "إضافة نتائج اللياقة",
                BackColor = Color.White,

            };

            judgeTab = new TabPage
            {
                Text = "إضافة العقوبات",
                BackColor = Color.White,

            };

            piTab = new TabPage
            {
                Text = "إضافة الافراد",
                BackColor = Color.White,

            };

            shootTab = new TabPage
            {
                Text = "إضافة نتائج الرماية",
                BackColor = Color.White,

            };

            //familyTab = new TabPage
            //{
            //    Text = "إضافة بيانات الوالدين",
            //    BackColor = Color.White,

            //};

            //brothersTab = new TabPage
            //{
            //    Text = "إضافة بيانات الأخوة / الأخوات",
            //    BackColor = Color.White,

            //};



            dataControl.Padding = new System.Drawing.Point(9, 5);

            dataControl.Controls.Add(piTab);
            dataControl.Controls.Add(breaksTab);
            dataControl.Controls.Add(judgeTab);
            dataControl.Controls.Add(missingTab);
            dataControl.Controls.Add(mentalTab);
            dataControl.Controls.Add(fitTab);
            dataControl.Controls.Add(shootTab);

            


            //dataControl.Controls.Add(brothersTab);

            //dataControl.Appearance = TabAppearance.; // default look
            //dataControl.Appearance = TabAppearance.Buttons; // looks like buttons
            //dataControl.Appearance = TabAppearance.FlatButtons; // flat buttons style



            this.Controls.Add(dataControl);

            CreateFormArea(); 




        }


        private void CreateFormArea() 
        {
            // Missing Tab
            //CreateInfoLabels(780, 15, "تمام فرد الغياب", missingTab, 200); //80 +
            CreateInfoLabels(880, 20, "الاســـم", missingTab, 100,13);
            CreateInfoLabels(780, 100, "رقــم عسـكـري", missingTab, 200,13);
            CreateInfoLabels(780, 200, "تـاريــخ / سـعـت الغيـاب", missingTab, 200,13);

            


            TextBox[] dailyBxs = new TextBox[6];
             
            (int x, int y, int width, string placeholder)[] dData = new (int, int, int, string)[]
            {
            (680, 60, 300, ""),
            (680, 140, 300, ""),
            (680, 240, 90, " سنة "),
            (785, 240, 90, " شهر "),
            (885, 240, 90, " يوم "),
            (570, 240, 90, " سعت "),
            };

            

            for (int i = 0; i < dData.Length; i++)
            {
                dailyBxs[i] = new TextBox
                {
                    Location = new Point(dData[i].x, dData[i].y),
                    Size = new Size(dData[i].width, 40),
                    Font = new Font("Segoe UI", 12),
                    RightToLeft = RightToLeft.Yes,
                    BorderStyle = BorderStyle.Fixed3D,
                    PlaceholderText = dData[i].placeholder
                };


                missingTab.Controls.Add(dailyBxs[i]);
            }

            //ComboBox missingMenu = CreateSearchMenu(730, 45, 250, missingTab);
            //missingMenu.Items.AddRange(new string[] { "غياب", "عودة" });
            //missingMenu.Font = new Font("Segoe UI", 12);


            //missingMenu.SelectedIndexChanged += (s, e) =>
            //{
            //    if (missingMenu.SelectedIndex == 0) // غياب
            //    {
                    
            //    }
            //    else if (missingMenu.SelectedIndex == 1) // عودة
            //    {
                    
            //    }
            //};
           


            dailyBxs[0].Enabled = false;
            dailyBxs[1].Enabled = false;

            SetupRangeTextBox(dailyBxs[4], 1, 31);
            SetupRangeTextBox(dailyBxs[3], 1, 12);
            dailyBxs[2].KeyPress += DigitsOnly_KeyPress;
            dailyBxs[2].MaxLength = 4;

            dailyBxs[5].KeyPress += DigitsOnly_KeyPress;
            dailyBxs[5].MaxLength = 4;

            searchBtn = CreateAdvancedSearchBtn(750, 15, "بــحـــث", 120, missingTab);
            searchBtn.Click += (s, ev) =>
            {
                search search = new search();
                search.ShowDialog();
                dailyBxs[0].Text = GlobalVars.name;
                dailyBxs[1].Text = GlobalVars.iD;
            };

            

            MissingWarnAddBtn = CreateInsertBtn(400, 300, 300, 50, "تـسـجـيـل غـيـاب", missingTab);
            MissingWarnAddBtn.Click += (s, ev) =>
            {
                int personId = -1;

                // 🟢 Step 1: Find PersonID using MilitaryID
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    string findPersonQuery = "SELECT PersonID FROM Person WHERE MilitaryID = @militaryId";
                    using (var cmd = new MySqlCommand(findPersonQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@militaryId", dailyBxs[1].Text.Trim());
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            personId = Convert.ToInt32(result);
                        }
                        else
                        {
                            MessageBox.Show("لم يتم العثور على الشخص برقم عسكري مطابق", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                    conn.Close();
                }

                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();

                    string fromDate = BuildDate(dailyBxs[2].Text, dailyBxs[3].Text, dailyBxs[4].Text);

                    // 🟡 Step 2: Check if the record already exists
                    string checkQuery = @"
            SELECT COUNT(*) FROM absent
            WHERE PersonID = @pid
              AND AbsDate = @absd
              AND AbsHour = @absh;
        ";

                    using (var checkCmd = new MySqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@pid", personId);
                        checkCmd.Parameters.AddWithValue("@absd", fromDate);
                        checkCmd.Parameters.AddWithValue("@absh", dailyBxs[5].Text);

                        int exists = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (exists > 0)
                        {
                            MessageBox.Show("تم تسجيل هذا الغياب مسبقًا.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // 🟢 Step 3: Insert if no duplication found
                    string insertSql = @"
            INSERT INTO absent (PersonID, AbsDate, AbsHour)
            VALUES (@personId, @absd, @absh);
        ";

                    using (var cmd = new MySqlCommand(insertSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@personId", personId);
                        cmd.Parameters.AddWithValue("@absd", fromDate);
                        cmd.Parameters.AddWithValue("@absh", dailyBxs[5].Text);
                        cmd.ExecuteNonQuery();
                    }

                    // 🟢 Step 4: Update Person status
                    string updateQ = @"
            UPDATE person
            SET 
                ExistOrNotExist = @exORnex,
                goneWhere = @gneWh,
                goneDate = @gnDt
            WHERE PersonID = @personId;
        ";

                    using (var cmd = new MySqlCommand(updateQ, conn))
                    {
                        cmd.Parameters.AddWithValue("@personId", personId);
                        cmd.Parameters.AddWithValue("@exORnex", "خارج");
                        cmd.Parameters.AddWithValue("@gneWh", "غياب");
                        cmd.Parameters.AddWithValue("@gnDt", fromDate);
                        cmd.ExecuteNonQuery();
                    }

                    conn.Close();
                    MessageBox.Show("تمت الإضافة بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };



            CreateInfoLabels(580, 450, "* في حال عودة فرد غائب يتم تسجيل عودته من هنا *", missingTab, 400, 13);
            BackWarnAddBtn = CreateInsertBtn(310, 435, 250, 50, "تـسـجـيـل عـودة", missingTab);
            BackWarnAddBtn.Click += (s, ev) =>
            {
                new search("").ShowDialog();
                if (!string.IsNullOrEmpty(GlobalVars.personID))
                {
                    new search("absence").ShowDialog();
                    if (!string.IsNullOrEmpty(GlobalVars.selectedNum))
                    {
                        int absID = int.Parse(GlobalVars.selectedNum);

                        // Use the globals or fallback to a previously stored value
                        DateTime absDate = GlobalVars.AbsenceVSbackDate; // should be set when selecting the absence
                        string absHour = GlobalVars.AbsenceHour;

                        // Ensure absDate is valid
                        if (absDate == DateTime.MinValue)
                        {
                            MessageBox.Show("تاريخ الغياب غير متوفر", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        // Calculate duration in days (today - absence date)
                        int durationDays = (GlobalVars.ComeAfterAbsenceDate - absDate).Days + 1; // inclusive

                        string periodText = durationDays == 1 ? "1 يوم" : $"{durationDays} أيام";

                        string note = $"قد حضر المذكور سعت ({absHour}) يوم ({GlobalVars.ComeAfterAbsenceDate:yyyy/MM/dd}) ومدة غيابه ({periodText})";

                        // Update the Notes column in the table
                        using (var conn = DbConnection.GetConnection())
                        {
                            conn.Open();
                            string updateSql = @"UPDATE absent SET Notes = @note WHERE AbsID = @absID";
                            using (var cmd = new MySqlCommand(updateSql, conn))
                            {
                                cmd.Parameters.AddWithValue("@note", note);
                                cmd.Parameters.AddWithValue("@absID", absID);
                                cmd.ExecuteNonQuery();
                            }

                            string updateQ = @"
            UPDATE person
            SET 
                ExistOrNotExist = @exORnex,
                goneWhere = @gneWh,
                goneDate = @gnDt
            WHERE PersonID = @personId;
        ";

                            using (var cmd = new MySqlCommand(updateQ, conn))
                            {
                                cmd.Parameters.AddWithValue("@personId", GlobalVars.personID);
                                cmd.Parameters.AddWithValue("@exORnex", "موجود");
                                cmd.Parameters.AddWithValue("@gneWh", DBNull.Value);
                                cmd.Parameters.AddWithValue("@gnDt", DBNull.Value);
                                cmd.ExecuteNonQuery();
                            }

                            conn.Close();
                        }

                        MessageBox.Show("تم تحديث البيانات بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    }
                    else
                    {
                        MessageBox.Show("لم يتم تحديد غياب للتحديث", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            };






            //---------------------------------------------------




            // Personal Info add screen

            CreateInfoLabels(880, 20, "رقم عسكـري", piTab, 100);
            CreateInfoLabels(780, 100, "الاســم", piTab, 200);
            CreateInfoLabels(780, 180, "تاريـخ التجنيـد / التخـرج", piTab, 200); 
            CreateInfoLabels(780, 260, "تاريـخ التسريـح", piTab, 200);
            CreateInfoLabels(780, 340, "العمل داخل الوحدة", piTab, 200);
            CreateInfoLabels(780, 420, "العمل خارج الوحدة", piTab, 200); 
            CreateInfoLabels(450, 20, "جهـة الميـلاد", piTab, 200);
            CreateInfoLabels(450, 100, "محـل الإقامـة", piTab, 200);
            CreateInfoLabels(450, 180, "المؤهـل الدراسـي", piTab, 200);
            CreateInfoLabels(450, 260, "رقم التليفون", piTab, 200);
            CreateInfoLabels(450, 340, "التسكين العملياتي", piTab, 200);
            //CreateInfoLabels(450, 420, "تاريـخ الميـلاد", piTab, 200);
            CreateInfoLabels(700, 20, "درجـة / رتبـة", piTab, 100);
            CreateInfoLabels(230, 70, "الســلاح", piTab, 100);
            CreateInfoLabels(230, 120, "الوحـدة", piTab, 100);
            CreateInfoLabels(210, 180, "المستوي الثقافي", piTab, 120);
            CreateInfoLabels(210, 240, "الحالة الإجتماعية", piTab, 120);
            CreateInfoLabels(210, 300, "دخل الاسرة", piTab, 120);
            CreateInfoLabels(230, 360, "الديـانـة", piTab, 100);
            CreateInfoLabels(230, 420, "مقاس القناع", piTab, 100);
            CreateInfoLabels(230, 480, "فصيلة الدم", piTab, 100);
            //CreateInfoLabels(230, 540, "التواجد", piTab, 100);




            TextBox[] piBxs = new TextBox[15];

            (int x, int y, int width, string placeholder)[] boxData = new (int, int, int, string)[]
            {
    (830, 50, 150, ""),           // militaryIDBox
    (680, 130, 300, ""),          // name
    (680, 210, 90, " سنة "),      // enterDay
    (785, 210, 90, " شهر "),      // enterMonth
    (885, 210, 90, " يوم "),      // enterYear
    (680, 290, 90, " سنة "),      // leaveYear
    (785, 290, 90, " شهر "),      // leaveMonth
    (885, 290, 90, " يوم "),      // leaveDay
    (680, 370, 300, ""),          // inWork
    (680, 450, 300, ""),          // outWork
    (350, 50, 300, ""),           // placeOfBirth
    (350, 130, 300, ""),          // currentPlace
    (350, 210, 300, ""),          // qualiType
    (350, 290, 300, ""),          // phone
    (350, 370, 300, ""),          // war
            };

            for (int i = 0; i < boxData.Length; i++)
            {
                piBxs[i] = new TextBox
                {
                    Location = new Point(boxData[i].x, boxData[i].y),
                    Size = new Size(boxData[i].width, 40),
                    Font = new Font("Segoe UI", 12),
                    RightToLeft = RightToLeft.Yes,
                    BorderStyle = BorderStyle.Fixed3D,
                    PlaceholderText = boxData[i].placeholder
                };

                // Optional: add to your tab
                piTab.Controls.Add(piBxs[i]);
            }

       
            // الكلية الحربية - المعهد الفني - الفنية العسكرية - كلية الضباط الاحتياط
            ComboBox[] piMenus = new ComboBox[9];

            (int x, int y, int width, string[] items)[] menuData = new (int, int, int, string[])[]
            {
    (680, 55, 130, new string[] {
         "جندي", "عريف", "رقيب", "رقيب أول", "مساعد", "مساعد أول",

    // الضباط العاملة
    "ملازم",
    "ملازم أول",
    "نقيب",
    "رائد",
    "مقدم",
    "عقيد",
    "عميد",
    "لواء",

    // الضباط العاملة أح (أركان حرب)
    "نقيب أح",
    "رائد أح",
    "مقدم أح",
    "عقيد أح",
    "عميد أح",
    "لواء أح",

    // الضباط الفنية
    "ملازم فني",
    "نقيب فني",
    "رائد فني",
    "مقدم فني",
    "عقيد فني",
    "عميد فني",
    "لواء فني",

    // الضباط الاحتياط
    "ملازم إحتياط",
    "ملازم أول إحتياط",

    // الضباط الشرف
    "ملازم شرف",
    "ملازم أول شرف",
    "نقيب شرف",
    "رائد شرف"
}),
    (50, 70, 150, new string[] {"الوقود","الاشارة","المركبات","المهندسين","المظلات","التعيينات","الخدمات الطبية", "الخدمات البيطيرية", "المهمات","النقل","المشاة","المدرعات","المدفعية","الدفاع الجوي", "الحرب الإلكترونية"}),
    (50, 120, 150, new string[] { "المجموعة", "الكتيبة", "المستودع" }),
    (50, 180, 150, new string[] { "عليا", "فوق متوسط" , "متوسط", "عادة", "اعدادية"}),
    (50, 240, 150, new string[] { "أعزب", "متزوج" }),
    (50, 300, 150, new string[] { "عالي", "فوق متوسط" , "متوسط" ,"منخفض"}),
    (50, 360, 150, new string[] { "مسلم", "مسيحي" }),
    (50, 420, 150, new string[] { "S", "M","L" }),
    (50, 480, 150, new string[] { "A","B","O","AB","A+", "B+", "O+", "AB+", "A−", "B−" , "O−", "AB−" }),
            };

            for (int i = 0; i < menuData.Length; i++)
            {
                piMenus[i] = CreateSearchMenu(menuData[i].x, menuData[i].y, menuData[i].width, piTab);
                piMenus[i].Items.AddRange(menuData[i].items);
            }


            if (GlobalVars.activeUnitName.Contains("المجموعة") || GlobalVars.activeUnitName.Contains("المجموعه"))
            {
                piMenus[2].Items.Clear();
                piMenus[2].Items.Add("المجموعة");
                piMenus[2].Items.Add("الكتيبة");
                piMenus[2].Items.Add("المستودع");
            }
            else 
            {
                piMenus[2].Items.Clear();
                piMenus[2].Items.Add(GlobalVars.activeUnitName);
                piMenus[2].SelectedIndex = 0;

            }

                piBxs[0].MaxLength = 13;
            piBxs[13].MaxLength = 11;
            piBxs[2].MaxLength = 4;
            piBxs[3].MaxLength = 2;
            piBxs[4].MaxLength = 2;
            piBxs[5].MaxLength = 4;
            piBxs[6].MaxLength = 2;
            piBxs[7].MaxLength = 2;
            // Digits only
            foreach (int i in new[] { 0, 2, 3, 4, 5, 6,7,13 })
            {
                piBxs[i].KeyPress += DigitsOnly_KeyPress;
            }

            // Arabic + dash
            foreach (int i in new[] { 8, 9, 10,11,12 })
            {
                piBxs[i].KeyPress += ArabicWithDash_KeyPress;
            }

            // Arabic only

            piBxs[1].KeyPress += ArabicOnly_KeyPress;
            piBxs[14].KeyPress += ArabicWithNums_KeyPress;


            piMenus[0].SelectedIndexChanged += (s, e) =>
            {
                if (piMenus[0].SelectedIndex == 0)
                {
                    piBxs[5].Enabled = true;
                    piBxs[6].Enabled = true;
                    piBxs[7].Enabled = true;
                    piBxs[5].ReadOnly = false;
                    piBxs[6].ReadOnly = false;
                    piBxs[7].ReadOnly = false;
                    piBxs[5].Text = string.Empty;
                    piBxs[6].Text = string.Empty;
                    piBxs[7].Text = string.Empty;
                    piMenus[7].Items.Clear();
                    piMenus[7].Items.AddRange(new string[] { "0", "1", "2", "3" });
                }
                else if (piMenus[0].SelectedIndex >= 1 && piMenus[0].SelectedIndex <= 5)
                {
                    piBxs[5].Enabled = false;
                    piBxs[6].Enabled = false;
                    piBxs[7].Enabled = false;
                    piBxs[5].ReadOnly = true;
                    piBxs[6].ReadOnly = true;
                    piBxs[7].ReadOnly = true;
                    piBxs[5].Text = "-";
                    piBxs[6].Text = "-";
                    piBxs[7].Text = "-";
                    piMenus[7].Items.Clear();
                    piMenus[7].Items.AddRange(new string[] { "0", "1", "2", "3" });
                }
                else if (piMenus[0].SelectedIndex >= 6 && piMenus[0].SelectedIndex <= 26) 
                {
                    piBxs[5].Enabled = false;
                    piBxs[6].Enabled = false;
                    piBxs[7].Enabled = false;
                    piBxs[5].ReadOnly = true;
                    piBxs[6].ReadOnly = true;
                    piBxs[7].ReadOnly = true;
                    piBxs[5].Text = "-";
                    piBxs[6].Text = "-";
                    piBxs[7].Text = "-";
                    piMenus[7].Items.Clear();
                    piMenus[7].Items.AddRange(new string[] { "S", "M", "L", "XL" });
                }
                else if (piMenus[0].SelectedIndex >= 27 && piMenus[0].SelectedIndex <= 28)
                {
                    piBxs[5].Enabled = true;
                    piBxs[6].Enabled = true;
                    piBxs[7].Enabled = true;
                    piBxs[5].ReadOnly = false;
                    piBxs[6].ReadOnly = false;
                    piBxs[7].ReadOnly = false;
                    piBxs[5].Text = string.Empty;
                    piBxs[6].Text = string.Empty;
                    piBxs[7].Text = string.Empty;
                    piMenus[7].Items.Clear();
                    piMenus[7].Items.AddRange(new string[] { "S", "M", "L", "XL" });
                }
                else if (piMenus[0].SelectedIndex >= 29 && piMenus[0].SelectedIndex <= 32)
                {
                    piBxs[5].Enabled = false;
                    piBxs[6].Enabled = false;
                    piBxs[7].Enabled = false;
                    piBxs[5].ReadOnly = true;
                    piBxs[6].ReadOnly = true;
                    piBxs[7].ReadOnly = true;
                    piBxs[5].Text = "-";
                    piBxs[6].Text = "-";
                    piBxs[7].Text = "-";
                    piMenus[7].Items.Clear();
                    piMenus[7].Items.AddRange(new string[] { "S", "M", "L", "XL" });
                }
                else
                {

                }
            };


            PiTabAddBtn = CreateInsertBtn(650, 600, 250, 50, "إضــافــة", piTab);
            PiTabAddBtn.Click += (s, ev) =>
            {
                

              

                // checking if null
                int[] requiredTextBoxes = { 0, 1,2,3,4,5,6,7,10,11,12 }; 
                int[] requiredComboBoxes = { 0, 1, 2,3,4,6,8 }; // rank, unit, section

                bool isValid = true;

                // 🔹 Check required TextBoxes
                foreach (int index in requiredTextBoxes)
                {
                    if (string.IsNullOrWhiteSpace(piBxs[index].Text))
                    {
                        isValid = false;
                    }
                }

                // 🔹 Check required ComboBoxes
                foreach (int index in requiredComboBoxes)
                {
                    if (piMenus[index].SelectedIndex < 0) // not selected
                    {
                        isValid = false;
                    }
                }

                if (!isValid)
                {
                    MessageBox.Show(
    "برجاء إدخال البيانات الاساسية بنموذج الفرد\n\n" +
    "الاسم\n" +
    "تاريخ التجنيد\n" +
    "تاريخ التسريح\n" +
    "جهة الميلاد\n" +
    "محل الاقامة\n" +
    "المؤهل الدراسي\n" +
    "الدرجة / الرتبة\n" +
    "السلاح\n" +
    "الوحدة\n" +
    "المستوي الثقافي\n" +
    "الحالة الإجتماعية\n" +
    "الديانة\n" +
    "فصيلة الدم",
    "عدم إكتمال البيانات",
    MessageBoxButtons.OK,
    MessageBoxIcon.Warning
);

                    return; // stop saving
                }

                // ✅ If valid, continue saving to DB
                string personIdenty = "";
                string leaveYear = piBxs[5].Text.Trim();
                string leaveMonth = piBxs[6].Text.Trim();
                string leaveDay = piBxs[7].Text.Trim();

                DateTime? leaveDateDT = null;
                string[] ranksArray = { "جندي", "عريف", "رقيب", "رقيب أول", "مساعد", "مساعد أول", "ملازم", "ملازم أول", "نقيب", "رائد", "مقدم", "عقيد", "عميد", "لواء", "نقيب أح", "رائد أح", "مقدم أح", "عقيد أح", "عميد أح", "لواء أح", "ملازم فني", "نقيب فني", "رائد فني", "مقدم فني", "عقيد فني", "عميد فني", "لواء فني", "ملازم إحتياط", "ملازم أول إحتياط", "ملازم شرف", "ملازم أول شرف", "نقيب شرف", "رائد شرف" };

                string selected = piMenus[0].Text.Trim();
                int ranksIndex = Array.IndexOf(ranksArray, selected);

                if (ranksIndex == 0)
                {
                    personIdenty = "جنود";
                    if (!string.IsNullOrWhiteSpace(leaveYear) &&
                        !string.IsNullOrWhiteSpace(leaveMonth) &&
                        !string.IsNullOrWhiteSpace(leaveDay))
                    {
                        leaveDateDT = DateTime.Parse($"{leaveYear}-{leaveMonth.PadLeft(2, '0')}-{leaveDay.PadLeft(2, '0')}");
                    }
                }
                else if (ranksIndex >= 1 && ranksIndex <= 5)
                {
                    personIdenty = "صف";
                    leaveDateDT = null;
                }
                else if (ranksIndex >= 6 && ranksIndex <= 32)
                {
                    personIdenty = "ضباط";
                    if (ranksIndex >= 27 && ranksIndex <= 28)
                    {
                        if (!string.IsNullOrWhiteSpace(leaveYear) &&
                        !string.IsNullOrWhiteSpace(leaveMonth) &&
                        !string.IsNullOrWhiteSpace(leaveDay))
                        {
                            leaveDateDT = DateTime.Parse($"{leaveYear}-{leaveMonth.PadLeft(2, '0')}-{leaveDay.PadLeft(2, '0')}");
                        }
                    }
                    else 
                    {
                        leaveDateDT = null;
                    }
                }
                else
                {
                    personIdenty = "غير معروف";
                    leaveDateDT = null;
                }


                int rankId = GetIdByName("MilitaryRank", "RankID", "RankName", piMenus[0].Text);

                string joinYear = piBxs[2].Text.Trim();
                string joinMonth = piBxs[3].Text.Trim();
                string joinDay = piBxs[4].Text.Trim();
                string joinDate = $"{joinYear}-{joinMonth.PadLeft(2, '0')}-{joinDay.PadLeft(2, '0')}";


                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO Person
        (RankID, MilitaryID, FullName, MilitarySpecial, UnitName, DateOfRecruitment, DateOfRetirement,
         Qualification, inWork,outWork,  PlaceOfBirth, CurrentPlace, MartialStatus, CulturalLevel ,Phone ,Religion,WarPosition,Mask,Blood,familyIncome,UnitCode,CurrentORBench,Identifier)
         VALUES (@rankId, @militaryId, @fullName, @special, @unit, @recruit, @retire,
                 @qualification, @inWork,@outWork, @birthPlace, @currentPlace, @status,@clut ,@phone ,@religion,@war,@mask,@blood,@famIncome,@uniId,@currOrBen,@identy)";

                    using (var checkCmd = new MySqlCommand("SELECT COUNT(*) FROM Person WHERE MilitaryID = @militaryId", conn))
                    {
                        checkCmd.Parameters.AddWithValue("@militaryId", piBxs[0].Text.Trim());
                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (count > 0)
                        {
                            MessageBox.Show("هذا الرقم العسكري موجود بالفعل!", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return; // يخرج من الحدث ومينفذش الإنسترت/أبديت
                        }
                    }

                   

                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        //boxes
                        cmd.Parameters.AddWithValue("@rankId", rankId);
                        cmd.Parameters.AddWithValue("@militaryId", piBxs[0].Text);//0
                        cmd.Parameters.AddWithValue("@fullName", piBxs[1].Text);//1
                        cmd.Parameters.AddWithValue("@recruit", joinDate);//2,3,4
                        cmd.Parameters.AddWithValue("@retire", leaveDateDT.HasValue ? leaveDateDT.Value.ToString("yyyy-MM-dd") : (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@inWork", piBxs[8].Text);//8
                        cmd.Parameters.AddWithValue("@outWork", piBxs[9].Text);//9
                        cmd.Parameters.AddWithValue("@birthPlace", piBxs[10].Text);//10
                        cmd.Parameters.AddWithValue("@currentPlace", piBxs[11].Text);//11
                        cmd.Parameters.AddWithValue("@qualification", piBxs[12].Text);//12
                        cmd.Parameters.AddWithValue("@phone", piBxs[13].Text);//13
                        cmd.Parameters.AddWithValue("@war", piBxs[14].Text);//14

                        //menus
                        cmd.Parameters.AddWithValue("@special", piMenus[1].Text);
                        cmd.Parameters.AddWithValue("@unit", piMenus[2].Text);
                        cmd.Parameters.AddWithValue("@clut", piMenus[3].Text);
                        cmd.Parameters.AddWithValue("@status", piMenus[4].Text);
                        cmd.Parameters.AddWithValue("@famIncome", piMenus[5].Text);
                        cmd.Parameters.AddWithValue("@religion", piMenus[6].Text);
                        cmd.Parameters.AddWithValue("@mask", piMenus[7].Text);
                        cmd.Parameters.AddWithValue("@blood", piMenus[8].Text);
                        cmd.Parameters.AddWithValue("@currOrBen", "فعلي");
                        cmd.Parameters.AddWithValue("@identy", personIdenty);

                        cmd.Parameters.AddWithValue("@uniId", GlobalVars.activeCode);
                        

                        cmd.ExecuteNonQuery();
                    }

                    conn.Close();
                    MessageBox.Show("تمت إضافة البيانات بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Empty all TextBoxes
                    for (int i = 0; i < piBxs.Length; i++)
                    {
                        piBxs[i].Text = string.Empty;
                    }

                    // Reset all ComboBoxes
                    for (int i = 0; i < piMenus.Length; i++)
                    {
                        piMenus[i].SelectedIndex = -1;
                    }


                }
            };


            
            PiTabEditBtn = CreateInsertBtn(390, 600, 250, 50, "تـعـديـل", piTab);
            PiTabEditBtn.Click += (s, ev) =>
            {
                if (currentPersonId == -1)
                {
                    // Step 1: Search and load
                    search search = new search();
                    search.ShowDialog(); // open popup
                    piBxs[0].Text = GlobalVars.iD;

                    using (var conn = DbConnection.GetConnection())
                    {
                        conn.Open();

                        // Step 1: Get PersonID by MilitaryID
                        string findPersonQuery = "SELECT PersonID FROM Person WHERE MilitaryID = @militaryId";
                        object result;
                        using (var cmd = new MySqlCommand(findPersonQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@militaryId", piBxs[0].Text.Trim());
                            result = cmd.ExecuteScalar();
                        }

                        if (result != null)
                        {
                            currentPersonId = Convert.ToInt32(result);

                            // Step 2: Load full person data
                            string getData = "SELECT * FROM Person WHERE PersonID = @personid";
                            using (var cmd = new MySqlCommand(getData, conn))
                            {
                                cmd.Parameters.AddWithValue("@personid", currentPersonId);
                                using (var reader = cmd.ExecuteReader())
                                {
                                    if (reader.Read())
                                    {
                                        // Load textboxes
                                        piBxs[0].Text = reader["MilitaryID"].ToString();
                                        piBxs[1].Text = reader["FullName"].ToString();
                                        if (reader["DateOfRecruitment"] != DBNull.Value)
                                        {
                                            DateTime recruitDate = Convert.ToDateTime(reader["DateOfRecruitment"]);
                                            piBxs[2].Text = recruitDate.Year.ToString();
                                            piBxs[3].Text = recruitDate.Month.ToString();
                                            piBxs[4].Text = recruitDate.Day.ToString();
                                        }
                                        else
                                        {
                                            piBxs[2].Text = string.Empty;
                                            piBxs[3].Text = string.Empty;
                                            piBxs[4].Text = string.Empty;
                                        }

                                        if (reader["DateOfRetirement"] != DBNull.Value)
                                        {
                                            DateTime retireDate = Convert.ToDateTime(reader["DateOfRetirement"]);
                                            piBxs[5].Text = retireDate.Year.ToString();
                                            piBxs[6].Text = retireDate.Month.ToString();
                                            piBxs[7].Text = retireDate.Day.ToString();
                                        }
                                        else
                                        {
                                            piBxs[5].Text = string.Empty;
                                            piBxs[6].Text = string.Empty;
                                            piBxs[7].Text = string.Empty;
                                        }

                                        piBxs[8].Text = reader["inWork"].ToString();
                                        piBxs[9].Text = reader["outWork"].ToString();
                                        piBxs[10].Text = reader["PlaceOfBirth"].ToString();
                                        piBxs[11].Text = reader["CurrentPlace"].ToString();
                                        piBxs[12].Text = reader["Qualification"].ToString();
                                        piBxs[13].Text = reader["Phone"].ToString();
                                        piBxs[14].Text = reader["WarPosition"].ToString();

                                        // Load comboboxes
                                        int rankId = Convert.ToInt32(reader["RankID"]);
                                        if (rankId > 0 && rankId <= piMenus[0].Items.Count)
                                            piMenus[0].SelectedIndex = rankId - 1;

                                        piMenus[1].Text = reader["MilitarySpecial"].ToString();
                                        piMenus[2].Text = reader["UnitName"].ToString();
                                        piMenus[3].Text = reader["CulturalLevel"].ToString();
                                        piMenus[4].Text = reader["MartialStatus"].ToString();
                                        piMenus[5].Text = reader["familyIncome"].ToString();
                                        piMenus[6].Text = reader["Religion"].ToString();
                                        piMenus[7].Text = reader["Mask"].ToString();
                                        piMenus[8].Text = reader["Blood"].ToString();
                                        //piMenus[9].Text = reader["CurrentORBench"].ToString();
                                    }
                                }
                            }

                            MessageBox.Show("تم تحميل البيانات. الآن يمكنك التعديل ثم الضغط مرة أخرى لحفظ التغييرات.",
                                            "تم التحميل", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
                else
                {
                    int rankId = GetIdByName("MilitaryRank", "RankID", "RankName", piMenus[0].Text);
                    // Step 2: Update the person
                    using (var conn = DbConnection.GetConnection())
                    {
                        conn.Open();
                        string updateSql = @"
UPDATE Person
SET
    RankID = @rankId,
    MilitaryID = @militaryId,
    FullName = @fullName,
    MilitarySpecial = @special,
    UnitName = @unit,
    DateOfRecruitment = @recruit,
    DateOfRetirement = @retire,
    Qualification = @qualification,
    inWork = @inWork,
    outWork = @outWork,
    PlaceOfBirth = @birthPlace,
    CurrentPlace = @currentPlace,
    MartialStatus = @status,
    CulturalLevel = @clut,
    Phone = @phone,
    Religion = @religion,
    WarPosition = @war,
    Mask = @mask,
    Blood = @blood,
    familyIncome = @famIncome
WHERE PersonID = @personid";

                        using (var cmd = new MySqlCommand(updateSql, conn))
                        {
                            // Fill all parameters from textboxes and comboboxes
                            cmd.Parameters.AddWithValue("@rankId", rankId);
                            cmd.Parameters.AddWithValue("@personid", currentPersonId);
                            cmd.Parameters.AddWithValue("@militaryId", piBxs[0].Text);
                            cmd.Parameters.AddWithValue("@fullName", piBxs[1].Text);
                            cmd.Parameters.AddWithValue("@special", piMenus[1].Text);
                            cmd.Parameters.AddWithValue("@unit", piMenus[2].Text);
                            // Recruit date
                            if (!string.IsNullOrWhiteSpace(piBxs[2].Text) &&
                                !string.IsNullOrWhiteSpace(piBxs[3].Text) &&
                                !string.IsNullOrWhiteSpace(piBxs[4].Text))
                            {
                                cmd.Parameters.AddWithValue("@recruit", new DateTime(
                                    int.Parse(piBxs[2].Text),
                                    int.Parse(piBxs[3].Text),
                                    int.Parse(piBxs[4].Text)
                                ));
                            }
                            else
                            {
                                cmd.Parameters.AddWithValue("@recruit", DBNull.Value);
                            }

                            // Retire date
                            if (!string.IsNullOrWhiteSpace(piBxs[5].Text) &&
                                !string.IsNullOrWhiteSpace(piBxs[6].Text) &&
                                !string.IsNullOrWhiteSpace(piBxs[7].Text))
                            {
                                cmd.Parameters.AddWithValue("@retire", new DateTime(
                                    int.Parse(piBxs[5].Text),
                                    int.Parse(piBxs[6].Text),
                                    int.Parse(piBxs[7].Text)
                                ));
                            }
                            else
                            {
                                cmd.Parameters.AddWithValue("@retire", DBNull.Value);
                            }

                            cmd.Parameters.AddWithValue("@qualification", piBxs[12].Text);
                            cmd.Parameters.AddWithValue("@inWork", piBxs[8].Text);
                            cmd.Parameters.AddWithValue("@outWork", piBxs[9].Text);
                            cmd.Parameters.AddWithValue("@birthPlace", piBxs[10].Text);
                            cmd.Parameters.AddWithValue("@currentPlace", piBxs[11].Text);


                            cmd.Parameters.AddWithValue("@status", piMenus[4].Text);
                            cmd.Parameters.AddWithValue("@clut", piMenus[3].Text);
                            cmd.Parameters.AddWithValue("@phone", piBxs[13].Text);
                            cmd.Parameters.AddWithValue("@religion", piMenus[6].Text);
                            cmd.Parameters.AddWithValue("@war", piBxs[14].Text);
                            cmd.Parameters.AddWithValue("@mask", piMenus[7].Text);
                            cmd.Parameters.AddWithValue("@blood", piMenus[8].Text);
                            cmd.Parameters.AddWithValue("@famIncome", piMenus[5].Text);

                            int rows = cmd.ExecuteNonQuery();
                            MessageBox.Show("تم تحديث البيانات", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Reset for next operation
                            currentPersonId = -1;
                            GlobalVars.iD = null;


                            // Reset all TextBoxes
                            for (int i = 0; i < piBxs.Length; i++)
                            {
                                piBxs[i].Text = string.Empty;
                            }
                            // Reset all ComboBoxes
                            for (int i = 0; i < piMenus.Length; i++)
                            {
                                piMenus[i].SelectedIndex = -1; // or piMenus[i].Text = string.Empty;
                            }

                        }
                    }
                }
            };



            PiTabRemoveBtn = CreateInsertBtn(80, 600, 300, 50, "حـذف / نقل علي قوة الاحتياط", piTab);
            PiTabRemoveBtn.Click += (s, ev) =>
            {
                new search("personRemoval").ShowDialog();
            };










            //------------------------------------------------------------------
            // fit tab
            CreateInfoLabels(880, 20, "الاســـم", fitTab, 100);
            CreateInfoLabels(780, 100, "تـاريخ الاختبـار", fitTab, 200);
            CreateInfoLabels(780, 180, "عـدات الـضـغـط", fitTab, 200);
            CreateInfoLabels(780, 260, "عـدات الـبـطـن", fitTab, 200);
            CreateInfoLabels(780, 340, "عـدات الـجـري الـمـعـدل", fitTab, 200);
            CreateInfoLabels(780, 420, "عـدات الـعـقـلـة", fitTab, 200);

            TextBox[] fitBxs = new TextBox[8];

            (int x, int y, int width, string placeholder)[] fitData = new (int, int, int, string)[]
            {
    (680, 50, 300, ""),
    (890, 130, 90, " يوم "),
    (790, 130, 90, " شهر "),
    (690, 130, 90, " سنة "),
    (780, 210, 200, ""),           // push
    (780, 290, 200, ""),          // stomach
    (780, 370, 200, ""),      // run
    (780, 450, 200, ""),      // pull
            };

            for (int i = 0; i < fitData.Length; i++)
            {
                fitBxs[i] = new TextBox
                {
                    Location = new Point(fitData[i].x, fitData[i].y),
                    Size = new Size(fitData[i].width, 40),
                    Font = new Font("Segoe UI", 12),
                    RightToLeft = RightToLeft.Yes,
                    BorderStyle = BorderStyle.Fixed3D,
                    PlaceholderText = fitData[i].placeholder
                };

                // Optional: add to your tab
                fitTab.Controls.Add(fitBxs[i]);
            }


            // searchBtn btn logic
            searchBtn = CreateAdvancedSearchBtn(750, 15, "بــحـــث", 120, fitTab);
            searchBtn.Click += (s, ev) =>
            {
                search search = new search();
                search.ShowDialog();
                fitBxs[0].Text = GlobalVars.name;
            };

            fitBxs[0].Enabled = false;
            fitBxs[0].Width = 300;

            fitTabAddBtn = CreateInsertBtn(650, 550, 250, 50, "إضــافــة", fitTab);
            fitTabAddBtn.Click += (s, ev) =>
            {
                // 🔹 1. Validate required textboxes
                if (string.IsNullOrWhiteSpace(fitBxs[1].Text) || string.IsNullOrWhiteSpace(fitBxs[2].Text) ||
                    string.IsNullOrWhiteSpace(fitBxs[3].Text) || string.IsNullOrWhiteSpace(fitBxs[4].Text) ||
                    string.IsNullOrWhiteSpace(fitBxs[5].Text) || string.IsNullOrWhiteSpace(fitBxs[6].Text) ||
                    string.IsNullOrWhiteSpace(fitBxs[7].Text))
                {
                    MessageBox.Show("من فضلك املأ جميع البيانات المطلوبة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string fitDate = BuildDate(fitBxs[3].Text, fitBxs[2].Text, fitBxs[1].Text);
                int personId = -1;

                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();

                    // 🔹 2. Find PersonID using MilitaryID textbox
                    string findPersonQuery = "SELECT PersonID FROM Person WHERE MilitaryID = @militaryId";
                    using (var cmd = new MySqlCommand(findPersonQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@militaryId", GlobalVars.iD);
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                            personId = Convert.ToInt32(result);
                        else
                        {
                            MessageBox.Show("لم يتم العثور على الشخص برقم عسكري مطابق", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    // 🔹 3. Check for duplication (same person + same TestDate)
                    string checkDuplicateSql = "SELECT COUNT(*) FROM fittests WHERE PersonID = @personId AND TestDate = @testDate";
                    using (var cmdCheck = new MySqlCommand(checkDuplicateSql, conn))
                    {
                        cmdCheck.Parameters.AddWithValue("@personId", personId);
                        cmdCheck.Parameters.AddWithValue("@testDate", fitDate);

                        int count = Convert.ToInt32(cmdCheck.ExecuteScalar());
                        if (count > 0)
                        {
                            MessageBox.Show("يوجد بالفعل اختبار لهذا الشخص في نفس التاريخ.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return; // Stop if duplicate exists
                        }
                    }

                    // 🔹 4. Insert new FitTest
                    string query = @"INSERT INTO fittests
(PersonID, TestDate, PushUps, PushUpsPercent, SitUps, SitUpsPercent,
 Running, RunningPercent, PullUps, PullUpsPercent, TotalPercent)
VALUES (@personId, @testDate, @push, @pushP, @sit, @sitP,
        @run, @runP, @pull, @pullP, @totalP)";

                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@personId", personId);
                        cmd.Parameters.AddWithValue("@testDate", fitDate);

                        cmd.Parameters.AddWithValue("@push", fitBxs[4].Text);
                        cmd.Parameters.AddWithValue("@pushP", CalcPercent(fitBxs[4].Text, "push"));

                        cmd.Parameters.AddWithValue("@sit", fitBxs[5].Text);
                        cmd.Parameters.AddWithValue("@sitP", CalcPercent(fitBxs[5].Text, "sit"));

                        cmd.Parameters.AddWithValue("@run", fitBxs[6].Text);
                        cmd.Parameters.AddWithValue("@runP", CalcPercent(fitBxs[6].Text, "run"));

                        cmd.Parameters.AddWithValue("@pull", fitBxs[7].Text);
                        cmd.Parameters.AddWithValue("@pullP", CalcPercent(fitBxs[7].Text, "pull"));

                        string totalP = CalcTotalPercent(new string[] {
                fitBxs[4].Text, fitBxs[5].Text, fitBxs[6].Text, fitBxs[7].Text
            });
                        cmd.Parameters.AddWithValue("@totalP", totalP);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("تمت إضافة بيانات الاختبار بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };




            fitTabEditBtn = CreateInsertBtn(350, 550, 250, 50, "تـعـديـل", fitTab);
            fitTabEditBtn.Click += (s, ev) =>
            {
                if (currentPersonId == -1)
                {
                    new search("").ShowDialog();
                    if (!string.IsNullOrWhiteSpace(GlobalVars.personID))
                    {
                        currentPersonId = int.Parse(GlobalVars.personID);
                        new search("fit").ShowDialog();
                        if (!string.IsNullOrWhiteSpace(GlobalVars.selectedNum))
                        {
                            fitBxs[0].Text = GlobalVars.name;
                            fitBxs[1].Text = GlobalVars.fromDay;
                            fitBxs[2].Text = GlobalVars.fromMonth;
                            fitBxs[3].Text = GlobalVars.fromYear;
                            fitBxs[4].Text = GlobalVars.selectedTestParameter1;
                            fitBxs[5].Text = GlobalVars.selectedTestParameter2;
                            fitBxs[6].Text = GlobalVars.selectedTestParameter3;
                            fitBxs[7].Text = GlobalVars.selectedTestParameter4;

                            ConfirmationForm.Show("تم تحميل البيانات. الآن يمكنك التعديل ثم الضغط مرة أخرى على \"تعديل\" لحفظ التغييرات.", type: ConfirmationForm.MessageType.Info);

                        }
                        else
                        {
                            currentPersonId = -1;
                        }
                    }

                }
                else
                {
                    using (var conn = DbConnection.GetConnection())
                    {
                        conn.Open();

                        string updateSql = @"
UPDATE fittests
SET
    PushUps = @pushUps,
    PushUpsPercent = @pushUpsP,
    SitUps = @sitUps,
    SitUpsPercent = @sitUpsP,
    Running = @running,
    RunningPercent = @runningP,
    PullUps = @pullUps,
    PullUpsPercent = @pullUpsP,
    TotalPercent = @totalP,
    TestDate = @testDate
WHERE TestID = @tesID";

                        using (var cmd = new MySqlCommand(updateSql, conn))
                        {
                            // TestDate safely from day/month/year
                            DateTime? testDate = null;
                            if (!string.IsNullOrWhiteSpace(fitBxs[3].Text) &&
                                !string.IsNullOrWhiteSpace(fitBxs[2].Text) &&
                                !string.IsNullOrWhiteSpace(fitBxs[1].Text))
                            {
                                testDate = new DateTime(
                                    int.Parse(fitBxs[3].Text),
                                    int.Parse(fitBxs[2].Text),
                                    int.Parse(fitBxs[1].Text)
                                );
                            }

                            cmd.Parameters.AddWithValue("@pushUps", string.IsNullOrWhiteSpace(fitBxs[4].Text) ? DBNull.Value : (object)int.Parse(fitBxs[4].Text));
                            cmd.Parameters.AddWithValue("@pushUpsP", CalcPercent(fitBxs[4].Text, "pushUps"));
                            cmd.Parameters.AddWithValue("@sitUps", string.IsNullOrWhiteSpace(fitBxs[5].Text) ? DBNull.Value : (object)int.Parse(fitBxs[5].Text));
                            cmd.Parameters.AddWithValue("@sitUpsP", CalcPercent(fitBxs[5].Text, "sitUps"));
                            cmd.Parameters.AddWithValue("@running", string.IsNullOrWhiteSpace(fitBxs[6].Text) ? DBNull.Value : (object)int.Parse(fitBxs[5].Text));
                            cmd.Parameters.AddWithValue("@runningP", CalcPercent(fitBxs[6].Text, "running"));
                            cmd.Parameters.AddWithValue("@pullUps", string.IsNullOrWhiteSpace(fitBxs[7].Text) ? DBNull.Value : (object)int.Parse(fitBxs[5].Text));
                            cmd.Parameters.AddWithValue("@pullUpsP", CalcPercent(fitBxs[7].Text, "pullUps"));

                            string totalP = CalcTotalPercent(new string[] {
                fitBxs[4].Text, fitBxs[5].Text, fitBxs[6].Text, fitBxs[7].Text
            });
                            cmd.Parameters.AddWithValue("@totalP", totalP); 
                            
                            cmd.Parameters.AddWithValue("@testDate", testDate.HasValue ? (object)testDate.Value : DBNull.Value);

                            cmd.Parameters.AddWithValue("@tesID", GlobalVars.selectedNum);

                            cmd.ExecuteNonQuery();

                            MessageBox.Show("تم تحديث بيانات الاختبار بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Reset for next operation
                            currentPersonId = -1;
                            GlobalVars.selectedNum = null;
                            GlobalVars.personID = null;
                            GlobalVars.iD = null;
                            GlobalVars.name = null;
                            GlobalVars.fromYear = null;
                            GlobalVars.fromMonth = null;
                            GlobalVars.fromDay = null;
                            GlobalVars.toYear = null;
                            GlobalVars.toMonth = null;
                            GlobalVars.toDay = null;
                            GlobalVars.selectedTestParameter1 = null;
                            GlobalVars.selectedTestParameter2 = null;
                            GlobalVars.selectedTestParameter3 = null;
                            GlobalVars.selectedTestParameter4 = null;

                            // Clear fit textboxes
                            for (int i = 0; i < fitBxs.Length; i++)
                                fitBxs[i].Text = string.Empty;

                        }
                    }
                }
            };

            fitTabRemoveBtn = CreateInsertBtn(50, 550, 250, 50, "حـذف", fitTab);
            fitTabRemoveBtn.Click += (s, ev) =>
            {
                new search("").ShowDialog();
                if (!string.IsNullOrEmpty(GlobalVars.personID))
                {
                    new search("fitRemoval").ShowDialog();
                }
            };

            //


            // shootingTab



            CreateInfoLabels(880, 20, "الاســـم", shootTab, 100);
            CreateInfoLabels(780, 100, "تـاريخ الاختبـار", shootTab, 200);
            CreateInfoLabels(780, 180, "النتيجة", shootTab, 200);

            TextBox[] shtBxs = new TextBox[4];

            (int x, int y, int width, string placeholder)[] shtData = new (int, int, int, string)[]
            {
    (680, 50, 300, ""),
    (890, 130, 90, " يوم "),
    (790, 130, 90, " شهر "),
    (690, 130, 90, " سنة "),        
            };

            for (int i = 0; i < shtData.Length; i++)
            {
                shtBxs[i] = new TextBox
                {
                    Location = new Point(shtData[i].x, shtData[i].y),
                    Size = new Size(shtData[i].width, 40),
                    Font = new Font("Segoe UI", 12),
                    RightToLeft = RightToLeft.Yes,
                    BorderStyle = BorderStyle.Fixed3D,
                    PlaceholderText = shtData[i].placeholder
                };

                // Optional: add to your tab
                shootTab.Controls.Add(shtBxs[i]);
            }

            ComboBox resultBx = CreateSearchMenu(780, 210, 200, shootTab);


            resultBx.Items.AddRange(new string[]
            {
                "0",
                "1",
                "2",
                "3",
            });

            // searchBtn btn logic
            searchBtn = CreateAdvancedSearchBtn(750, 15, "بــحـــث", 120, shootTab);
            searchBtn.Click += (s, ev) =>
            {
                search search = new search();
                search.ShowDialog();
                shtBxs[0].Text = GlobalVars.name;
            };

            shtBxs[0].Enabled = false;
            shtBxs[0].Width = 300;


            shootingAddBtn = CreateInsertBtn(650, 550, 250, 50, "إضــافــة", shootTab);
            shootingAddBtn.Click += (s, ev) =>
            {
                // 🔹 1. Validate required fields
                if (string.IsNullOrWhiteSpace(shtBxs[1].Text) ||string.IsNullOrWhiteSpace(shtBxs[2].Text) || string.IsNullOrWhiteSpace(shtBxs[3].Text) ||
                    string.IsNullOrWhiteSpace(resultBx.Text))
                {
                    MessageBox.Show("من فضلك املأ جميع البيانات المطلوبة قبل الإضافة", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string shtDate = BuildDate(shtBxs[3].Text, shtBxs[2].Text, shtBxs[1].Text);
                int personId = -1;

                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();

                    // 🔹 2. Find PersonID using MilitaryID
                    string findPersonQuery = "SELECT PersonID FROM Person WHERE MilitaryID = @militaryId";
                    using (var cmd = new MySqlCommand(findPersonQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@militaryId", GlobalVars.iD);
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                            personId = Convert.ToInt32(result);
                        else
                        {
                            MessageBox.Show("لم يتم العثور على الشخص برقم عسكري مطابق", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    // 🔹 3. Check for duplication (same PersonID + same TestDate)
                    string checkDuplicateSql = "SELECT COUNT(*) FROM shootingtests WHERE PersonID = @personId AND TestDate = @testDate";
                    using (var cmdCheck = new MySqlCommand(checkDuplicateSql, conn))
                    {
                        cmdCheck.Parameters.AddWithValue("@personId", personId);
                        cmdCheck.Parameters.AddWithValue("@testDate", shtDate);

                        int count = Convert.ToInt32(cmdCheck.ExecuteScalar());
                        if (count > 0)
                        {
                            MessageBox.Show("يوجد بالفعل اختبار لهذا الشخص في نفس التاريخ.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return; // Stop if duplicate exists
                        }
                    }

                    // 🔹 4. Insert new shooting test
                    string query = @"INSERT INTO shootingtests
(PersonID, TestDate, Score, ScoreDescri)
VALUES (@personId, @testDate, @score, @descri)";

                    string scoreValue = resultBx.Text; // الدرجة الرقمية
                    string scoreDescri = scoreValue switch
                    {
                        "0" => "ضعيف",
                        "1" => "مقبول",
                        "2" => "جيد",
                        "3" => "امتياز",
                        _ => "غير معروف"
                    };

                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@personId", personId);
                        cmd.Parameters.AddWithValue("@testDate", shtDate);
                        cmd.Parameters.AddWithValue("@score", scoreValue);
                        cmd.Parameters.AddWithValue("@descri", scoreDescri);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("تمت إضافة البيانات بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Empty all TextBoxes
                    shtBxs[0].Text = string.Empty;
                    resultBx.SelectedIndex = -1;

                    // Reset for next operation
                    currentPersonId = -1;
                    GlobalVars.selectedNum = null;
                    GlobalVars.personID = null;
                    GlobalVars.iD = null;
                    GlobalVars.name = null;
                    GlobalVars.fromYear = null;
                    GlobalVars.fromMonth = null;
                    GlobalVars.fromDay = null;
                    GlobalVars.toYear = null;
                    GlobalVars.toMonth = null;
                    GlobalVars.toDay = null;
                    GlobalVars.selectedTestParameter1 = null;
                    GlobalVars.selectedTestParameter2 = null;
                    GlobalVars.selectedTestParameter3 = null;
                    GlobalVars.selectedTestParameter4 = null;
                }
            };



            shootingEditBtn = CreateInsertBtn(350, 550, 250, 50, "تـعـديـل", shootTab);
            shootingEditBtn.Click += (s, ev) =>
            {
                if (currentPersonId == -1)
                {
                    new search("").ShowDialog();
                    if (!string.IsNullOrWhiteSpace(GlobalVars.personID))
                    {
                        currentPersonId = int.Parse(GlobalVars.personID);
                        new search("shoot").ShowDialog();
                        if (!string.IsNullOrWhiteSpace(GlobalVars.selectedNum))
                        {
                            shtBxs[0].Text = GlobalVars.name;
                            shtBxs[1].Text = GlobalVars.fromDay;
                            shtBxs[2].Text = GlobalVars.fromMonth;
                            shtBxs[3].Text = GlobalVars.fromYear;
                            resultBx.Text = GlobalVars.selectedTestParameter1;

                            ConfirmationForm.Show("تم تحميل البيانات. الآن يمكنك التعديل ثم الضغط مرة أخرى على \"تعديل\" لحفظ التغييرات.", type: ConfirmationForm.MessageType.Info);

                        }
                        else
                        {
                            currentPersonId = -1;
                        }
                    }

                }
                else
                {
                    using (var conn = DbConnection.GetConnection())
                    {
                        conn.Open();

                        string updateSql = @"
UPDATE shootingtests
SET
    Score = @score,
    ScoreDescri = @scoreDes,
    TestDate = @testDate
WHERE TestID = @tesID";

                        using (var cmd = new MySqlCommand(updateSql, conn))
                        {
                            // TestDate safely from day/month/year
                            DateTime? testDate = null;
                            if (!string.IsNullOrWhiteSpace(shtBxs[3].Text) &&
                                !string.IsNullOrWhiteSpace(shtBxs[2].Text) &&
                                !string.IsNullOrWhiteSpace(shtBxs[1].Text))
                            {
                                testDate = new DateTime(
                                    int.Parse(shtBxs[3].Text),
                                    int.Parse(shtBxs[2].Text),
                                    int.Parse(shtBxs[1].Text)
                                );
                            }
                            
                            string scoreValue = resultBx.Text; // الدرجة الرقمية
                            string scoreDescri = scoreValue switch
                            {
                                "0" => "ضعيف",
                                "1" => "مقبول",
                                "2" => "جيد",
                                "3" => "امتياز",
                                _ => "غير معروف" // لأي قيمة غير متوقعة
                            };

                            cmd.Parameters.AddWithValue("@score", resultBx.Text);

                            cmd.Parameters.AddWithValue("@scoreDes", scoreDescri);

                            cmd.Parameters.AddWithValue("@testDate", testDate.HasValue ? (object)testDate.Value : DBNull.Value);

                            cmd.Parameters.AddWithValue("@tesID", GlobalVars.selectedNum);

                            cmd.ExecuteNonQuery();

                            MessageBox.Show("تم تحديث بيانات الاختبار بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Reset for next operation
                            currentPersonId = -1;
                            GlobalVars.selectedNum = null;
                            GlobalVars.personID = null;
                            GlobalVars.iD = null;
                            GlobalVars.name = null;
                            GlobalVars.fromYear = null;
                            GlobalVars.fromMonth = null;
                            GlobalVars.fromDay = null;
                            GlobalVars.toYear = null;
                            GlobalVars.toMonth = null;
                            GlobalVars.toDay = null;
                            GlobalVars.selectedTestParameter1 = null;
                            GlobalVars.selectedTestParameter2 = null;
                            GlobalVars.selectedTestParameter3 = null;
                            GlobalVars.selectedTestParameter4 = null;

                            // Clear fit textboxes
                            for (int i = 0; i < shtBxs.Length; i++)
                                shtBxs[i].Text = string.Empty;

                            resultBx.SelectedIndex = -1;

                        }
                    }
                }
            };

            shootingRemoveBtn = CreateInsertBtn(50, 550, 250, 50, "حـذف", shootTab);
            shootingRemoveBtn.Click += (s, ev) =>
            {
                new search("").ShowDialog();
                if (!string.IsNullOrEmpty(GlobalVars.personID))
                {
                    new search("shootRemoval").ShowDialog();
                }
            };



            // moqf soldiers

            CreateInfoLabels(880, 20, "الاســـم", mentalTab, 100);
            CreateInfoLabels(780, 100, "العمل القائم به بالوحدة", mentalTab, 200);
            CreateInfoLabels(780, 180, "المهنة قبل التجنيد", mentalTab, 200);
            CreateInfoLabels(780, 260, "المستوي الثقافي", mentalTab, 200);
            CreateInfoLabels(550, 260, "الحالة الاجتماعية", mentalTab, 200);
            CreateInfoLabels(780, 350, "موقف الجندي", mentalTab, 200);
            CreateInfoLabels(300, 350, "الاجراء المتخذ", mentalTab, 200);

            TextBox[] mentalBxs = new TextBox[7];

            (int x, int y, int width, int height , string placeholder)[] mentalData = new (int, int, int,int, string)[]
            {
    (680, 50, 200, 40,""),
    (780, 130, 200, 40, ""),
    (780, 210, 200, 40, ""),         
    (780, 290, 200, 40, ""),
    (550, 290, 200, 40, ""),
    (575, 380, 400, 100, ""),     
    (100, 380, 400, 100, ""),     
            };

            for (int i = 0; i < mentalData.Length; i++)
            {
                mentalBxs[i] = new TextBox
                {
                    Location = new Point(mentalData[i].x, mentalData[i].y),
                    Size = new Size(mentalData[i].width, mentalData[i].height),
                    Font = new Font("Segoe UI", 12),
                    RightToLeft = RightToLeft.Yes,
                    BorderStyle = BorderStyle.Fixed3D,
                    PlaceholderText = mentalData[i].placeholder
                };

                // Optional: add to your tab
                mentalTab.Controls.Add(mentalBxs[i]);
            }

            mentalBxs[5].Multiline = true;
            mentalBxs[5].WordWrap = true;


            mentalBxs[6].Multiline = true;
            mentalBxs[6].WordWrap = true;



            // searchBtn btn logic
            searchBtn = CreateAdvancedSearchBtn(750, 15, "بــحـــث", 120, mentalTab);
            searchBtn.Click += (s, ev) =>
            {
                search search = new search();
                search.ShowDialog();
                mentalBxs[0].Text = GlobalVars.name;

            };

            mentalBxs[0].Enabled = false;
            mentalBxs[0].Width = 300;
            //
            //------------------

            mentalTabAddBtn = CreateInsertBtn(650, 550, 250, 50, "إضــافــة", mentalTab);
            mentalTabAddBtn.Click += (s, ev) =>
            {
                int personId = -1;

                // 🟢 Step 1: Find PersonID using MilitaryID
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();

                    string findPersonQuery = "SELECT PersonID FROM Person WHERE MilitaryID = @militaryId";
                    using (var cmd = new MySqlCommand(findPersonQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@militaryId", GlobalVars.iD);

                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            personId = Convert.ToInt32(result);
                        }
                        else
                        {
                            MessageBox.Show("لم يتم العثور على الشخص برقم عسكري مطابق", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    conn.Close();
                }

                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();

                    // 🟢 Step 2: Check for duplication before inserting
                    string checkQuery = @"
            SELECT COUNT(*) FROM Things
            WHERE PersonID = @pid
              AND WorkIn = @worki
              AND WorkOut = @worko
              AND ClutLevel = @level
              AND Cause = @cause
              AND CauseSituation = @causesi
              AND MartialStatus = @martial;
        ";

                    using (var checkCmd = new MySqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@pid", personId);
                        checkCmd.Parameters.AddWithValue("@worki", mentalBxs[1].Text);
                        checkCmd.Parameters.AddWithValue("@worko", mentalBxs[2].Text);
                        checkCmd.Parameters.AddWithValue("@level", mentalBxs[3].Text);
                        checkCmd.Parameters.AddWithValue("@cause", mentalBxs[5].Text);
                        checkCmd.Parameters.AddWithValue("@causesi", mentalBxs[6].Text);
                        checkCmd.Parameters.AddWithValue("@martial", mentalBxs[4].Text);

                        int exists = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (exists > 0)
                        {
                            MessageBox.Show("هذه البيانات موجودة بالفعل لنفس الفرد.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // 🟢 Step 3: Insert if no duplication found
                    string insertQuery = @"
            INSERT INTO Things
            (PersonID, WorkIn, WorkOut, ClutLevel, Cause, CauseSituation, MartialStatus)
            VALUES
            (@personId, @worki, @worko, @level, @cause, @causesi, @martial);
        ";

                    using (var cmd = new MySqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@personId", personId);
                        cmd.Parameters.AddWithValue("@worki", mentalBxs[1].Text);
                        cmd.Parameters.AddWithValue("@worko", mentalBxs[2].Text);
                        cmd.Parameters.AddWithValue("@level", mentalBxs[3].Text);
                        cmd.Parameters.AddWithValue("@martial", mentalBxs[4].Text);
                        cmd.Parameters.AddWithValue("@cause", mentalBxs[5].Text);
                        cmd.Parameters.AddWithValue("@causesi", mentalBxs[6].Text);

                        cmd.ExecuteNonQuery();
                    }

                    conn.Close();
                    MessageBox.Show("تمت إضافة البيانات بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };



            mentalEditTabAddBtn = CreateInsertBtn(350, 550, 250, 50, "تـعـديـل", mentalTab);
             mentalEditTabAddBtn.Click += (s, ev) =>
            {
                if (currentPersonId == -1)
                {
                    new search("").ShowDialog();
                    if (!string.IsNullOrWhiteSpace(GlobalVars.personID))
                    {
                        currentPersonId = int.Parse(GlobalVars.personID);
                        new search("things").ShowDialog();
                        if (!string.IsNullOrWhiteSpace(GlobalVars.selectedNum))
                        {
                            mentalBxs[0].Text = GlobalVars.name;
                            mentalBxs[1].Text = GlobalVars.selectedWorkIN;
                            mentalBxs[2].Text = GlobalVars.selectedWorkOUT;
                            mentalBxs[3].Text = GlobalVars.selectedLevel;
                            mentalBxs[4].Text = GlobalVars.selectedMartial;
                            mentalBxs[5].Text = GlobalVars.selectedCause;
                            mentalBxs[6].Text = GlobalVars.selectedCauseSolution;

                            ConfirmationForm.Show("تم تحميل البيانات. الآن يمكنك التعديل ثم الضغط مرة أخرى على \"تعديل\" لحفظ التغييرات.", type: ConfirmationForm.MessageType.Info);

                        }
                        else
                        {
                            currentPersonId = -1;
                        }
                    }

                }
                else
                {
                    using (var conn = DbConnection.GetConnection())
                    {
                        conn.Open();

                        string updateSql = @"
UPDATE things
SET
    WorkIn = @wIN,
    WorkOut = @wOUT,
    ClutLevel = @clut,
    MartialStatus = @martial,
    Cause = @cause,
    CauseSituation = @causeSol
WHERE ThingID = @tID";

                        using (var cmd = new MySqlCommand(updateSql, conn))
                        {
                         
                            cmd.Parameters.AddWithValue("@wIN", mentalBxs[1].Text);
                            cmd.Parameters.AddWithValue("@wOUT", mentalBxs[2].Text);
                            cmd.Parameters.AddWithValue("@clut", mentalBxs[3].Text);
                            cmd.Parameters.AddWithValue("@martial", mentalBxs[4].Text);
                            cmd.Parameters.AddWithValue("@cause", mentalBxs[5].Text);
                            cmd.Parameters.AddWithValue("@causeSol", mentalBxs[6].Text);

                            cmd.Parameters.AddWithValue("@tID", GlobalVars.selectedNum);

                            cmd.ExecuteNonQuery();

                            MessageBox.Show("تم تحديث بيانات الاختبار بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Reset for next operation
                            currentPersonId = -1;
                            GlobalVars.selectedNum = null;
                            GlobalVars.personID = null;
                            GlobalVars.iD = null;
                            GlobalVars.name = null;
                            GlobalVars.selectedWorkIN = null;
                            GlobalVars.selectedWorkOUT = null;
                            GlobalVars.selectedLevel = null;
                            GlobalVars.selectedMartial = null;
                            GlobalVars.selectedCause = null;
                            GlobalVars.selectedCauseSolution = null;

                            // Clear fit textboxes
                            for (int i = 0; i < mentalBxs.Length; i++)
                                mentalBxs[i].Text = string.Empty;


                        }
                    }
                }
            };


             mentalRemovalTabAddBtn = CreateInsertBtn(50, 550, 250, 50, "حـذف", mentalTab);
             mentalRemovalTabAddBtn.Click += (s, ev) =>
             {
                 new search("").ShowDialog();
                 if (!string.IsNullOrEmpty(GlobalVars.personID))
                 {
                     new search("thingsRemoval").ShowDialog();
                 }
             };

            //// Breaks Information Panel

            CreateInfoLabels(880, 20, "الاســـم", breaksTab, 100);
            CreateInfoLabels(780, 110, "رقــم عسـكـري", breaksTab, 200);
            CreateInfoLabels(780, 200, "التمام", breaksTab, 200);
            CreateInfoLabels(780, 290, "مـــن", breaksTab, 200); 
            CreateInfoLabels(780, 370, "إلـــي", breaksTab, 200);





           

            ComboBox outsideCauseBx = CreateSearchMenu(680, 230, 300, breaksTab);
            ComboBox breaksTypesBx = CreateSearchMenu(350, 130, 300, breaksTab);

          

            outsideCauseBx.Font = new Font("Segoe UI", 12);
            breaksTypesBx.Font = new Font("Segoe UI", 12);
            


            outsideCauseBx.Items.AddRange(new string[]
            {
                "اجازة",
                "مأمورية"
            });


            breaksTypesBx.Items.AddRange(new string[]
            {
                "ميدانية",
                "راحة",
                "عارضة",
                "سنوية",
                "مرضية",
                "امتحانات",
                "زواج",
                "وفاة",
            "مبيت",
            }
            );


            // internal missions
            ComboBox missionsInUnitBx = CreateSearchMenu(350, 230, 300, breaksTab);
            missionsInUnitBx.Font = new Font("Segoe UI", 12);

            Label lbl10 = new Label
            {
                Location = new Point(450, 200),
                Size = new Size(200, 30),
                Text = "الوحدة الفرعية",
                Font = new Font("segoe ui", 12, FontStyle.Bold),
                ForeColor = Color.Black,
                RightToLeft = RightToLeft.Yes,
                Visible = false
            };
            breaksTab.Controls.Add(lbl10);


            if (GlobalVars.activeUnitName.Contains("المجموعة") || GlobalVars.activeUnitName.Contains("المجموعه"))
            {
                outsideCauseBx.Items.Clear();
                outsideCauseBx.Items.Add("اجازة");
                outsideCauseBx.Items.Add("مأمورية خارج الوحدة");
                outsideCauseBx.Items.Add("مأمورية داخل الوحدة");


                missionsInUnitBx.Items.Clear();
                missionsInUnitBx.Items.Add("المجموعة");
                missionsInUnitBx.Items.Add("المستودع");
                missionsInUnitBx.Items.Add("الكتيبة");
                missionsInUnitBx.Hide();
            }
            else
            {
                outsideCauseBx.Items.Clear();
                outsideCauseBx.Items.Add("اجازة");
                outsideCauseBx.Items.Add("مأمورية");
                missionsInUnitBx.Hide();
            }
            //



            // Hold references if you need them later
            TextBox[] breaksTextBoxes = new TextBox[17];

            (int x, int y, int width, string hint)[] breaksData = new (int, int, int, string)[]
            {
    (680,  140, 300, ""),        // 0
    (350, 130, 300, ""),        // 1
    (680, 320,  90, " سنة "),  // 2
    (785, 320,  90, " شهر "),  // 3
    (885, 320,  90, " يوم "),  // 4
    (680, 400,  90, " سنة "),  // 5
    (785, 400,  90, " شهر "),  // 6
    (885, 400,  90, " يوم "),  // 7
    (350, 210, 300, ""),        // 8
    (350, 290, 300, ""),         // 9
    (580, 480, 300, ""),         // 10
    (680, 580,  90, " سنة "),  // 11
    (785, 580,  90, " شهر "),  // 12
    (885, 580,  90, " يوم "),  // 13
    (500, 580,  90, " سعت "),  // 14
    (70, 210, 250, ""),   // 15
    (680,  60, 300, ""),        // 16
            };

            for (int i = 0; i < breaksData.Length; i++)
            {
                var txt = new TextBox
                {
                    Location = new Point(breaksData[i].x, breaksData[i].y),
                    Size = new Size(breaksData[i].width, 40),
                    Font = new Font("Segoe UI", 12),
                    RightToLeft = RightToLeft.Yes,
                    BorderStyle = BorderStyle.Fixed3D,
                    PlaceholderText = breaksData[i].hint
                };

                breaksTab.Controls.Add(txt);
                breaksTextBoxes[i] = txt;
            }

            breaksTypesBx.Hide();
            breaksTextBoxes[1].Hide();
            breaksTextBoxes[8].Hide();
            breaksTextBoxes[9].Hide();
            breaksTextBoxes[15].Hide();


            breaksTextBoxes[14].Hide();
            breaksTextBoxes[13].Hide();
            breaksTextBoxes[12].Hide();
            breaksTextBoxes[11].Hide();
            breaksTextBoxes[10].Hide();

            breaksTextBoxes[0].Enabled = false;
            breaksTextBoxes[16].Enabled = false;

            searchBtn = CreateAdvancedSearchBtn(750, 20, "بــحـــث", 120, breaksTab);
            searchBtn.Click += (s, ev) =>
            {
                search search = new search();
                search.ShowDialog();
                breaksTextBoxes[16].Text = GlobalVars.name;
                breaksTextBoxes[0].Text = GlobalVars.iD;
            };

            Label lbl1 = new Label
            {
                Location = new Point(450, 100),
                Size = new Size(200, 30),
                Text = "نـوع الأجـازة",
                Font = new Font("segoe ui", 12, FontStyle.Bold),
                ForeColor = Color.Black,
                RightToLeft = RightToLeft.Yes,
                Visible = false
            };
            Label lbl2 = new Label
            {
                Location = new Point(450, 180),
                Size = new Size(200, 30),
                Text = "مِـنـحـة ( إن وجـد )",
                Font = new Font("segoe ui", 12, FontStyle.Bold),
                ForeColor = Color.Black,
                RightToLeft = RightToLeft.Yes,
                Visible = false
            };
            Label lbl3 = new Label
            {
                Location = new Point(450, 260),
                Size = new Size(200, 30),
                Text = "خـصـم ( إن وجـد )",
                Font = new Font("segoe ui", 12, FontStyle.Bold),
                ForeColor = Color.Black,
                RightToLeft = RightToLeft.Yes,
                Visible = false
            };
            Label lbl4 = new Label
            {
                Location = new Point(450, 100),
                Size = new Size(200, 30),
                Text = "مكان المأمورية",
                Font = new Font("segoe ui", 12, FontStyle.Bold),
                ForeColor = Color.Black,
                RightToLeft = RightToLeft.Yes,
                Visible = false
            };
            Label lbl5 = new Label
            {
                Location = new Point(70, 180),
                Size = new Size(250, 30),
                Text = "الآمـر بالمنحـة / الخـصـم ( إن وجـد )",
                Font = new Font("segoe ui", 12, FontStyle.Bold),
                ForeColor = Color.Black,
                RightToLeft = RightToLeft.Yes,
                Visible = false
            };

            breaksTab.Controls.Add(lbl1);
            breaksTab.Controls.Add(lbl2);
            breaksTab.Controls.Add(lbl3);
            breaksTab.Controls.Add(lbl4);
            breaksTab.Controls.Add(lbl5);


            outsideCauseBx.SelectedIndexChanged += (s, ev) =>
            {
                string value = outsideCauseBx.Text.Trim();

                if (value == "مأمورية خارج الوحدة")
                {
                    lbl1.Visible = false;
                    lbl2.Visible = false;
                    lbl3.Visible = false;
                    lbl4.Visible = true;
                    lbl5.Visible = false;
                    breaksTextBoxes[1].Show();
                    breaksTypesBx.Hide();
                    breaksTextBoxes[8].Hide();
                    breaksTextBoxes[9].Hide();
                    breaksTextBoxes[15].Hide();

                    lbl10.Visible = false;
                    missionsInUnitBx.Hide();
                }
                else if (value == "مأمورية داخل الوحدة")
                {
                    lbl10.Visible = true;
                    missionsInUnitBx.Show();

                    lbl1.Visible = false;
                    lbl2.Visible = false;
                    lbl3.Visible = false;
                    lbl4.Visible = false;
                    lbl5.Visible = false;
                    breaksTextBoxes[1].Hide();
                    breaksTypesBx.Hide();
                    breaksTextBoxes[8].Hide();
                    breaksTextBoxes[9].Hide();
                    breaksTextBoxes[15].Hide();
                }
                else if (value == "مأمورية")
                {
                    lbl1.Visible = false;
                    lbl2.Visible = false;
                    lbl3.Visible = false;
                    lbl4.Visible = true;
                    lbl5.Visible = false;
                    breaksTextBoxes[1].Show();
                    breaksTypesBx.Hide();
                    breaksTextBoxes[8].Hide();
                    breaksTextBoxes[9].Hide();
                    breaksTextBoxes[15].Hide();

                    lbl10.Visible = false;
                    missionsInUnitBx.Hide();
                }
                else if (value == "اجازة")
                {
                    lbl1.Visible = true;
                    lbl2.Visible = true;
                    lbl3.Visible = true;
                    lbl5.Visible = true;
                    lbl4.Visible = false;
                    breaksTypesBx.Show();
                    breaksTextBoxes[1].Hide();
                    breaksTextBoxes[8].Show();
                    breaksTextBoxes[9].Show();
                    breaksTextBoxes[15].Show();

                    lbl10.Visible = false;
                    missionsInUnitBx.Hide();
                }
              
            };

           

            breaksTextBoxes[0].MaxLength = 13;
            breaksTextBoxes[0].KeyPress += (sender, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            };

          
            breaksTextBoxes[2].MaxLength = 4;
            breaksTextBoxes[2].KeyPress += (sender, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            };

            breaksTextBoxes[3].MaxLength = 2;
            breaksTextBoxes[3].KeyPress += (sender, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            };

            breaksTextBoxes[4].MaxLength = 2;
            breaksTextBoxes[4].KeyPress += (sender, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            };

            breaksTextBoxes[5].MaxLength = 4;
            breaksTextBoxes[5].KeyPress += (sender, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            };

            breaksTextBoxes[6].MaxLength = 2;
            breaksTextBoxes[6].KeyPress += (sender, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            };
            breaksTextBoxes[7].MaxLength = 2;
            breaksTextBoxes[7].KeyPress += (sender, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            };

            breaksTextBoxes[10].MaxLength = 4;
            breaksTextBoxes[10].KeyPress += (sender, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            };

            breaksTextBoxes[11].MaxLength = 4;
            breaksTextBoxes[11].KeyPress += (sender, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            };

            breaksTextBoxes[12].MaxLength = 2;
            breaksTextBoxes[12].KeyPress += (sender, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            };

            breaksTextBoxes[13].MaxLength = 2;
            breaksTextBoxes[13].KeyPress += (sender, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            };


            SetupRangeTextBox(breaksTextBoxes[4], 1, 31);
            SetupRangeTextBox(breaksTextBoxes[7], 1, 31);
            SetupRangeTextBox(breaksTextBoxes[3], 1, 12);
            SetupRangeTextBox(breaksTextBoxes[6], 1, 12);


            breaksTextBoxes[2].KeyPress += DigitsOnly_KeyPress;
            breaksTextBoxes[2].MaxLength = 4;
            breaksTextBoxes[5].KeyPress += DigitsOnly_KeyPress;
            breaksTextBoxes[5].MaxLength = 4;


            breaksAddVacBtn = CreateInsertBtn(650, 500, 250, 50, "إضــافــة", breaksTab);
            breaksAddVacBtn.Click += (s, ev) =>
            {
                // Validate basic input
                if (string.IsNullOrWhiteSpace(breaksTextBoxes[0].Text))
                {
                    MessageBox.Show("من فضلك املأ رقم العسكري", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int personId = -1;
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();

                    // Get PersonID from MilitaryID
                    string findPersonQuery = "SELECT PersonID FROM Person WHERE MilitaryID = @militaryId";
                    using (var cmd = new MySqlCommand(findPersonQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@militaryId", breaksTextBoxes[0].Text.Trim());
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                            personId = Convert.ToInt32(result);
                        else
                        {
                            MessageBox.Show("لم يتم العثور على الشخص برقم عسكري مطابق", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    string fromDate = BuildDate(breaksTextBoxes[2].Text, breaksTextBoxes[3].Text, breaksTextBoxes[4].Text);
                    string toDate = BuildDate(breaksTextBoxes[5].Text, breaksTextBoxes[6].Text, breaksTextBoxes[7].Text);

                    if (outsideCauseBx.Text == "اجازة")
                    {
                        // Validate vacation fields
                        if (string.IsNullOrWhiteSpace(breaksTypesBx.Text) ||
                            string.IsNullOrWhiteSpace(breaksTextBoxes[2].Text) ||
                            string.IsNullOrWhiteSpace(breaksTextBoxes[3].Text) ||
                            string.IsNullOrWhiteSpace(breaksTextBoxes[4].Text) ||
                            string.IsNullOrWhiteSpace(breaksTextBoxes[5].Text) ||
                            string.IsNullOrWhiteSpace(breaksTextBoxes[6].Text) ||
                            string.IsNullOrWhiteSpace(breaksTextBoxes[7].Text))
                        {
                            MessageBox.Show("من فضلك املأ جميع بيانات الإجازة قبل الإضافة", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // Check for duplicate vacation
                        string checkDuplicateSql = @"
SELECT COUNT(*) FROM Breaks
WHERE PersonID = @personId AND VacationType = @vacType
AND DateFrom = @dateFrom AND DateTo = @dateTo";

                        using (var cmdCheck = new MySqlCommand(checkDuplicateSql, conn))
                        {
                            cmdCheck.Parameters.AddWithValue("@personId", personId);
                            cmdCheck.Parameters.AddWithValue("@vacType", breaksTypesBx.Text);
                            cmdCheck.Parameters.AddWithValue("@dateFrom", fromDate);
                            cmdCheck.Parameters.AddWithValue("@dateTo", toDate);

                            int count = Convert.ToInt32(cmdCheck.ExecuteScalar());
                            if (count > 0)
                            {
                                MessageBox.Show("هذه الاجازة موجودة بالفعل", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                        }

                        // Insert vacation
                        string insertSql = @"
INSERT INTO Breaks
    (PersonID, VacationType, DateFrom, DateTo, Reward, Penalty, commander)
VALUES
    (@personId, @vacType, @dateFrom, @dateTo, @grant, @penalty, @comma)";

                        using (var cmdInsert = new MySqlCommand(insertSql, conn))
                        {
                            cmdInsert.Parameters.AddWithValue("@personId", personId);
                            cmdInsert.Parameters.AddWithValue("@vacType", breaksTypesBx.Text);
                            cmdInsert.Parameters.AddWithValue("@dateFrom", fromDate);
                            cmdInsert.Parameters.AddWithValue("@dateTo", toDate);
                            cmdInsert.Parameters.AddWithValue("@grant", breaksTextBoxes[8].Text);
                            cmdInsert.Parameters.AddWithValue("@penalty", breaksTextBoxes[9].Text);
                            cmdInsert.Parameters.AddWithValue("@comma", breaksTextBoxes[15].Text);

                            cmdInsert.ExecuteNonQuery();
                        }

                        // Update Person status if needed
                        if (DateTime.Parse(toDate) > GlobalVars.manualDate)
                        {
                            string updatePersonSql = @"
UPDATE Person
SET ExistOrNotExist = 'خارج',
    goneWhere = @where,
    goneDate = @goneDate
WHERE PersonID = @personId";

                            using (var cmdUpdate = new MySqlCommand(updatePersonSql, conn))
                            {
                                cmdUpdate.Parameters.AddWithValue("@personId", personId);
                                cmdUpdate.Parameters.AddWithValue("@where", breaksTypesBx.Text);
                                cmdUpdate.Parameters.AddWithValue("@goneDate", toDate);
                                cmdUpdate.ExecuteNonQuery();
                            }
                        }

                        MessageBox.Show("تم إضافة البيانات بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (outsideCauseBx.Text == "مأمورية خارج الوحدة" || outsideCauseBx.Text == "مأمورية")
                    {
                        // Validate mission fields
                        if (string.IsNullOrWhiteSpace(breaksTextBoxes[1].Text) ||
                            string.IsNullOrWhiteSpace(breaksTextBoxes[2].Text) ||
                            string.IsNullOrWhiteSpace(breaksTextBoxes[3].Text) ||
                            string.IsNullOrWhiteSpace(breaksTextBoxes[4].Text) ||
                            string.IsNullOrWhiteSpace(breaksTextBoxes[5].Text) ||
                            string.IsNullOrWhiteSpace(breaksTextBoxes[6].Text) ||
                            string.IsNullOrWhiteSpace(breaksTextBoxes[7].Text))
                        {
                            MessageBox.Show("من فضلك املأ جميع بيانات المأمورية قبل الإضافة", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // Check for duplicate mission
                        string checkDuplicateSql = @"
SELECT COUNT(*) FROM Missions
WHERE PersonID = @personId AND MissionType = @missTyp
AND DateFrom = @dateFrom AND DateTo = @dateTo";

                        using (var cmdCheck = new MySqlCommand(checkDuplicateSql, conn))
                        {
                            cmdCheck.Parameters.AddWithValue("@personId", personId);
                            cmdCheck.Parameters.AddWithValue("@missTyp", breaksTextBoxes[1].Text);
                            cmdCheck.Parameters.AddWithValue("@dateFrom", fromDate);
                            cmdCheck.Parameters.AddWithValue("@dateTo", toDate);

                            int count = Convert.ToInt32(cmdCheck.ExecuteScalar());
                            if (count > 0)
                            {
                                MessageBox.Show("هذه المأمورية موجودة بالفعل", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                        }

                        // Insert mission
                        string insertSql = @"
INSERT INTO Missions
    (PersonID, MissionType, DateFrom, DateTo)
VALUES
    (@personId, @missTyp, @dateFrom, @dateTo)";

                        using (var cmdInsert = new MySqlCommand(insertSql, conn))
                        {
                            cmdInsert.Parameters.AddWithValue("@personId", personId);
                            cmdInsert.Parameters.AddWithValue("@missTyp", breaksTextBoxes[1].Text);
                            cmdInsert.Parameters.AddWithValue("@dateFrom", fromDate);
                            cmdInsert.Parameters.AddWithValue("@dateTo", toDate);
                            cmdInsert.ExecuteNonQuery();
                        }

                        // Update Person status if needed
                        if (DateTime.Parse(toDate) > GlobalVars.manualDate)
                        {
                            string updatePersonSql = @"
UPDATE Person
SET ExistOrNotExist = 'خارج',
    goneWhere = @where,
    goneDate = @goneDate
WHERE PersonID = @personId";

                            using (var cmdUpdate = new MySqlCommand(updatePersonSql, conn))
                            {
                                cmdUpdate.Parameters.AddWithValue("@personId", personId);
                                cmdUpdate.Parameters.AddWithValue("@where", breaksTextBoxes[1].Text); // MissionType
                                cmdUpdate.Parameters.AddWithValue("@goneDate", toDate);
                                cmdUpdate.ExecuteNonQuery();
                            }
                        }

                        MessageBox.Show("تم إضافة البيانات بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (outsideCauseBx.Text == "مأمورية داخل الوحدة")
                    {
                        if (string.IsNullOrWhiteSpace(missionsInUnitBx.Text))
                        {
                            MessageBox.Show("من فضلك اختر الوحدة الفرعية", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        int originalPersonId = -1;
                        string originalMilitaryID = string.Empty;
                        string originalUnitName = string.Empty;

                        using (var myConn = DbConnection.GetConnection())
                        {
                            myConn.Open();

                            // 1️⃣ Get original person data
                            string getPersonSql = @"SELECT * FROM Person WHERE MilitaryID = @militaryId";
                            using (var cmd = new MySqlCommand(getPersonSql, myConn))
                            {
                                cmd.Parameters.AddWithValue("@militaryId", breaksTextBoxes[0].Text.Trim());
                                using (var reader = cmd.ExecuteReader())
                                {
                                    if (reader.Read())
                                    {
                                        originalPersonId = Convert.ToInt32(reader["PersonID"]);
                                        originalMilitaryID = reader["MilitaryID"].ToString();
                                        originalUnitName = reader["UnitName"].ToString();
                                    }
                                    else
                                    {
                                        MessageBox.Show("لم يتم العثور على الشخص", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        return;
                                    }
                                }
                            }

                            // 2️⃣ Generate new MilitaryID by appending "0009"
                            string pattern = "0009";
                            string newMilitaryID = originalMilitaryID + pattern;

                            // 3️⃣ Insert new person with original unit, ExistOrNotExist = 'خارج', SubUnit = missionsInUnitBx.Text, SubUnitDate = fromDate, goneWhere = SubUnit
                            string insertSql = @"
INSERT INTO Person
(MilitaryID, FullName, MilitarySpecial, UnitName, DateOfRecruitment, DateOfRetirement, CulturalLevel,
Qualification, inWork, outWork, familyIncome, PlaceOfBirth, CurrentPlace, MartialStatus, RankID, IconID,
Phone, Religion, WarPosition, Mask, Blood, ExistOrNotExist, goneWhere, goneDate, Identifier, MissionID,
BreakID, UnitId, CurrentORBench, SubUnit, SubUnitDate)
SELECT @newMilitaryID, FullName, MilitarySpecial, @originalUnitName, DateOfRecruitment, DateOfRetirement, CulturalLevel,
Qualification, inWork, outWork, familyIncome, PlaceOfBirth, CurrentPlace, MartialStatus, RankID, IconID,
Phone, Religion, WarPosition, Mask, Blood, 'خارج', @subUnit, goneDate, Identifier, MissionID,
BreakID, UnitId, CurrentORBench, @subUnit, @subUnitDate
FROM Person
WHERE PersonID = @personId";

                            using (var cmdInsert = new MySqlCommand(insertSql, myConn))
                            {
                                cmdInsert.Parameters.AddWithValue("@newMilitaryID", newMilitaryID);
                                cmdInsert.Parameters.AddWithValue("@originalUnitName", originalUnitName);
                                cmdInsert.Parameters.AddWithValue("@personId", originalPersonId);
                                cmdInsert.Parameters.AddWithValue("@subUnit", missionsInUnitBx.Text);       // set SubUnit and goneWhere
                                cmdInsert.Parameters.AddWithValue("@subUnitDate", fromDate);                  // set SubUnitDate
                                cmdInsert.ExecuteNonQuery();
                            }



                            // 4️⃣ Update original person's UnitName to the selected sub-unit
                            string updateSql = @"UPDATE Person SET UnitName = @newUnit WHERE PersonID = @personId";
                            using (var cmdUpdate = new MySqlCommand(updateSql, myConn))
                            {
                                cmdUpdate.Parameters.AddWithValue("@newUnit", missionsInUnitBx.Text);
                                cmdUpdate.Parameters.AddWithValue("@personId", originalPersonId);
                                cmdUpdate.ExecuteNonQuery();
                            }

                            myConn.Close();
                        }

                        MessageBox.Show("تمت إضافة مأمورية داخل الوحدة بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }



                }
            };



            breaksMissEditBtn = CreateInsertBtn(350, 500, 250, 50, "تـعـديـل", breaksTab);
            breaksMissEditBtn.Click += (s, ev) =>
            {
                if (currentPersonId == -1)
                {
                    int choice = ConfirmationForm.Show(
"هل تريد تعديل الاجازات أم المأموريات ؟",
"الاجازات",
"المأموريات"
);
                    if (choice == 1)
                    {
                        new search("").ShowDialog();
                        if (!string.IsNullOrWhiteSpace(GlobalVars.personID))
                        {
                            currentPersonId = int.Parse(GlobalVars.personID);
                            new search("breaks").ShowDialog();
                            if (!string.IsNullOrWhiteSpace(GlobalVars.selectedNum))
                            {
                                // show the controls
                                lbl1.Visible = true;
                                lbl2.Visible = true;
                                lbl3.Visible = true;
                                lbl5.Visible = true;
                                lbl4.Visible = false;
                                breaksTypesBx.Show();
                                breaksTextBoxes[1].Hide();
                                breaksTextBoxes[8].Show();
                                breaksTextBoxes[9].Show();
                                breaksTextBoxes[15].Show();
                                // fill with data
                                breaksTextBoxes[0].Text = GlobalVars.iD;
                                breaksTextBoxes[16].Text = GlobalVars.name;

                                outsideCauseBx.SelectedIndex = 0;
                                outsideCauseBx.Enabled = false;
                                breaksTypesBx.Text = GlobalVars.selectedBreakType;

                                breaksTextBoxes[2].Text = GlobalVars.fromYear;
                                breaksTextBoxes[3].Text = GlobalVars.fromMonth;
                                breaksTextBoxes[4].Text = GlobalVars.fromDay;

                                breaksTextBoxes[5].Text = GlobalVars.toYear;
                                breaksTextBoxes[6].Text = GlobalVars.toMonth;
                                breaksTextBoxes[7].Text = GlobalVars.toDay;

                                breaksTextBoxes[8].Text = GlobalVars.selectedBreakReward;
                                breaksTextBoxes[9].Text = GlobalVars.selectedBreakPen;
                                breaksTextBoxes[15].Text = GlobalVars.selectedBreakComm;

                                ConfirmationForm.Show("تم تحميل البيانات. الآن يمكنك التعديل ثم الضغط مرة أخرى على \"تعديل\" لحفظ التغييرات.", type: ConfirmationForm.MessageType.Info);

                            }
                            else
                            {
                                currentPersonId = -1;
                            }
                        }

                    }
                    else if (choice == 2)
                    {
                        new search("").ShowDialog();
                        if (!string.IsNullOrWhiteSpace(GlobalVars.personID))
                        {
                            currentPersonId = int.Parse(GlobalVars.personID);
                            new search("missions").ShowDialog();
                            if (!string.IsNullOrWhiteSpace(GlobalVars.selectedNum))
                            {
                                // show the controls
                                lbl4.Visible = true;
                                breaksTextBoxes[1].Show();
                                // fill with data
                                breaksTextBoxes[0].Text = GlobalVars.iD;
                                breaksTextBoxes[16].Text = GlobalVars.name;

                                outsideCauseBx.SelectedIndex = 1;
                                outsideCauseBx.Enabled = false;

                                breaksTextBoxes[2].Text = GlobalVars.fromYear;
                                breaksTextBoxes[3].Text = GlobalVars.fromMonth;
                                breaksTextBoxes[4].Text = GlobalVars.fromDay;

                                breaksTextBoxes[5].Text = GlobalVars.toYear;
                                breaksTextBoxes[6].Text = GlobalVars.toMonth;
                                breaksTextBoxes[7].Text = GlobalVars.toDay;

                                breaksTextBoxes[1].Text = GlobalVars.selectedBreakType;

                                ConfirmationForm.Show("تم تحميل البيانات. الآن يمكنك التعديل ثم الضغط مرة أخرى على \"تعديل\" لحفظ التغييرات.", type: ConfirmationForm.MessageType.Info);

                            }
                            else
                            {
                                currentPersonId = -1;
                            }
                        }

                    }
                }
                else 
                {
                    if (outsideCauseBx.SelectedIndex == 0)
                    {
                        using (var conn = DbConnection.GetConnection())
                        {
                            conn.Open();

                            // 1️⃣ Update the breaks record
                            string updateSql = @"
UPDATE breaks
SET
    VacationType = @vacType,
    DateFrom = @fromDate,
    DateTo = @toDate,
    Reward = @reward,
    Penalty = @penalty,
    commander = @commander
WHERE BreakID = @brkID";

                            using (var cmd = new MySqlCommand(updateSql, conn))
                            {
                                cmd.Parameters.AddWithValue("@vacType", breaksTypesBx.Text);

                                cmd.Parameters.AddWithValue("@fromDate",
                                    !string.IsNullOrWhiteSpace(breaksTextBoxes[2].Text) &&
                                    !string.IsNullOrWhiteSpace(breaksTextBoxes[3].Text) &&
                                    !string.IsNullOrWhiteSpace(breaksTextBoxes[4].Text)
                                        ? new DateTime(int.Parse(breaksTextBoxes[2].Text),
                                                       int.Parse(breaksTextBoxes[3].Text),
                                                       int.Parse(breaksTextBoxes[4].Text))
                                        : DBNull.Value
                                );

                                cmd.Parameters.AddWithValue("@toDate",
                                    !string.IsNullOrWhiteSpace(breaksTextBoxes[5].Text) &&
                                    !string.IsNullOrWhiteSpace(breaksTextBoxes[6].Text) &&
                                    !string.IsNullOrWhiteSpace(breaksTextBoxes[7].Text)
                                        ? new DateTime(int.Parse(breaksTextBoxes[5].Text),
                                                       int.Parse(breaksTextBoxes[6].Text),
                                                       int.Parse(breaksTextBoxes[7].Text))
                                        : DBNull.Value
                                );

                                cmd.Parameters.AddWithValue("@reward", breaksTextBoxes[8].Text);
                                cmd.Parameters.AddWithValue("@penalty", breaksTextBoxes[9].Text);
                                cmd.Parameters.AddWithValue("@commander", breaksTextBoxes[15].Text);
                                cmd.Parameters.AddWithValue("@brkID", GlobalVars.selectedNum);

                                cmd.ExecuteNonQuery();
                            }

                            // 2️⃣ Update Person status if vacation is ongoing (after manual date)
                            DateTime toDateValue;
                            if (DateTime.TryParse(BuildDate(breaksTextBoxes[5].Text, breaksTextBoxes[6].Text, breaksTextBoxes[7].Text), out toDateValue) &&
                                toDateValue > GlobalVars.manualDate)
                            {
                                string updatePersonSql = @"
UPDATE Person
SET ExistOrNotExist = 'خارج',
    goneWhere = @where,
    goneDate = @goneDate
WHERE PersonID = @personId";

                                using (var cmdUpdatePerson = new MySqlCommand(updatePersonSql, conn))
                                {
                                    cmdUpdatePerson.Parameters.AddWithValue("@personId", currentPersonId);
                                    cmdUpdatePerson.Parameters.AddWithValue("@where", breaksTypesBx.Text);
                                    cmdUpdatePerson.Parameters.AddWithValue("@goneDate", toDateValue); // <-- Set تاريخ العودة
                                    cmdUpdatePerson.ExecuteNonQuery();
                                }
                            }

                            MessageBox.Show("تم تحديث البيانات بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // 3️⃣ Reset for next operation
                            currentPersonId = -1;
                            GlobalVars.personID = null;
                            GlobalVars.selectedNum = null;
                            GlobalVars.iD = null;
                            GlobalVars.name = null;
                            GlobalVars.fromYear = null;
                            GlobalVars.fromMonth = null;
                            GlobalVars.fromDay = null;
                            GlobalVars.toYear = null;
                            GlobalVars.toMonth = null;
                            GlobalVars.toDay = null;
                            GlobalVars.selectedBreakType = null;
                            GlobalVars.selectedBreakReward = null;
                            GlobalVars.selectedBreakPen = null;
                            GlobalVars.selectedBreakComm = null;

                            // Clear textboxes
                            for (int i = 0; i < breaksTextBoxes.Length; i++)
                                breaksTextBoxes[i].Text = string.Empty;

                            // Reset combo boxes
                            breaksTypesBx.SelectedIndex = -1;
                            outsideCauseBx.SelectedIndex = -1;

                            // Hide the controls
                            lbl1.Visible = false;
                            lbl2.Visible = false;
                            lbl3.Visible = false;
                            lbl5.Visible = false;
                            lbl4.Visible = false;
                            breaksTypesBx.Hide();
                            breaksTextBoxes[1].Hide();
                            breaksTextBoxes[8].Hide();
                            breaksTextBoxes[9].Hide();
                            breaksTextBoxes[15].Hide();
                        }
                    }



                    else if (outsideCauseBx.SelectedIndex == 1)
                    {
                        using (var conn = DbConnection.GetConnection())
                        {
                            conn.Open();

                            // 1️⃣ Update the missions record
                            string updateSql = @"
UPDATE missions
SET
    MissionType = @missTyp,
    DateFrom = @fromDate,
    DateTo = @toDate
WHERE MissionID = @missID";

                            using (var cmd = new MySqlCommand(updateSql, conn))
                            {
                                cmd.Parameters.AddWithValue("@missTyp", breaksTextBoxes[1].Text);

                                cmd.Parameters.AddWithValue("@fromDate",
                                    !string.IsNullOrWhiteSpace(breaksTextBoxes[2].Text) &&
                                    !string.IsNullOrWhiteSpace(breaksTextBoxes[3].Text) &&
                                    !string.IsNullOrWhiteSpace(breaksTextBoxes[4].Text)
                                        ? new DateTime(int.Parse(breaksTextBoxes[2].Text),
                                                       int.Parse(breaksTextBoxes[3].Text),
                                                       int.Parse(breaksTextBoxes[4].Text))
                                        : DBNull.Value
                                );

                                cmd.Parameters.AddWithValue("@toDate",
                                    !string.IsNullOrWhiteSpace(breaksTextBoxes[5].Text) &&
                                    !string.IsNullOrWhiteSpace(breaksTextBoxes[6].Text) &&
                                    !string.IsNullOrWhiteSpace(breaksTextBoxes[7].Text)
                                        ? new DateTime(int.Parse(breaksTextBoxes[5].Text),
                                                       int.Parse(breaksTextBoxes[6].Text),
                                                       int.Parse(breaksTextBoxes[7].Text))
                                        : DBNull.Value
                                );

                                cmd.Parameters.AddWithValue("@missID", GlobalVars.selectedNum);
                                cmd.ExecuteNonQuery();
                            }

                            // 2️⃣ Update Person status if mission is ongoing (after manual date)
                            DateTime toDateValue;
                            if (DateTime.TryParse(BuildDate(breaksTextBoxes[5].Text, breaksTextBoxes[6].Text, breaksTextBoxes[7].Text), out toDateValue) &&
                                toDateValue > GlobalVars.manualDate)
                            {
                                string updatePersonSql = @"
UPDATE Person
SET ExistOrNotExist = 'خارج',
    goneWhere = @where,
    goneDate = @goneDate
WHERE PersonID = @personId";

                                using (var cmdUpdatePerson = new MySqlCommand(updatePersonSql, conn))
                                {
                                    cmdUpdatePerson.Parameters.AddWithValue("@personId", currentPersonId);
                                    cmdUpdatePerson.Parameters.AddWithValue("@where", breaksTextBoxes[1].Text); // MissionType
                                    cmdUpdatePerson.Parameters.AddWithValue("@goneDate", toDateValue); // تاريخ العودة
                                    cmdUpdatePerson.ExecuteNonQuery();
                                }
                            }

                            MessageBox.Show("تم تحديث البيانات بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // 3️⃣ Reset for next operation
                            currentPersonId = -1;
                            GlobalVars.personID = null;
                            GlobalVars.selectedNum = null;
                            GlobalVars.iD = null;
                            GlobalVars.name = null;
                            GlobalVars.fromYear = null;
                            GlobalVars.fromMonth = null;
                            GlobalVars.fromDay = null;
                            GlobalVars.toYear = null;
                            GlobalVars.toMonth = null;
                            GlobalVars.toDay = null;
                            GlobalVars.selectedBreakType = null;

                            // Clear textboxes
                            for (int i = 0; i < breaksTextBoxes.Length; i++)
                                breaksTextBoxes[i].Text = string.Empty;

                            // Reset combo boxes
                            outsideCauseBx.SelectedIndex = -1;

                            // Hide the controls
                            lbl4.Visible = false;
                            breaksTextBoxes[1].Hide();
                        }
                    }


                    else { }
                }
            };

            breaksMissRemoveBtn = CreateInsertBtn(50, 500, 250, 50, "حـذف", breaksTab);
            breaksMissRemoveBtn.Click += (s, ev) =>
            {
                int choice = ConfirmationForm.Show(
 "هل تريد حـذف الاجازات أم المأموريات ؟",
 "الاجازات",
 "المأموريات"
 );
                if (choice == 1)
                {
                    new search("").ShowDialog();
                    if (!string.IsNullOrEmpty(GlobalVars.personID))
                    {
                        new search("breaksRemove").ShowDialog();
                    }
                }
                else if (choice == 2)
                {
                    int index = ConfirmationForm.Show(
 "هل تريد حـذف المأموريات الداخلية أم الخارجية ؟",
 "مأموريات خارجية",
 "مأموريات داخلية" , 150
 );

                    if (index == 1)
                    {
                        new search("").ShowDialog();
                        if (!string.IsNullOrEmpty(GlobalVars.personID))
                        {
                            new search("missionsRemove").ShowDialog();
                        }
                    }
                    else if (index == 2)
                    {
                        new search("missionsINRemove").ShowDialog();
                    }

                   
                }
            };







            //           



            //// judges Information Panel
            ///
           
            Label selectedUnit = new Label
            {
                Location = new Point(450, 180),
                Size = new Size(200, 30),
                Text = "الوحدة التابع لها",
                Font = new Font("segoe ui", 12, FontStyle.Bold),
                ForeColor = Color.Black,
                RightToLeft = RightToLeft.Yes,
            };

            judgeTab.Controls.Add(selectedUnit);

            CreateInfoLabels(780, 20, "نـوع العقوبـة", judgeTab, 200); //80 +
            CreateInfoLabels(780, 100, "اختر الوحدة التابع لها الفرد", judgeTab, 200); //80 +
            CreateInfoLabels(880, 180, "الاســـم", judgeTab, 100); //80 +
            CreateInfoLabels(780, 260, "سـبــب العـقـوبــة", judgeTab, 200); //80 + (20 + 80)
            CreateInfoLabels(780, 340, "الآمـر بالعـقـوبـة", judgeTab, 200); //80 + (20 + 80)
            CreateInfoLabels(780, 420, "مــدة العـقـوبــة", judgeTab, 200); //80 + (20 + 80)
            CreateInfoLabels(450, 420, "مـــن", judgeTab, 200); //80 + (100 + 80)
            CreateInfoLabels(150, 420, "إلـــي", judgeTab, 200); //80 + (100 + 80)
            CreateInfoLabels(780, 500, "ملاحـظـات", judgeTab, 200); //80 + (100 + 80)



            TextBox[] judgeTextBoxes = new TextBox[11];

            (int x, int y, int width, string hint)[] judgeData = new (int, int, int, string)[]
            {
    (680,  210, 300, ""),     //0
    (680, 290, 300, ""),     //1
    (680, 370, 300, ""),     //2
    (680, 450, 300, "") ,    //3
    (420, 450,  70, " سنة "),   //4
    (500, 450,  70, " شهر "),   //5
    (580, 450,  70, " يوم "),   //6
    (120, 450,  70, " سنة "),   //7
    (200, 450,  70, " شهر "),   //8
    (280, 450,  70, " يوم "),   //9
    (350,  210, 300, ""),     //10
            };



            for (int i = 0; i < judgeData.Length; i++)
            {
                var txt = new TextBox
                {
                    Location = new Point(judgeData[i].x, judgeData[i].y),
                    Size = new Size(judgeData[i].width, 40),
                    Font = new Font("Segoe UI", 12),
                    RightToLeft = RightToLeft.Yes,
                    BorderStyle = BorderStyle.Fixed3D,
                    PlaceholderText = judgeData[i].hint
                };

                judgeTab.Controls.Add(txt);
                judgeTextBoxes[i] = txt;
            }

            TextBox notesBx = new TextBox
            {
                Location = new Point(680, 530),
                Size = new Size(300, 115),
                Multiline = true,
                Font = new Font("Segoe UI", 12),
                RightToLeft = RightToLeft.Yes,
                BorderStyle = BorderStyle.Fixed3D,
            };

            judgeTab.Controls.Add(notesBx);

            searchBtn = CreateAdvancedSearchBtn(750, 175, "بــحـــث", 120, judgeTab);
            searchBtn.Click += (s, ev) =>
            {
                search search = new search();
                search.ShowDialog();
                judgeTextBoxes[0].Text = GlobalVars.name;
            };





            ComboBox inORoutPersonMenu = CreateSearchMenu(680, 130, 300, judgeTab);
            inORoutPersonMenu.Items.AddRange(new string[] { "قوة الوحدة", "قوة وحدة اخري" });

            inORoutPersonMenu.Font = new Font("Segoe UI", 12);

            //default 
            judgeTextBoxes[0].Enabled = false;
            selectedUnit.Visible = false;
            judgeTextBoxes[10].Hide();


            ComboBox judgeMenu = CreateSearchMenu(730, 50, 250, judgeTab);
            judgeMenu.Items.AddRange(new string[] { "حبس", "حجز" });

            judgeMenu.Font = new Font("Segoe UI", 12);


            judgeMenu.SelectedIndexChanged += (s, ev) =>
            {
                string judgeMenuVal = judgeMenu.Text.Trim();
                if (judgeMenuVal == "حبس")
                {
                    inORoutPersonMenu.Enabled = true;

                    inORoutPersonMenu.SelectedValueChanged += (sender, e) =>
                    {
                        string inOrOutVal = inORoutPersonMenu.Text.Trim();
                        if (inOrOutVal == "قوة الوحدة")
                        {
                            judgeTextBoxes[0].Enabled = false;

                            selectedUnit.Visible = false;
                            judgeTextBoxes[10].Hide();
                        }
                        else if (inOrOutVal == "قوة وحدة اخري")
                        {
                            judgeTextBoxes[0].Enabled = true;

                            selectedUnit.Visible = true;
                            judgeTextBoxes[10].Show();
                        }
                    };
                }
                else if (judgeMenuVal == "حجز")
                {
                    inORoutPersonMenu.SelectedIndex = -1;
                    inORoutPersonMenu.Enabled = false;

                    judgeTextBoxes[0].Text = string.Empty;

                    judgeTextBoxes[0].Enabled = false;
                    selectedUnit.Visible = false;
                    judgeTextBoxes[10].Hide();
                }
            };
          
            judgeTextBoxes[0].KeyPress += (sender, e) =>
            {
                char c = e.KeyChar;
                if (char.IsControl(c) || char.IsWhiteSpace(c))
                    return;


                if (!((c >= '\u0600' && c <= '\u06FF') ||
                      (c >= '\u0750' && c <= '\u077F') ||
                      (c >= '\u08A0' && c <= '\u08FF')))
                {
                    e.Handled = true;
                }
            };
           
            judgeTextBoxes[4].MaxLength = 4;
            judgeTextBoxes[4].KeyPress += (sender, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            };
            judgeTextBoxes[5].MaxLength = 2;
            judgeTextBoxes[5].KeyPress += (sender, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            };
            judgeTextBoxes[6].MaxLength = 2;
            judgeTextBoxes[6].KeyPress += (sender, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            };
            judgeTextBoxes[7].MaxLength = 4;
            judgeTextBoxes[7].KeyPress += (sender, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            };
            judgeTextBoxes[8].MaxLength = 2;
            judgeTextBoxes[8].KeyPress += (sender, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            };
            judgeTextBoxes[9].MaxLength = 2;
            judgeTextBoxes[9].KeyPress += (sender, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            };

           

            judgeAddBtn = CreateInsertBtn(400, 600, 250, 50, "إضـافـة", judgeTab);
            judgeAddBtn.Click += (s, ev) =>
            {
                // 🟡 Check that type (حبس / حجز) is selected
                if (string.IsNullOrWhiteSpace(judgeMenu.Text))
                {
                    MessageBox.Show("من فضلك اختر قيمة من القائمة المنسدلة (حبس / حجز)", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 🟡 Build date strings
                string fromJudgeDate = BuildDate(judgeTextBoxes[4].Text, judgeTextBoxes[5].Text, judgeTextBoxes[6].Text);
                string toJudgeDate = BuildDate(judgeTextBoxes[7].Text, judgeTextBoxes[8].Text, judgeTextBoxes[9].Text);

                // 🟡 Check if essential fields are empty
                if (string.IsNullOrWhiteSpace(judgeTextBoxes[0].Text) ||
                    string.IsNullOrWhiteSpace(judgeTextBoxes[1].Text) ||
                    string.IsNullOrWhiteSpace(judgeTextBoxes[2].Text) ||
                    string.IsNullOrWhiteSpace(judgeTextBoxes[3].Text) ||
                    string.IsNullOrWhiteSpace(fromJudgeDate) ||
                    string.IsNullOrWhiteSpace(toJudgeDate))
                {
                    MessageBox.Show("من فضلك أكمل جميع البيانات المطلوبة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int? personId = null;
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();


                    if (inORoutPersonMenu.Text == "قوة وحدة اخري")
                    {
                        if (string.IsNullOrWhiteSpace(judgeTextBoxes[10].Text))
                        {
                            MessageBox.Show("من فضلك أدخل الوحدة التابع لها الفرد", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                    else 
                    {
                        string findPersonQuery = "SELECT PersonID FROM Person WHERE MilitaryID = @militaryId";
                        using (var cmd = new MySqlCommand(findPersonQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@militaryId", GlobalVars.iD);
                            object result = cmd.ExecuteScalar();
                            if (result != null && result != DBNull.Value)
                                personId = Convert.ToInt32(result);
                            else
                            {
                                MessageBox.Show("لم يتم العثور على الشخص برقم عسكري مطابق", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                        }
                    }
                    // 🔹 1. Get PersonID using MilitaryID

                    string checkQuery = @"
SELECT COUNT(*) FROM Judgement 
WHERE 
    (@pid IS NULL AND PersonID IS NULL OR PersonID = @pid)
    AND FromDate = @from 
    AND ToDate = @to
    AND JudgementReason = @reason
    AND Identifier = @identifier;
";

                    using (var checkCmd = new MySqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@pid", (object?)personId ?? DBNull.Value);
                        checkCmd.Parameters.AddWithValue("@from", fromJudgeDate);
                        checkCmd.Parameters.AddWithValue("@to", toJudgeDate);
                        checkCmd.Parameters.AddWithValue("@reason", judgeTextBoxes[1].Text);
                        checkCmd.Parameters.AddWithValue("@identifier", judgeMenu.Text); // "حبس" or "حجز"

                        int exists = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (exists > 0)
                        {
                            MessageBox.Show("هذه البيانات موجودة بالفعل", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }


                    // 🔹 3. Insert into Judgement table with Identifier
                    string insertSql = @"
INSERT INTO Judgement
(PersonID, JudgementReason, JudgementCommander, FromDate, ToDate, JudgementPeriod, FullName, ExternalUnit, notes,Identifier,UnitCode)
VALUES
(@personId, @reason, @commander, @fromDate, @toDate, @period, @fullname, @exunit, @notes,@identifier,@UID)";

                    using (var cmd = new MySqlCommand(insertSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@personId", personId);
                        cmd.Parameters.AddWithValue("@reason", judgeTextBoxes[1].Text);
                        cmd.Parameters.AddWithValue("@commander", judgeTextBoxes[2].Text);
                        cmd.Parameters.AddWithValue("@period", judgeTextBoxes[3].Text);
                        cmd.Parameters.AddWithValue("@fromDate", fromJudgeDate);
                        cmd.Parameters.AddWithValue("@toDate", toJudgeDate);
                        cmd.Parameters.AddWithValue("@fullname", judgeTextBoxes[0].Text);
                        cmd.Parameters.AddWithValue("@exunit", judgeTextBoxes[10].Text);
                        cmd.Parameters.AddWithValue("@notes", notesBx.Text);
                        cmd.Parameters.AddWithValue("@identifier", judgeMenu.Text); // Set type
                        cmd.Parameters.AddWithValue("@UID", GlobalVars.activeCode); // Set type

                        cmd.ExecuteNonQuery();
                    }

                    conn.Close();
                }

                MessageBox.Show("تمت إضافة البيانات بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 🔹 Clear form
                foreach (var tb in judgeTextBoxes)
                    tb.Text = string.Empty;
                inORoutPersonMenu.SelectedIndex = -1;
                judgeMenu.SelectedIndex = -1;
                notesBx.Text = string.Empty;    

                GlobalVars.iD = null;
            };



            int jChoice = -1;


            judgeEditBtn = CreateInsertBtn(200, 600, 150, 50, "تـعـديـل", judgeTab);
            judgeEditBtn.Click += (s, ev) =>
            {
                
                if (jChoice == -1)
                {
                    jChoice = ConfirmationForm.Show(
"هل تريد تعديل العقوبات خاصة أفراد قوة الوحدة؟",
"قوة الوحدة",
"قوة وحدة اخري", 150
);
                    if (jChoice == 1)
                    {
                        new search("").ShowDialog();
                        jChoice = -1;
                        if (!string.IsNullOrWhiteSpace(GlobalVars.personID))
                        {
                            currentPersonId = int.Parse(GlobalVars.personID);
                            new search("judge").ShowDialog();
                            if (!string.IsNullOrWhiteSpace(GlobalVars.selectedNum))
                            {
                                judgeTextBoxes[0].Text = GlobalVars.selectedJName;

                                judgeTextBoxes[1].Text = GlobalVars.selectedJReason;
                                judgeTextBoxes[2].Text = GlobalVars.selectedJComm;
                                judgeTextBoxes[3].Text = GlobalVars.selectedJPeriod;

                                judgeTextBoxes[4].Text = GlobalVars.fromYear;
                                judgeTextBoxes[5].Text = GlobalVars.fromMonth;
                                judgeTextBoxes[6].Text = GlobalVars.fromDay;

                                judgeTextBoxes[7].Text = GlobalVars.toYear;
                                judgeTextBoxes[8].Text = GlobalVars.toMonth;
                                judgeTextBoxes[9].Text = GlobalVars.toDay;

                                judgeTextBoxes[9].Text = GlobalVars.toDay;

                                notesBx.Text = GlobalVars.selectedJNotes;


                                if (GlobalVars.selectedJIdent == "حبس")
                                {
                                    judgeMenu.SelectedIndex = 0;
                                }
                                else if (GlobalVars.selectedJIdent == "حجز")
                                {
                                    judgeMenu.SelectedIndex = 1;
                                }


                                inORoutPersonMenu.SelectedIndex = 0;

                                ConfirmationForm.Show("تم تحميل البيانات. الآن يمكنك التعديل ثم الضغط مرة أخرى على \"تعديل\" لحفظ التغييرات.", type: ConfirmationForm.MessageType.Info);
                                jChoice = 3;
                            }
                            else
                            {
                                currentPersonId = -1;
                            }
                        }
                    }
                    else if (jChoice == 2)
                    {
                        new search("judgeOUT").ShowDialog();
                        jChoice = -1;
                        if (!string.IsNullOrWhiteSpace(GlobalVars.selectedNum))
                        {
                            judgeTextBoxes[0].Enabled = true;

                            selectedUnit.Visible = true;
                            judgeTextBoxes[10].Show();

                            judgeTextBoxes[1].Text = GlobalVars.selectedJReason;
                            judgeTextBoxes[2].Text = GlobalVars.selectedJComm;
                            judgeTextBoxes[3].Text = GlobalVars.selectedJPeriod;
                            judgeTextBoxes[4].Text = GlobalVars.fromYear;
                            judgeTextBoxes[5].Text = GlobalVars.fromMonth;
                            judgeTextBoxes[6].Text = GlobalVars.fromDay;
                            judgeTextBoxes[7].Text = GlobalVars.toYear;
                            judgeTextBoxes[8].Text = GlobalVars.toMonth;
                            judgeTextBoxes[9].Text = GlobalVars.toDay;
                            notesBx.Text = GlobalVars.selectedJNotes;
                            judgeMenu.Text = GlobalVars.selectedJIdent;
                            judgeTextBoxes[0].Text = GlobalVars.selectedJName;
                            judgeTextBoxes[10].Text = GlobalVars.selectedJXunit;
                            inORoutPersonMenu.SelectedIndex = 1;
                            ConfirmationForm.Show("تم تحميل البيانات. الآن يمكنك التعديل ثم الضغط مرة أخرى على \"تعديل\" لحفظ التغييرات.", type: ConfirmationForm.MessageType.Info);

                            jChoice = 3;
                        }
                        else
                        {
                            GlobalVars.selectedJXunit = null;
                        }
                    }
                    

                }
                else if (jChoice == 3)
                {
                    using (var conn = DbConnection.GetConnection())
                    {
                        conn.Open();

                        string updateSql = @"
UPDATE judgement
SET
    JudgementReason = @jReason,
    JudgementPeriod = @jPeriod,
    FromDate = @fromDate,
    ToDate = @toDate,
    JudgementCommander = @jComma,
    notes = @jNotes,
    Identifier = @ident,
    FullName = @fullname,
    ExternalUnit = @exunit
WHERE JudgementID = @JudgementID";

                        using (var cmd = new MySqlCommand(updateSql, conn))
                        {

                            DateTime? fromDate = null;
                            if (!string.IsNullOrWhiteSpace(judgeTextBoxes[4].Text) &&
                                !string.IsNullOrWhiteSpace(judgeTextBoxes[5].Text) &&
                                !string.IsNullOrWhiteSpace(judgeTextBoxes[6].Text))
                            {
                                fromDate = new DateTime(
                                    int.Parse(judgeTextBoxes[4].Text),
                                    int.Parse(judgeTextBoxes[5].Text),
                                    int.Parse(judgeTextBoxes[6].Text)
                                );
                            }

                            DateTime? toDate = null;
                            if (!string.IsNullOrWhiteSpace(judgeTextBoxes[7].Text) &&
                                !string.IsNullOrWhiteSpace(judgeTextBoxes[8].Text) &&
                                !string.IsNullOrWhiteSpace(judgeTextBoxes[9].Text))
                            {
                                toDate = new DateTime(
                                    int.Parse(judgeTextBoxes[7].Text),
                                    int.Parse(judgeTextBoxes[8].Text),
                                    int.Parse(judgeTextBoxes[9].Text)
                                );
                            }

                            cmd.Parameters.AddWithValue("@jReason", judgeTextBoxes[1].Text);
                            cmd.Parameters.AddWithValue("@jPeriod", judgeTextBoxes[3].Text);
                            cmd.Parameters.AddWithValue("@fromDate", fromDate.HasValue ? (object)fromDate.Value : DBNull.Value);
                            cmd.Parameters.AddWithValue("@toDate", toDate.HasValue ? (object)toDate.Value : DBNull.Value);
                            cmd.Parameters.AddWithValue("@jComma", judgeTextBoxes[2].Text);
                            cmd.Parameters.AddWithValue("@jNotes", notesBx.Text);
                            cmd.Parameters.AddWithValue("@ident", judgeMenu.Text);
                            cmd.Parameters.AddWithValue("@fullname", judgeTextBoxes[0].Text);
                            cmd.Parameters.AddWithValue("@exunit", string.IsNullOrEmpty(judgeTextBoxes[10].Text) ? DBNull.Value : judgeTextBoxes[10].Text);

                            cmd.Parameters.AddWithValue("@JudgementID", GlobalVars.selectedNum);

                            cmd.ExecuteNonQuery();

                            MessageBox.Show("تم تحديث بيانات الاختبار بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Reset for next operation
                            currentPersonId = -1;
                            GlobalVars.selectedNum = null;
                            GlobalVars.personID = null;
                            GlobalVars.iD = null;
                            GlobalVars.name = null;
                            GlobalVars.fromYear = null;
                            GlobalVars.fromMonth = null;
                            GlobalVars.fromDay = null;
                            GlobalVars.toYear = null;
                            GlobalVars.toMonth = null;
                            GlobalVars.toDay = null;
                            GlobalVars.selectedJReason = null;
                            GlobalVars.selectedJComm = null;
                            GlobalVars.selectedJPeriod = null;
                            GlobalVars.selectedJNotes = null;
                            GlobalVars.selectedJIdent = null;

                            // Clear fit textboxes
                            for (int i = 0; i < judgeTextBoxes.Length; i++)
                                judgeTextBoxes[i].Text = string.Empty;

                            judgeMenu.SelectedIndex = -1;
                            inORoutPersonMenu.SelectedIndex = -1;

                            judgeTextBoxes[0].Enabled = false;

                            selectedUnit.Visible = false;
                            judgeTextBoxes[10].Hide();

                            notesBx.Text = string.Empty;

                            jChoice = -1;
                        }
                    }
                }



            };


            judgeRemoveBtn = CreateInsertBtn(25, 600, 150, 50, "حـذف", judgeTab);
            judgeRemoveBtn.Click += (s, ev) =>
            {
                int choice = ConfirmationForm.Show(
"هل تريد حـذف العقوبات خاصة افراد قوة الوحدة ؟",
"قوة الوحدة",
"قوة وحدة اخري",150
);
                if (choice == 1)
                {
                    new search("").ShowDialog();
                    if (!string.IsNullOrEmpty(GlobalVars.personID))
                    {
                        new search("judgeRemoval").ShowDialog();
                    }
                }
                else if (choice == 2)
                {
                    new search("judgeOUTRemoval").ShowDialog();
                }
            };

        }

        private void MergeJudgesIntoJudgement_Safe()
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        // 1) Check whether 'Identifier' column exists in Judgement
                        string checkColSql = @"
SELECT COUNT(*) 
FROM information_schema.COLUMNS
WHERE TABLE_SCHEMA = DATABASE()
  AND TABLE_NAME = 'Judgement'
  AND COLUMN_NAME = 'Identifier';";

                        using (var cmd = new MySqlCommand(checkColSql, conn, tx))
                        {
                            int colCount = Convert.ToInt32(cmd.ExecuteScalar());
                            if (colCount == 0)
                            {
                                // Add column (no IF NOT EXISTS to keep compatibility)
                                string addColSql = "ALTER TABLE Judgement ADD COLUMN Identifier VARCHAR(20) NULL;";
                                using (var addCmd = new MySqlCommand(addColSql, conn, tx))
                                {
                                    addCmd.ExecuteNonQuery();
                                }
                            }
                        }

                        // 2) Merge rows from judges to judgement, avoid duplicates (same PersonID, FromDate, ToDate, JudgementReason, Identifier='حجز')
                        // Use parameterized insert to be safe (although no external params here).
                        string mergeSql = @"
INSERT INTO Judgement
    (PersonID, JudgementReason, JudgementPeriod, FromDate, ToDate, JudgementCommander, Identifier)
SELECT
    j.PersonID,
    j.JudgeReason,
    j.JudgePeriod,
    j.FromDate,
    j.ToDate,
    j.JudgeCommander,
    'حجز'
FROM judges j
WHERE NOT EXISTS (
    SELECT 1 FROM Judgement jj
    WHERE jj.PersonID = j.PersonID
      AND (jj.FromDate <=> j.FromDate) -- safe NULL-aware comparison
      AND (jj.ToDate   <=> j.ToDate)
      AND jj.JudgementReason = j.JudgeReason
      AND jj.Identifier = 'حجز'
);";

                        using (var cmdMerge = new MySqlCommand(mergeSql, conn, tx))
                        {
                            int inserted = cmdMerge.ExecuteNonQuery();
                            // commit if all good
                            tx.Commit();
                            //MessageBox.Show($"Merge finished. {inserted} row(s) inserted from 'judges' into 'judgement' with Identifier='حجز'.",
                            //                "Merge Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        try { tx.Rollback(); } catch { /* ignore rollback errors */ }
                        //MessageBox.Show("Error during merge: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                conn.Close();
            }
        }

        private void UpdateInitialIdentifiers()
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                string updateQuery = @"
        UPDATE judgement 
        SET Identifier = 'حبس' 
        WHERE JudgementID IN (26, 27, 33)
          AND (Identifier IS NULL OR Identifier <> 'حبس');";

                using (var cmd = new MySqlCommand(updateQuery, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }


        private Button CreateInsertBtn(int xLoc, int yLoc, int xSize, int ySize, string txt, TabPage pg)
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
                FlatAppearance = { BorderSize = 0 ,BorderColor = Color.White},
                // Assuming you have an image named addPerson in your resources
            };




            pg.Controls.Add(btn);
            return btn;
        }

        private void CreateInfoLabels(int xLoc, int yLoc, string txt, TabPage pg, int xSize,int fntsize = -1,int lblsize = -1)
        {
            Label infoLbls = new Label
            {
                Location = new Point(xLoc, yLoc),
                Size = new Size(xSize, lblsize == -1 ? 30 : lblsize), 
                Text = $"{txt}",
                Font = new Font("segoe ui", fntsize == -1 ? 12 : fntsize, FontStyle.Bold),
                ForeColor = Color.Black,
                RightToLeft = RightToLeft.Yes,

            };


            pg.Controls.Add(infoLbls);


        }

        private TextBox CreateInfoBxs(int xLoc, int yLoc, int xSize, TabPage pg)
        {
           
            TextBox txtBx = new TextBox
            {
                Location = new Point(xLoc, yLoc),
                Size = new Size(xSize, 40),
                Font = new Font("Segoe UI", 12),
                RightToLeft = RightToLeft.Yes,
                BorderStyle = BorderStyle.Fixed3D,
            };



            pg.Controls.Add(txtBx);
            return txtBx;

        }

        private TextBox CreateSearchBox(int xLoc, int xSize, int length, string hint)
        {
            TextBox pVtxt = new TextBox
            {
                Location = new Point(xLoc, 90),
                Size = new Size(xSize, 40),
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.Black,
                BackColor = Color.White,
                RightToLeft = RightToLeft.Yes,
                PlaceholderText = $"{hint}",
                BorderStyle = BorderStyle.Fixed3D,
                MaxLength = length,

            };



            piTab.Controls.Add(pVtxt);
            return pVtxt;
        }

      

        private void CreateInfoCustomLabels(int xLoc, int yLoc, string txt, TabPage pg, int fntSize, FontStyle fntStyle)
        {
            Label infoCustomLbls = new Label
            {
                Location = new Point(xLoc, yLoc),
                Size = new Size(300, 30),
                Text = $"{txt}",
                Font = new Font("segoe ui", fntSize, fntStyle),
                ForeColor = Color.Black,
                RightToLeft = RightToLeft.Yes,

            };


            pg.Controls.Add(infoCustomLbls);

        }

        private ComboBox CreateSearchMenu(int xLoc,int yLoc,int width, TabPage pg)
        {
            ComboBox combox = new ComboBox
            {
                Name = "rankMenu",
                Location = new Point(xLoc, yLoc),
                Width = width, 
                DropDownStyle = ComboBoxStyle.DropDownList,
                RightToLeft = RightToLeft.Yes,
                Font = new Font("Segoe UI", 10),

            };

            pg.Controls.Add(combox);
            return combox;
        }


        private int GetIdByName(string table, string idColumn, string nameColumn, string selectedName)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                string query = $"SELECT {idColumn} FROM {table} WHERE {nameColumn} = @name LIMIT 1";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@name", selectedName);
                    object result = cmd.ExecuteScalar();

                    if (result != null)
                        return Convert.ToInt32(result);
                    else
                        throw new Exception($"{selectedName} not found in {table}!");
                }
            }
        }


        private string BuildDate(string year, string month, string day)
        {
            // Trim whitespace
            year = year.Trim();
            month = month.Trim();
            day = day.Trim();

            // If any field missing, return NULL-compatible string
            if (string.IsNullOrEmpty(year) || string.IsNullOrEmpty(month) || string.IsNullOrEmpty(day))
            {
                return null;  // caller can handle DBNull.Value
            }

            // Build the formatted date string
            return $"{year}-{month.PadLeft(2, '0')}-{day.PadLeft(2, '0')}";
        }


        private string CalcPercent(string value, string testType)
        {
            if (string.IsNullOrWhiteSpace(value))
                return "0%";

            if (!int.TryParse(value, out int score))
                return "0%";

            double percent = 0;

            switch (testType.ToLower())
            {
                case "push":
                    percent = (score / 47.0) * 100;
                    break;

                case "sit":
                    percent = (score / 70.0) * 100;
                    break;

                case "run":
                    percent = (score / 41.0) * 100;
                    break;

                case "pull":
                    percent = (score / 15.0) * 100;
                    break;
            }

            if (percent > 100) percent = 100;
            if (percent < 0) percent = 0;

            // ⬇️ هنا من غير أرقام بعد العلامة العشرية
            return $"{Math.Round(percent, 0)}%";
        }



        private string CalcTotalPercent(string[] values)
        {
            if (values == null || values.Length < 4)
                return "0%";

            double push = double.Parse(CalcPercent(values[0], "push").TrimEnd('%'));
            double sit = double.Parse(CalcPercent(values[1], "sit").TrimEnd('%'));
            double run = double.Parse(CalcPercent(values[2], "run").TrimEnd('%'));
            double pull = double.Parse(CalcPercent(values[3], "pull").TrimEnd('%'));

            double total = (push + sit + run + pull) / 4.0;

            // ⬇️ أقرب رقم صحيح
            return $"{Math.Round(total, 0)}%";
        }

        private Button CreateAdvancedSearchBtn(int xLoc, int yLoc, string txt, int width, TabPage pg)
        {
            Button SearchBtn = new Button
            {
                Location = new Point(xLoc, yLoc),
                AutoSize = true,
                Width = width,
                Text = $"{txt}",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Standard,
                //BackgroundImage = AppIconsHelper.searchIco,
                //BackgroundImageLayout = ImageLayout.Center,
            };
            pg.Controls.Add(SearchBtn);
            return SearchBtn;

        }

        private void OpenSelectionForm(TextBox targetTextBox)
        {
            search searchForm = new search();
            searchForm.Tag = targetTextBox; // pass the TextBox directly
            searchForm.ShowDialog();
        }


        // Allow only digits
        private void DigitsOnly_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // Allow only Arabic letters + dash + whitespace
        private void ArabicWithDash_KeyPress(object sender, KeyPressEventArgs e)
        {
            char c = e.KeyChar;

            if (char.IsControl(c) || char.IsWhiteSpace(c))
                return;

            if (c == '-' || c == '/' ) // allow dash
                return;

            // Arabic letters ranges
            if (!((c >= '\u0600' && c <= '\u06FF') ||
                  (c >= '\u0750' && c <= '\u077F') ||
                  (c >= '\u08A0' && c <= '\u08FF')))
            {
                e.Handled = true;
            }
        }

        private void ArabicWithNums_KeyPress(object sender, KeyPressEventArgs e)
        {
            char c = e.KeyChar;

            if (char.IsControl(c) || char.IsWhiteSpace(c))
                return;

            if (c == '-' || c == '/') // allow dash or slash
                return;

            if (char.IsDigit(c)) // ✅ allow numbers
            {
                // تحويل الأرقام الإنجليزية لأرقام عربية
                e.KeyChar = (char)('\u0660' + (c - '0'));
                return;
            }

            // Arabic letters ranges
            if (!((c >= '\u0600' && c <= '\u06FF') ||
                  (c >= '\u0750' && c <= '\u077F') ||
                  (c >= '\u08A0' && c <= '\u08FF')))
            {
                e.Handled = true;
            }
        }



        // Allow only Arabic letters (no dash)
        private void ArabicOnly_KeyPress(object sender, KeyPressEventArgs e)
        {
            char c = e.KeyChar;

            if (char.IsControl(c) || char.IsWhiteSpace(c))
                return;

            if (!((c >= '\u0600' && c <= '\u06FF') ||
                  (c >= '\u0750' && c <= '\u077F') ||
                  (c >= '\u08A0' && c <= '\u08FF')))
            {
                e.Handled = true;
            }
        }

        public Button CreateModernButton(Panel pnel,string text, int width, int height, Point location, Color normalColor, Color hoverColor, Color pressedColor, EventHandler onClick)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Size = new Size(width, height);
            btn.Location = location;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;

            Color currentColor = normalColor;

            // Mouse effects
            btn.MouseEnter += (s, e) => { currentColor = hoverColor; btn.Invalidate(); };
            btn.MouseLeave += (s, e) => { currentColor = normalColor; btn.Invalidate(); };
            btn.MouseDown += (s, e) => { currentColor = pressedColor; btn.Invalidate(); };
            btn.MouseUp += (s, e) => { currentColor = hoverColor; btn.Invalidate(); };

            if (onClick != null)
                btn.Click += onClick;

            // Custom painting
            btn.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                // Draw rounded rectangle background
                int radius = 20; // softness
                Rectangle rect = new Rectangle(0, 0, btn.Width, btn.Height);
                GraphicsPath path = new GraphicsPath();
                path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
                path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
                path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
                path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);
                path.CloseAllFigures();

                using (SolidBrush brush = new SolidBrush(currentColor))
                {
                    e.Graphics.FillPath(brush, path);
                }

                // Draw text centered
                TextRenderer.DrawText(e.Graphics, btn.Text, btn.Font, rect, btn.ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };

            pnel.Controls.Add(btn);

            return btn;
        }

        private ComboBox CreateSearchMenu(int xLoc, int yLoc, int width, Panel pnl)
        {
            ComboBox combox = new ComboBox
            {
                Name = "rankMenu",
                Location = new Point(xLoc, yLoc),
                Width = width,
                DropDownStyle = ComboBoxStyle.DropDownList,
                RightToLeft = RightToLeft.Yes,
                Font = new Font("Segoe UI", 12),

            };

            pnl.Controls.Add(combox);
            return combox;
        }

        private void SetupDayTextBox(TextBox tb)
        {
            tb.KeyPress += (sender, e) =>
            {
                // السماح بالـControl keys (Backspace, Delete, Arrow keys)
                if (char.IsControl(e.KeyChar))
                    return;

                // منع أي حاجة مش رقم
                if (!char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                    return;
                }

                // النص الحالي
                string currentText = tb.Text;

                // رقم جديد لو اتحط من الكيبورد
                string newText = currentText.Insert(tb.SelectionStart, e.KeyChar.ToString());

                if (int.TryParse(newText, out int value))
                {
                    if (value < 1 || value > 31)
                    {
                        e.Handled = true; // منع الرقم لو خارج 1-31
                    }
                }
                else
                {
                    e.Handled = true;
                }
            };
        }
        // طريقة عامة لتقييد TextBox بين min و max
        private void SetupRangeTextBox(TextBox tb, int min, int max)
        {
            tb.KeyPress += (sender, e) =>
            {
                // السماح بالـControl keys
                if (char.IsControl(e.KeyChar))
                    return;

                // منع أي حاجة مش رقم
                if (!char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                    return;
                }

                // النص الجديد لو اتكتب
                string currentText = tb.Text;
                string newText = currentText.Insert(tb.SelectionStart, e.KeyChar.ToString());

                if (int.TryParse(newText, out int value))
                {
                    if (value < min || value > max)
                    {
                        e.Handled = true; // منع الرقم لو خارج المدى
                    }
                }
                else
                {
                    e.Handled = true;
                }
            };
        }

        //private void EntriesForm_FormClosing(object sender, FormClosingEventArgs e)
        //{
        //    // 🔹 نستخدم التاريخ اليدوي من الـ DBconn
        //    DateTime currentDate = GlobalVars.manualDate;

        //    // 🔹 استدعاء الدالة لتحديث حالة الأشخاص
        //    UpdateExistenceStatus(currentDate);
        //}

        private void UpdateExistenceStatus(DateTime currentDate)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                // 🔹 1. تحويل الأشخاص اللي انتهت إجازاتهم/مهامهم لـ "موجود" وتفريغ goneWhere و goneDate
                string updateToExist = @"
UPDATE Person p
LEFT JOIN Breaks b ON p.PersonID = b.PersonID
LEFT JOIN Missions m ON p.PersonID = m.PersonID
SET p.ExistOrNotExist = 'موجود',
    p.goneWhere = NULL,
    p.goneDate = NULL
WHERE p.ExistOrNotExist = 'خارج'
  AND (
        (b.DateTo IS NOT NULL AND b.DateTo <= @currentDate)
        OR (m.DateTo IS NOT NULL AND m.DateTo <= @currentDate)
      );";

                using (var cmd = new MySqlCommand(updateToExist, conn))
                {
                    cmd.Parameters.AddWithValue("@currentDate", currentDate);
                    cmd.ExecuteNonQuery();
                }

                // 🔹 2. تحويل الأشخاص اللي في إجازة/مأمورية حالياً لـ "خارج" وتحديث goneWhere و goneDate
                string updateToOutside = @"
UPDATE Person p
LEFT JOIN Breaks b ON p.PersonID = b.PersonID
LEFT JOIN Missions m ON p.PersonID = m.PersonID
SET p.ExistOrNotExist = 'خارج',
    p.goneWhere = CASE 
                    WHEN b.DateFrom <= @currentDate AND b.DateTo >= @currentDate THEN b.VacationType
                    WHEN m.DateFrom <= @currentDate AND m.DateTo >= @currentDate THEN m.MissionType
                    ELSE p.goneWhere
                  END,
    p.goneDate = CASE 
                    WHEN b.DateFrom <= @currentDate AND b.DateTo >= @currentDate THEN b.DateTo
                    WHEN m.DateFrom <= @currentDate AND m.DateTo >= @currentDate THEN m.DateTo
                    ELSE p.goneDate
                 END
WHERE p.ExistOrNotExist = 'موجود'
  AND (
        (b.DateFrom <= @currentDate AND b.DateTo >= @currentDate)
        OR (m.DateFrom <= @currentDate AND m.DateTo >= @currentDate)
      );";

                using (var cmd = new MySqlCommand(updateToOutside, conn))
                {
                    cmd.Parameters.AddWithValue("@currentDate", currentDate);
                    cmd.ExecuteNonQuery();
                }
            }

            Console.WriteLine($"Existence status synced using {currentDate:yyyy-MM-dd}");
        }

        public void AlterPlaceOfBirthColumnIfNeeded()
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                // 🔹 1. تحقق من حجم العمود الحالي
                string checkSql = @"
SELECT CHARACTER_MAXIMUM_LENGTH 
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA = DATABASE()
AND TABLE_NAME = 'person'
AND COLUMN_NAME = 'PlaceOfBirth';";

                int currentLength = 0;
                using (var checkCmd = new MySqlCommand(checkSql, conn))
                {
                    object result = checkCmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        currentLength = Convert.ToInt32(result);
                    }
                }

                // 🔹 2. إذا كان أصغر من 250 نعدله
                if (currentLength < 250)
                {
                    string alterSql = "ALTER TABLE person MODIFY COLUMN PlaceOfBirth VARCHAR(250);";
                    using (var alterCmd = new MySqlCommand(alterSql, conn))
                    {
                        alterCmd.ExecuteNonQuery();
                    }
                    //MessageBox.Show("تم تعديل العمود PlaceOfBirth إلى VARCHAR(250).", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    //MessageBox.Show("العمود PlaceOfBirth أصلاً حجمه مناسب، لا حاجة للتعديل.", "معلومات", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                conn.Close();
            }
        }


        private void ExecuteOtherRanksOnce()
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string[] ranks =
                {
            // الضباط العاملة أح
            "نقيب أح",
            "رائد أح",
            "مقدم أح",
            "عقيد أح",
            "عميد أح",
            "لواء أح",

            // الضباط الفنية
            "ملازم فني",
            "نقيب فني",
            "رائد فني",
            "مقدم فني",
            "عقيد فني",
            "عميد فني",
            "لواء فني",

            // الضباط الاحتياط
            "ملازم إحتياط",
            "ملازم أول إحتياط",

            // الضباط الشرف
            "ملازم شرف",
            "ملازم أول شرف",
            "نقيب شرف",
            "رائد شرف"
        };

                foreach (var rank in ranks)
                {
                    // Step 1: Check if this rank already exists
                    string checkQuery = "SELECT COUNT(*) FROM militaryrank WHERE RankName = @rankName";
                    using (var checkCmd = new MySqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@rankName", rank);
                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                        // Step 2: Insert only if not exists
                        if (count == 0)
                        {
                            string insertQuery = "INSERT INTO militaryrank (RankName) VALUES (@rankName)";
                            using (var insertCmd = new MySqlCommand(insertQuery, conn))
                            {
                                insertCmd.Parameters.AddWithValue("@rankName", rank);
                                insertCmd.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }
        }

        private void AddSubUnitColumnsSafely()
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                // Check if column 'SubUnit' exists
                string checkSubUnitSql = @"
SELECT COUNT(*) 
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_SCHEMA = DATABASE() 
  AND TABLE_NAME = 'Person' 
  AND COLUMN_NAME = 'SubUnit'";

                using (var cmdCheck = new MySqlCommand(checkSubUnitSql, conn))
                {
                    int subUnitExists = Convert.ToInt32(cmdCheck.ExecuteScalar());
                    if (subUnitExists == 0)
                    {
                        string alterSql = @"ALTER TABLE Person ADD COLUMN SubUnit VARCHAR(100) NULL";
                        using (var cmdAlter = new MySqlCommand(alterSql, conn))
                        {
                            cmdAlter.ExecuteNonQuery();
                        }
                        
                    }
                    else
                    {
                        
                    }
                }

                // Check if column 'SubUnitDate' exists
                string checkSubUnitDateSql = @"
SELECT COUNT(*) 
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_SCHEMA = DATABASE() 
  AND TABLE_NAME = 'Person' 
  AND COLUMN_NAME = 'SubUnitDate'";

                using (var cmdCheckDate = new MySqlCommand(checkSubUnitDateSql, conn))
                {
                    int subUnitDateExists = Convert.ToInt32(cmdCheckDate.ExecuteScalar());
                    if (subUnitDateExists == 0)
                    {
                        string alterSql = @"ALTER TABLE Person ADD COLUMN SubUnitDate DATETIME NULL";
                        using (var cmdAlterDate = new MySqlCommand(alterSql, conn))
                        {
                            cmdAlterDate.ExecuteNonQuery();
                        }
                        
                    }
                    else
                    {
                        
                    }
                }

                conn.Close();
            }
        }

        public void AdjustMilitaryIDColumn()
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                // Check current column definition
                string checkSql = @"
SELECT DATA_TYPE, CHARACTER_MAXIMUM_LENGTH, IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'Person' AND COLUMN_NAME = 'MilitaryID'";

                using (var cmdCheck = new MySqlCommand(checkSql, conn))
                {
                    using (var reader = cmdCheck.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string dataType = reader["DATA_TYPE"].ToString();
                            long length = Convert.ToInt64(reader["CHARACTER_MAXIMUM_LENGTH"]);
                            string isNullable = reader["IS_NULLABLE"].ToString();

                            // If it's already varchar(50) and not null, do nothing
                            if (dataType == "varchar" && length == 50 && isNullable == "NO")
                                return;
                        }
                    }
                }

                // Alter column
                string alterSql = "ALTER TABLE Person MODIFY COLUMN MilitaryID VARCHAR(50) NOT NULL";
                using (var cmdAlter = new MySqlCommand(alterSql, conn))
                {
                    cmdAlter.ExecuteNonQuery();
                }

                conn.Close();
            }

            //Console.WriteLine("MilitaryID column adjusted to VARCHAR(50) NOT NULL successfully.");
        }

public static void EnsureUnitIdColumnExistsAndUpdate()
    {
        // 🔸 Add here the JudgementIDs you want to update
        List<int> judgementIdsToUpdate = new List<int> { 26, 27, 33, 49,50 }; // <== EDIT THESE IDS

        using (var conn = DbConnection.GetConnection())
        {
            conn.Open();

            // 1️⃣ Check if column already exists
            string checkColumnSql = @"
            SELECT COUNT(*) 
            FROM INFORMATION_SCHEMA.COLUMNS 
            WHERE TABLE_NAME = 'judgement' 
              AND TABLE_SCHEMA = DATABASE()
              AND COLUMN_NAME = 'UnitID'";

            using (var checkCmd = new MySqlCommand(checkColumnSql, conn))
            {
                int exists = Convert.ToInt32(checkCmd.ExecuteScalar());

                // 2️⃣ If not exists, add the column
                if (exists == 0)
                {
                    string alterSql = "ALTER TABLE judgement ADD COLUMN UnitID INT;";
                    using (var alterCmd = new MySqlCommand(alterSql, conn))
                    {
                        alterCmd.ExecuteNonQuery();
                        
                    }
                }
                else
                {
                   
                }
            }

            // 3️⃣ Update the given JudgementIDs where UnitID is NULL
            string updateSql = @"
            UPDATE judgement 
            SET UnitID = 2 
            WHERE JudgementID = @id AND (UnitID IS NULL OR UnitID = '');";

            using (var updateCmd = new MySqlCommand(updateSql, conn))
            {
                updateCmd.Parameters.Add("@id", MySqlDbType.Int32);

                foreach (int id in judgementIdsToUpdate)
                {
                    updateCmd.Parameters["@id"].Value = id;
                    int affected = updateCmd.ExecuteNonQuery();
                   
                }
            }

            conn.Close();
        }

        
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

        private void judgeTabPage_Enter(object sender, EventArgs e)
        {
            //using (var confirmForm = new ConfirmationForm("هل تريد إضافة ", "قوة الوحدة", "قوة وحدة اخري"))
            //{
            //    var dialogResult = confirmForm.ShowDialog();

            //    if (confirmForm.UserConfirmed == 1)
            //    {

            //        string[] childTables = new string[]
            //        {
            //        "absent", "breaks", "fittests", "judgement", "judges",
            //        "missions", "rewards", "shootingtests", "things"
            //        };

            //        using (var cmd = new MySqlCommand())
            //        {
            //            cmd.Connection = conn;

            //            foreach (var table in childTables)
            //            {
            //                cmd.CommandText = $"DELETE FROM {table} WHERE PersonID = @personid";
            //                cmd.Parameters.Clear();
            //                cmd.Parameters.AddWithValue("@personid", currentPersonId);
            //                cmd.ExecuteNonQuery();
            //            }


            //            cmd.CommandText = "DELETE FROM Person WHERE PersonID = @personid";
            //            cmd.Parameters.Clear();
            //            cmd.Parameters.AddWithValue("@personid", currentPersonId);
            //            cmd.ExecuteNonQuery();
            //        }

            //        MessageBox.Show("تمت إزالة الفرد نهائياً", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

            //        currentPersonId = -1;
            //        GlobalVars.iD = null;
            //        piBxs[0].Text = string.Empty;
            //    }
            //    else if (confirmForm.UserConfirmed == 2)
            //    {
            //        using (var cmd = new MySqlCommand())
            //        {
            //            cmd.Connection = conn;


            //            cmd.CommandText = "UPDATE Person SET CurrentORBench = @currOr WHERE PersonID = @personid";
            //            cmd.Parameters.Clear();
            //            cmd.Parameters.AddWithValue("@currOr", "۱۳ تعبئة");
            //            cmd.Parameters.AddWithValue("@personid", currentPersonId);
            //            cmd.ExecuteNonQuery();
            //        }

            //        MessageBox.Show("تم نقل الفرد إلى قوة الاحتياط ", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);


            //        currentPersonId = -1;
            //        GlobalVars.iD = null;
            //        piBxs[0].Text = string.Empty;
            //    }
            //    else
            //    {

            //    }
            //}
        }

        private void ExportButton_Click(object sender, EventArgs e)
        {
            string batPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "export.bat");

            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
            {
                FileName = batPath,
                UseShellExecute = false,  // مهم لتشغيل في الخلفية
                CreateNoWindow = true,    // يمنع ظهور نافذة CMD
                WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden
            });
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










