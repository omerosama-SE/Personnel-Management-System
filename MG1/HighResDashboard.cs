using Google.Protobuf;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Bcpg;
using PMapp.Properties;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Policy;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks; 
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Xml.Linq;
using static Google.Protobuf.Reflection.GeneratedCodeInfo.Types;
using static Org.BouncyCastle.Asn1.Cmp.Challenge;
using static PMapp.LoginForm;


namespace PMapp
{
    public partial class HighResDashboard : Form
    {

        Panel homePanel = new Panel();
        Panel peoplePanel;
        Panel prisonPanel;
        Panel mentalPanel;
        Panel absentPnl;
        Panel fitnessPnl;

        //Panel profilePanel = new Panel();

        TextBox militaryIdBx;
        TextBox nameBx;

        TextBox idBx;
        TextBox nmeBx;

        TextBox dayBx;
        TextBox monthBx;
        TextBox yearBx;

        Button dateSBtn;
        Button unitSBtn;

        Button advancedSearchBtn;
        Button ssnSearchBtn;
        Button nameSearchBtn;

        Button unitSMBtn;

        Button prisonSearchBtn;

        Button resetAdvancedSearchBtn;

        Button unitAbsBtn;

        Button prisonSearchReset;

        Button absentSearchReset;

        Button mentalSearchReset;

        TextBox nameSMBx;

        TextBox nameforAbsBx;

        TextBox nameforPrisonBx;

        RadioButton availableBtn;
        RadioButton unAvailableBtn;

        ListView peopleLv;
        DataGridView dgv;
        DataGridViewImageColumn imgCol;

        DataGridView fitDGV;
        DataGridViewImageColumn imgColFit;

        DataGridView shootDGV;
        DataGridViewImageColumn imgColShoot;

        DataGridView mentDGV;
        DataGridViewImageColumn imgColMent;

        DataGridView prisonDGV;
        DataGridViewImageColumn imgColPris;

        DataGridView absentDGV;
        DataGridViewImageColumn imgColAbs;

        DataGridView breakDGV;
        DataGridViewImageColumn imgColBreak;

        ComboBox rankMenu;
        ComboBox unitMenu;
        ComboBox existMenu;

        ComboBox unitForAbsent;

        ComboBox unitM;
        ComboBox unitForMental;

        ComboBox unitForPrison;

        ComboBox activePersonsMenu;

        string? rankSelected;
        string? unitSelected;
        string? existSelected;

        TabPage personalInfoTab;
        TabPage familyInfoTab;
        TabPage BrothersInfoTab;
        TabPage PenaltiesGrantsTab;
        TabPage BreaksTab;
        TabPage prisonTab;

        DataGridView penaltiesDGV;
        DataGridView grantsDGV;

        DataGridView breaksDGV;
        DataGridView brothersDGV;

        


        //homepnl items
        Panel p1Container = new Panel();
        Panel p2Container = new Panel();
        Panel p3Container = new Panel();


        bool isItem1Clicked = true;
        bool isItem2Clicked = false;
        bool isItem3Clicked = false;
        bool isItem4Clicked = false;
        bool isItem5Clicked = false;
        bool isItem6Clicked = false;

        int activeItem = 1; // 1 for first item, 2 for second item, etc.
        /*private UnitTotals _totals;*/
        //private GlobalVars _counters;
        public HighResDashboard()
        {
            InitializeComponent();
            //_totals = totals;
            //_counters = counters;
            this.Load += HighResDashboard_Load!;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;  // Set the form border style to fixed single cannot be resized
            this.MaximizeBox = false; // Disable maximize button in the title bar
            this.Text = GlobalVars.activeUnitName;
            this.Icon = AppIconsHelper.appIco;


            // date logic
            DateTime currentDate = GlobalVars.manualDate;
            UpdateExistenceStatus(currentDate);
            //try
            //{
            //    // Try to get the system date first
            //    currentDate = DateTime.Now;

            //    // Optional sanity check if the system clock is invalid (e.g., 1/1/1970 or earlier than recruitment start)
            //    if (currentDate.Year < 2025)
            //        throw new Exception("System clock invalid");
            //}
            //catch
            //{
            //    // If system date fails or is invalid, fallback to user input date
            //    currentDate = GlobalVars.manualDate;
            //}

            // Call your update method and pass whichever date we decided on




            






            //
        }

        private void HighResDashboard_Load(object sender, EventArgs e)
        {
            
            peoplePanel = new Panel();
            prisonPanel = new Panel();
            mentalPanel = new Panel();
            absentPnl = new Panel();
            fitnessPnl = new Panel();

            CreateHorizontalDrawer();
            CreateDrawerShadow();



        }


        private void CreateHorizontalDrawer()
        {
            //drawer panel
            Panel pnl2 = new Panel
            {
                Location = new Point(7, 7),
                Size = new Size(this.Width - 30, 100),
                BackColor = Color.Transparent,
            };
            this.Controls.Add(pnl2);


            // 1st item
            PictureBox pctre1 = new PictureBox
            {
                Location = new Point(pnl2.Width - 70, 25),//variable
                Size = new Size(40, 40),
                //Image = appIcons["homeSB"],//variable
                Image = AppIconsHelper.homeIcoSBlue,
                SizeMode = PictureBoxSizeMode.StretchImage
            };
            Label pctreLbl1 = new Label
            {
                Location = new Point(pctre1.Location.X - 115, pctre1.Location.Y + 5),//variable
                AutoSize = true,
                Text = "الرئيسيـة",//variable
                Font = new Font("segoe ui", 20, FontStyle.Regular),
                ForeColor = Color.Black,
                TextAlign = ContentAlignment.MiddleCenter
            };
            Panel line1 = new Panel
            {
                Location = new Point(pctre1.Location.X - 107, 97),//variable
                Width = pctre1.Width + pctreLbl1.Width + 10,//variable
                Height = 5,
                BackColor = Color.Black,
                Visible = false
            };

            pnl2.Controls.Add(pctre1);
            pnl2.Controls.Add(pctreLbl1);
            pnl2.Controls.Add(line1);

            Panel menuPanel1 = new Panel
            {
                Location = new Point(1700, 20),
                Size = new Size(pctre1.Width + pctreLbl1.Width + 20, 75),
                BackColor = Color.Transparent
                //BorderStyle = BorderStyle.FixedSingle,

            };

            pnl2.Controls.Add(menuPanel1);


            // 2nd item
            PictureBox pctre2 = new PictureBox
            {
                Location = new Point(pnl2.Width - 280, 25),//variable
                Size = new Size(50, 50),
                Image = AppIconsHelper.peopleIcoBlack,
                SizeMode = PictureBoxSizeMode.StretchImage
            };
            Label pctreLbl2 = new Label
            {
                Location = new Point(pctre2.Location.X - 95, pctre2.Location.Y + 5),//variable
                AutoSize = true,
                Text = "الأفـراد",//variable
                Font = new Font("segoe ui", 20, FontStyle.Regular),
                ForeColor = Color.Black,
                TextAlign = ContentAlignment.MiddleCenter
            };
            Panel line2 = new Panel
            {
                Location = new Point(pctre2.Location.X - 93, 97),//variable
                Width = pctre2.Width + pctreLbl2.Width,//variable
                Height = 5,
                BackColor = Color.Black,
                Visible = false

            };

            pnl2.Controls.Add(pctre2);
            pnl2.Controls.Add(pctreLbl2);
            pnl2.Controls.Add(line2);

            Panel menuPanel2 = new Panel
            {
                Location = new Point(1510, 20),
                Size = new Size(pctre2.Width + pctreLbl2.Width + 20, 75),
                BackColor = Color.Transparent,
                //BorderStyle = BorderStyle.FixedSingle,

            };

            pnl2.Controls.Add(menuPanel2);

            // 3rd item
            PictureBox pctre3 = new PictureBox
            {
                Location = new Point(pnl2.Width - 455, 25),//variable
                Size = new Size(45, 45),
                Image = AppIconsHelper.prisonIcoBlack,
                SizeMode = PictureBoxSizeMode.StretchImage
            };
            Label pctreLbl3 = new Label
            {
                Location = new Point(pctre1.Location.X - 490, pctre3.Location.Y + 5),//variable
                AutoSize = true,
                Text = "السـجـن",//variable
                Font = new Font("segoe ui", 20, FontStyle.Regular),
                ForeColor = Color.Black,
                TextAlign = ContentAlignment.MiddleCenter
            };
            Panel line3 = new Panel
            {
                Location = new Point(pctre1.Location.X - 485, 97),//variable
                Width = pctre3.Width + pctreLbl3.Width,//variable
                Height = 5,
                BackColor = Color.Black,
                Visible = isItem3Clicked ? true : false

            };

            pnl2.Controls.Add(pctre3);
            pnl2.Controls.Add(pctreLbl3);
            pnl2.Controls.Add(line3);

            Panel menuPanel3 = new Panel
            {
                Location = new Point(1320, 20),
                Size = new Size(pctre2.Width + pctreLbl2.Width + 30, 75),
                BackColor = Color.Transparent,
                //BorderStyle = BorderStyle.FixedSingle,

            };

            pnl2.Controls.Add(menuPanel3);

            // 4th item
            PictureBox pctre4 = new PictureBox
            {
                Location = new Point(pnl2.Width - 635, 25),//variable
                Size = new Size(45, 45),
                Image = AppIconsHelper.mentalIcoBlack,
                SizeMode = PictureBoxSizeMode.StretchImage
            };
            Label pctreLbl4 = new Label
            {
                Location = new Point(pctre1.Location.X - 770, pctre1.Location.Y + 5),//variable
                AutoSize = true,
                Text = "الحـالات النفـسيـة",//variable
                Font = new Font("segoe ui", 20, FontStyle.Regular),
                ForeColor = Color.Black,
                TextAlign = ContentAlignment.MiddleCenter
            };
            Panel line4 = new Panel
            {
                Location = new Point(pctre1.Location.X - 763, 97),//variable
                Width = pctre4.Width + pctreLbl4.Width + 93,//variable
                Height = 5,
                BackColor = Color.Black,
                Visible = isItem4Clicked ? true : false

            };

            pnl2.Controls.Add(pctre4);
            pnl2.Controls.Add(pctreLbl4);
            pnl2.Controls.Add(line4);

            Panel menuPanel4 = new Panel
            {
                Location = new Point(1040, 20),
                Size = new Size(pctre4.Width + pctreLbl4.Width + 20, 75),
                BackColor = Color.Transparent,
                //BorderStyle = BorderStyle.FixedSingle,

            };

            pnl2.Controls.Add(menuPanel4);


            // 5th item
            PictureBox pctre5 = new PictureBox
            {
                Location = new Point(pnl2.Width - 920, 17),//variable
                Size = new Size(50, 50),
                Image = AppIconsHelper.absentIcoBlack,
                SizeMode = PictureBoxSizeMode.StretchImage
            };
            Label pctreLbl5 = new Label
            {
                Location = new Point(pctre1.Location.X - 955, pctre1.Location.Y + 5),//variable
                AutoSize = true,
                Text = "الغـيـاب",//variable
                Font = new Font("segoe ui", 20, FontStyle.Regular),
                ForeColor = Color.Black,
                TextAlign = ContentAlignment.MiddleCenter
            };
            Panel line5 = new Panel
            {
                Location = new Point(873, 97),//variable
                Width = pctre5.Width + pctreLbl5.Width + 10,//variable
                Height = 5,
                BackColor = Color.Black,
                Visible = false
            };

            pnl2.Controls.Add(pctre5);
            pnl2.Controls.Add(pctreLbl5);
            pnl2.Controls.Add(line5);

            Panel menuPanel5 = new Panel
            {
                Location = new Point(860, 20),
                Size = new Size(170, 75),
                BackColor = Color.Transparent,
                //BorderStyle = BorderStyle.FixedSingle,

            };

            pnl2.Controls.Add(menuPanel5);

            // 6th item
            //PictureBox pctre6 = new PictureBox
            //{
            //    Location = new Point(790, 25),//variable
            //    Size = new Size(45, 45),
            //    Image = Resources.running,//variable
            //    SizeMode = PictureBoxSizeMode.StretchImage
            //};
            //Label pctreLbl6 = new Label
            //{
            //    Location = new Point(530, pctre1.Location.Y + 5),//variable
            //    AutoSize = true,
            //    Text = "نتائـج اختبـارات اللياقـة",//variable
            //    Font = new Font("segoe ui", 20, FontStyle.Regular),
            //    ForeColor = Color.Black,
            //    TextAlign = ContentAlignment.MiddleCenter
            //};
            //Panel line6 = new Panel
            //{
            //    Location = new Point(534, 97),//variable
            //    Width = 305,//variable
            //    Height = 5,
            //    BackColor = Color.Black,
            //    Visible = false
            //};

            ////pnl2.Controls.Add(pctre6);
            ////pnl2.Controls.Add(pctreLbl6);
            ////pnl2.Controls.Add(line6);

            //Panel menuPanel6 = new Panel
            //{
            //    Location = new Point(595, 20),
            //    Size = new Size(250, 75),
            //    BackColor = Color.Transparent,
            //    //BorderStyle = BorderStyle.FixedSingle,

            //};

            ////pnl2.Controls.Add(menuPanel6);

            // UPDATE UI
            void ResetAllItems()
            {
                // Item 1
                line1.Visible = false;
                pctre1.Size = new Size(40, 40);
                pctreLbl1.Font = new Font("segoe ui", 20, FontStyle.Regular);



                pctre1.Image = AppIconsHelper.homeIcoBlack;
                pctreLbl1.ForeColor = Color.Black;
                line1.BackColor = Color.Black;

                // Item 2
                line2.Visible = false;
                pctre2.Size = new Size(50, 50);
                pctreLbl2.Font = new Font("segoe ui", 20, FontStyle.Regular);

                pctre2.Image = AppIconsHelper.peopleIcoBlack;
                pctreLbl2.ForeColor = Color.Black;
                line2.BackColor = Color.Black;

                // Item 3
                line3.Visible = false;
                pctre3.Size = new Size(45, 45);
                pctreLbl3.Font = new Font("segoe ui", 20, FontStyle.Regular);

                pctre3.Image = AppIconsHelper.prisonIcoBlack;
                pctreLbl3.ForeColor = Color.Black;
                line3.BackColor = Color.Black;

                // Item 4
                line4.Visible = false;
                pctre4.Size = new Size(45, 45);
                pctreLbl4.Font = new Font("segoe ui", 20, FontStyle.Regular);

                pctre4.Image = AppIconsHelper.mentalIcoBlack;
                pctreLbl4.ForeColor = Color.Black;
                line4.BackColor = Color.Black;

                // Item 5
                line5.Visible = false;
                pctre5.Size = new Size(50, 50);
                pctreLbl5.Font = new Font("segoe ui", 20, FontStyle.Regular);

                pctre5.Image = AppIconsHelper.absentIcoBlack;
                pctreLbl5.ForeColor = Color.Black;
                line5.BackColor = Color.Black;

                //// Item 6
                //line6.Visible = false;
                //pctre6.Size = new Size(45, 45);
                //pctreLbl6.Font = new Font("segoe ui", 20, FontStyle.Regular);

                //pctre6.Image = Properties.Resources.running;
                //pctreLbl6.ForeColor = Color.Black;
                //line6.BackColor = Color.Black;
            }

            void SelectItem1()
            {
                ResetAllItems();
                isItem1Clicked = true;
                isItem2Clicked = false;
                isItem3Clicked = false;
                isItem4Clicked = false;
                isItem5Clicked = false;
                isItem6Clicked = false;

                line1.Visible = true;
                pctre1.Size = new Size(45, 45);
                pctreLbl1.Font = new Font("segoe ui", 20, FontStyle.Bold);

                //change color
                pctre1.Image = AppIconsHelper.homeIcoSBlue;
                pctreLbl1.ForeColor = Color.SteelBlue;
                line1.BackColor = Color.SteelBlue;


                HomeView();
                peoplePanel.Visible = false;
                prisonPanel.Visible = false;
                mentalPanel.Visible = false;
                absentPnl.Visible = false;
                fitnessPnl.Visible = false;


                //ShowPanel(ref homePanel, () => CreateSuperView());

            }

            void SelectItem2()
            {
                ResetAllItems();
                isItem1Clicked = false;
                isItem2Clicked = true;
                isItem3Clicked = false;
                isItem4Clicked = false;
                isItem5Clicked = false;
                isItem6Clicked = false;

                line2.Visible = true;
                line2.BackColor = Color.SteelBlue;
                pctre2.Size = new Size(55, 55);
                pctreLbl2.Font = new Font("segoe ui", 20, FontStyle.Bold);

                //change color
                pctre2.Image = AppIconsHelper.peopleIcoSBlue;
                pctreLbl2.ForeColor = Color.SteelBlue;
                line2.BackColor = Color.SteelBlue;


                homePanel.Visible = false;
                prisonPanel.Visible = false;
                mentalPanel.Visible = false;
                absentPnl.Visible = false;
                fitnessPnl.Visible = false;
                PeopleView(true);

            }

            void SelectItem3()
            {

                ResetAllItems();
                isItem1Clicked = false;
                isItem2Clicked = false;
                isItem3Clicked = true;
                isItem4Clicked = false;
                isItem5Clicked = false;
                isItem6Clicked = false;

                line3.Visible = true;
                pctre3.Size = new Size(50, 50);
                pctreLbl3.Font = new Font("segoe ui", 20, FontStyle.Bold);

                //change color
                pctre3.Image = AppIconsHelper.prisonIcoSBlue;
                pctreLbl3.ForeColor = Color.SteelBlue;
                line3.BackColor = Color.SteelBlue;


                homePanel.Visible = false;
                peoplePanel.Visible = false;
                mentalPanel.Visible = false;
                absentPnl.Visible = false;
                fitnessPnl.Visible = false;
                PrisonView(true);
            }

            void SelectItem4()
            {
                ResetAllItems();
                isItem1Clicked = false;
                isItem2Clicked = false;
                isItem3Clicked = false;
                isItem4Clicked = true;
                isItem5Clicked = false;
                isItem6Clicked = false;

                line4.Visible = true;
                pctre4.Size = new Size(50, 50);
                pctreLbl4.Font = new Font("segoe ui", 20, FontStyle.Bold);

                //change color
                pctre4.Image = AppIconsHelper.mentalIcoSBlue;
                pctreLbl4.ForeColor = Color.SteelBlue;
                line4.BackColor = Color.SteelBlue;

                homePanel.Visible = false;
                peoplePanel.Visible = false;
                prisonPanel.Visible = false;
                absentPnl.Visible = false;
                fitnessPnl.Visible = false;
                MentalView(true);
            }

            void SelectItem5()
            {
                ResetAllItems();
                isItem1Clicked = false;
                isItem2Clicked = false;
                isItem3Clicked = false;
                isItem4Clicked = false;
                isItem5Clicked = true;
                isItem6Clicked = false;

                line5.Visible = true;
                pctre5.Size = new Size(55, 55);
                pctreLbl5.Font = new Font("segoe ui", 20, FontStyle.Bold);

                //change color
                pctre5.Image = AppIconsHelper.absentIcoSBlue;
                pctreLbl5.ForeColor = Color.SteelBlue;
                line5.BackColor = Color.SteelBlue;

                homePanel.Visible = false;
                peoplePanel.Visible = false;
                prisonPanel.Visible = false;
                mentalPanel.Visible = false;
                fitnessPnl.Visible = false;
                AbsentView(true);

            }


            //void SelectItem6()
            //{
            //    ResetAllItems();
            //    isItem1Clicked = false;
            //    isItem2Clicked = false;
            //    isItem3Clicked = false;
            //    isItem4Clicked = false;
            //    isItem5Clicked = false;
            //    isItem6Clicked = true;

            //    line6.Visible = true;
            //    pctre6.Size = new Size(50, 50);
            //    pctreLbl6.Font = new Font("segoe ui", 20, FontStyle.Bold);

            //    //change color
            //    pctre6.Image = Properties.Resources.runningSB;
            //    pctreLbl6.ForeColor = Color.SteelBlue;
            //    line6.BackColor = Color.SteelBlue;

            //    homePanel.Visible = false;
            //    peoplePanel.Visible = false;
            //    prisonPanel.Visible = false;
            //    mentalPanel.Visible = false;
            //    absentPnl.Visible = false;
            //    FitnessView(true);

            //}

            void hoverItem1()
            {
                line1.Visible = true;
                pctre1.Size = new Size(45, 45);
                pctreLbl1.Font = new Font("segoe ui", 20, FontStyle.Bold);

                //change color
                pctre1.Image = AppIconsHelper.homeIcoSBlue;
                pctreLbl1.ForeColor = Color.SteelBlue;
                line1.BackColor = Color.SteelBlue;
            }

            void hoverItem2()
            {
                line2.Visible = true;
                pctre2.Size = new Size(55, 55);
                pctreLbl2.Font = new Font("segoe ui", 20, FontStyle.Bold);

                //change color
                pctre2.Image = AppIconsHelper.peopleIcoSBlue;
                pctreLbl2.ForeColor = Color.SteelBlue;
                line2.BackColor = Color.SteelBlue;
            }

            void hoverItem3()
            {

                line3.Visible = true;
                pctre3.Size = new Size(50, 50);
                pctreLbl3.Font = new Font("segoe ui", 20, FontStyle.Bold);

                //change color
                pctre3.Image = AppIconsHelper.prisonIcoSBlue;
                pctreLbl3.ForeColor = Color.SteelBlue;
                line3.BackColor = Color.SteelBlue;
            }

            void hoverItem4()
            {
                line4.Visible = true;
                pctre4.Size = new Size(50, 50);
                pctreLbl4.Font = new Font("segoe ui", 20, FontStyle.Bold);

                //change color
                pctre4.Image = AppIconsHelper.mentalIcoSBlue;
                pctreLbl4.ForeColor = Color.SteelBlue;
                line4.BackColor = Color.SteelBlue;
            }

            void hoverItem5()
            {
                line5.Visible = true;
                pctre5.Size = new Size(55, 55);
                pctreLbl5.Font = new Font("segoe ui", 20, FontStyle.Bold);

                //change color
                pctre5.Image = AppIconsHelper.absentIcoSBlue;
                pctreLbl5.ForeColor = Color.SteelBlue;
                line5.BackColor = Color.SteelBlue;
            }

            //void hoverItem6()
            //{
            //    line6.Visible = true;
            //    pctre6.Size = new Size(50, 50);
            //    pctreLbl6.Font = new Font("segoe ui", 20, FontStyle.Bold);

            //    //change color
            //    pctre6.Image = Properties.Resources.runningSB;
            //    pctreLbl6.ForeColor = Color.SteelBlue;
            //    line6.BackColor = Color.SteelBlue;
            //}





            menuPanel1.MouseEnter += (s, e) => hoverItem1();

            menuPanel1.Click += (s, e) => SelectItem1();

            pctre1.MouseEnter += (s, e) => hoverItem1();

            pctreLbl1.MouseEnter += (s, e) => hoverItem1();

            pctre1.Click += (s, e) => SelectItem1();

            pctreLbl1.Click += (s, e) => SelectItem1();

            menuPanel1.MouseLeave += (s, e) =>
            {
                if (!isItem1Clicked)
                {
                    line1.Visible = false;
                    pctre1.Size = new Size(40, 40);
                    pctreLbl1.Font = new Font("segoe ui", 20, FontStyle.Regular);

                    pctre1.Image = AppIconsHelper.homeIcoBlack;
                    pctreLbl1.ForeColor = Color.Black;
                    line1.BackColor = Color.Black;
                }

            };


            menuPanel2.MouseEnter += (s, e) => hoverItem2();

            menuPanel2.Click += (s, e) => SelectItem2();

            pctre2.MouseEnter += (s, e) => hoverItem2();

            pctreLbl2.MouseEnter += (s, e) => hoverItem2();

            pctre2.Click += (s, e) => SelectItem2();

            pctreLbl2.Click += (s, e) => SelectItem2();

            menuPanel2.MouseLeave += (s, e) =>
            {
                if (!isItem2Clicked)
                {
                    line2.Visible = false;
                    pctre2.Size = new Size(50, 50);
                    pctreLbl2.Font = new Font("segoe ui", 20, FontStyle.Regular);

                    pctre2.Image = AppIconsHelper.peopleIcoBlack;
                    pctreLbl2.ForeColor = Color.Black;
                    line2.BackColor = Color.Black;
                }

            };



            menuPanel3.MouseEnter += (s, e) => hoverItem3();

            menuPanel3.Click += (s, e) => SelectItem3();

            pctre3.MouseEnter += (s, e) => hoverItem3();

            pctreLbl3.MouseEnter += (s, e) => hoverItem3();

            pctre3.Click += (s, e) => SelectItem3();

            pctreLbl3.Click += (s, e) => SelectItem3();

            menuPanel3.MouseLeave += (s, e) =>
            {
                if (!isItem3Clicked)
                {
                    line3.Visible = false;
                    pctre3.Size = new Size(45, 45);
                    pctreLbl3.Font = new Font("segoe ui", 20, FontStyle.Regular);

                    pctre3.Image = AppIconsHelper.prisonIcoBlack;
                    pctreLbl3.ForeColor = Color.Black;
                    line3.BackColor = Color.Black;
                }

            };



            menuPanel4.MouseEnter += (s, e) => hoverItem4();

            menuPanel4.Click += (s, e) => SelectItem4();

            pctre4.MouseEnter += (s, e) => hoverItem4();

            pctreLbl4.MouseEnter += (s, e) => hoverItem4();

            pctre4.Click += (s, e) => SelectItem4();

            pctreLbl4.Click += (s, e) => SelectItem4();

            menuPanel4.MouseLeave += (s, e) =>
            {
                if (!isItem4Clicked)
                {
                    line4.Visible = false;
                    pctre4.Size = new Size(45, 45);
                    pctreLbl4.Font = new Font("segoe ui", 20, FontStyle.Regular);

                    pctre4.Image = AppIconsHelper.mentalIcoBlack;
                    pctreLbl4.ForeColor = Color.Black;
                    line4.BackColor = Color.Black;
                }

            };


            menuPanel5.MouseEnter += (s, e) => hoverItem5();

            menuPanel5.Click += (s, e) => SelectItem5();

            pctre5.MouseEnter += (s, e) => hoverItem5();

            pctreLbl5.MouseEnter += (s, e) => hoverItem5();

            pctre5.Click += (s, e) => SelectItem5();

            pctreLbl5.Click += (s, e) => SelectItem5();

            menuPanel5.MouseLeave += (s, e) =>
            {
                if (!isItem5Clicked)
                {
                    line5.Visible = false;
                    pctre5.Size = new Size(50, 50);
                    pctreLbl5.Font = new Font("segoe ui", 20, FontStyle.Regular);

                    pctre5.Image = AppIconsHelper.absentIcoBlack; 
                    pctreLbl5.ForeColor = Color.Black;
                    line5.BackColor = Color.Black;
                }

            };

            //menuPanel6.MouseEnter += (s, e) => hoverItem6();

            //menuPanel6.Click += (s, e) => SelectItem6();

            //pctre6.MouseEnter += (s, e) => hoverItem6();

            //pctreLbl6.MouseEnter += (s, e) => hoverItem6();

            //pctre6.Click += (s, e) => SelectItem6();

            //pctreLbl6.Click += (s, e) => SelectItem6();

            //menuPanel6.MouseLeave += (s, e) =>
            //{
            //    if (!isItem6Clicked)
            //    {
            //        line6.Visible = false;
            //        pctre6.Size = new Size(45, 45);
            //        pctreLbl6.Font = new Font("segoe ui", 20, FontStyle.Regular);

            //        pctre6.Image = Properties.Resources.running;
            //        pctreLbl6.ForeColor = Color.Black;
            //        line6.BackColor = Color.Black;
            //    }

            //};
            //----------------------------------------


            SelectItem1();
        }
        private void CreateDrawerShadow()
        {
            Panel pnl3 = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(this.Width, 113),
                BackColor = Color.LightGray,
            };
            this.Controls.Add(pnl3);



        }

        private void HomeView()
        {


            homePanel.Location = new Point(0, 92);
            homePanel.Size = new Size(this.Width, this.Height);
            homePanel.BackColor = ColorTranslator.FromHtml("#f2f1f6");
            homePanel.Visible = true;


            CreateSuperView();

            this.Controls.Add(homePanel);
        }

        private void PeopleView(bool isVisiable = false)
        {

            peoplePanel.Location = new Point(0, 92);
            peoplePanel.Size = new Size(this.Width, this.Height);
            peoplePanel.BackColor = Color.White;
            peoplePanel.Visible = isVisiable;

            int screenWidth = this.Width;
            int screenHeight = this.Height;

            int screenWdth = screenWidth - 703; // 615 is the width of the header label

            if (GlobalVars.userRole == "commander")
            {
                CreateHeadLbl(800, 30, 703, 52, "بيــان بالأفـراد قــوة الــوحــدة", peoplePanel, 32);
            }
            else if (GlobalVars.userRole == "super")
            {
                CreateHeadLbl(650, 30, 703, 52, "بيـان بأفـراد وحـدات و مـسـتـودعـات الـوقـود", peoplePanel, 32);
            }
                CreateSearchArea();

            this.Controls.Add(peoplePanel);

            //
            imgCol = CreateImgGridView("رتبة / درجة", "Rank");
            dgv = CreateDataGridView(70, 300, 1790, 630, peoplePanel);
            dgv.AllowUserToAddRows = false;
            dgv.ReadOnly = true;
            dgv.Columns.Add("Numbering", "م");
            dgv.Columns.Add(imgCol);
            dgv.Columns.Add("ID", "رقم عسكري / تحقيق الشخصية");
            dgv.Columns.Add("Name", "الاســـم");
            dgv.Columns.Add("Army", "السـلاح");
            dgv.Columns.Add("Unit", "الوحدة");
            dgv.Columns.Add("From", "محل الاقامة");
            dgv.Columns.Add("Qualification", "المستوي الثقافي");
            dgv.Columns.Add("Marital", "الحالة الاجتماعية");
            dgv.Columns.Add("Availability", "التواجد");
            dgv.Columns.Add("Retire", "تاريخ التسريح");
            // When building the columns
            dgv.Columns.Add("PersonID", "PersonID");
            dgv.Columns.Add("Identifier", "Identifier");
            dgv.Columns.Add("unitId", "uniId");
            dgv.Columns.Add("currOR", "curr");
            dgv.Columns.Add("UnitCode", "UnitCode");
            dgv.Columns["UnitCode"].Visible = false;
            dgv.Columns["PersonID"].Visible = false; // hide it from the user
            dgv.Columns["Identifier"].Visible = false;
            dgv.Columns["unitId"].Visible = false;
            dgv.Columns["currOR"].Visible = false;
            

            // 5 
            // control width
            dgv.Columns["Numbering"].Width = 45;
            dgv.Columns["Rank"].Width = 115;
            dgv.Columns["ID"].Width = 265;
            dgv.Columns["Name"].Width = 400;
            dgv.Columns["Army"].Width = 120;
            dgv.Columns["Unit"].Width = 125;
            dgv.Columns["From"].Width = 120;
            dgv.Columns["Qualification"].Width = 145;
            dgv.Columns["Marital"].Width = 65;
            dgv.Columns["Availability"].Width = 80;
            dgv.Columns["Retire"].Width = 140;
            //---------------------------------------

            // control font
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("PT Bold Heading", 16);
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 14, FontStyle.Regular);
            //---------------------------------------

            // control height
            dgv.ColumnHeadersHeight = 50;
            dgv.RowTemplate.Height = 40; // Applies to all rows
            dgv.AllowUserToResizeColumns = false;
            dgv.AllowUserToResizeRows = false;
            dgv.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.LightGray;



            //------------------------------
            dgv.TopLeftHeaderCell.Value = "عرض التفاصيل";
            dgv.TopLeftHeaderCell.Style.Font = new Font("PT Bold Heading", 16);
            dgv.RowHeadersWidth = 150;
            dgv.RowHeadersDefaultCellStyle.BackColor = Color.LightGray;

            //personDGV.RowHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);
            //personDGV.RowHeadersWidth = 20;

            dgv.DefaultCellStyle.SelectionBackColor = dgv.DefaultCellStyle.BackColor;
            dgv.DefaultCellStyle.SelectionForeColor = dgv.DefaultCellStyle.ForeColor;
            dgv.ClearSelection();

            LoadPersonsData();

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.Cells["currOR"].Value.ToString() != "فعلي")
                {
                    row.Visible = false;
                }
                else
                {
                    row.Visible = true;
                }
                UpdateCounter(dgv);
            }



            dgv.RowHeaderMouseClick += (sender, e) =>
            {
                if (e.RowIndex >= 0) // make sure a valid row was clicked
                {
                    // Get the PersonID from the clicked row (if needed)
                    int personId = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["PersonID"].Value);

                    // Create the new form and pass the PersonID via constructor
                    ProfileDashboard profileDash = new ProfileDashboard(personId);

                    // Show the form (modal)
                    profileDash.ShowDialog();
                }
            };


        }
        private void PrisonView(bool isVisiable = false)
        {
            prisonPanel.Location = new Point(0, 92);
            prisonPanel.Size = new Size(this.Width, this.Height);
            prisonPanel.BackColor = Color.White;
            prisonPanel.Visible = isVisiable;


            if (GlobalVars.userRole== "commander")
            {
                CreateHeadLbl(700, 30, 703, 52, "بيــان بأفــراد غـرفـة حـبـس الـوحـدة", prisonPanel, 32);
            }
            else if (GlobalVars.userRole == "super")
            {
                CreateHeadLbl(500, 30, 703, 52, "بيـان بأفـراد غــرف الحـبـس لـوحـدات و مـسـتـودعـات الـوقـود", prisonPanel, 32);
            }

            Label pVlbl1 = new Label
            {
                Location = new Point(1765, 190),
                Size = new Size(100, 40),
                Text = ": الوحدة",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.Black,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label pVlbl2 = new Label
            {
                Location = new Point(1765, 140),
                Size = new Size(100, 40),
                Text = ": الاسـم",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.Black,
                TextAlign = ContentAlignment.MiddleCenter
            };

            nameforPrisonBx = CreateSearchBox(1400, 145, 360, 50, " بحث بالرقـم العسكـري / الاسـم ", prisonPanel);
            nameforPrisonBx.TextChanged += (s, e) =>
            {
                GridViewSearch(nameforPrisonBx.Text, "ID", "Name", prisonDGV);
            };


            unitForPrison = CreateSearchMenu(1400, 200, 350, prisonPanel);
            if (GlobalVars.userRole == "super")
            {
                LoadUnitsIntoComboBox(unitForPrison);
            }
            else if (GlobalVars.userRole == "commander" && (GlobalVars.activeUnitName.Contains("المجموعة") || GlobalVars.activeUnitName.Contains("المجموعه")))
            {
                unitForPrison.Items.Add("-- اختر الوحدة --");
                unitForPrison.Items.Add("المجموعة");
                unitForPrison.Items.Add("الكتيبة");
                unitForPrison.Items.Add("المستودع");
                unitForPrison.Items.Add("وحدة اخري");
                unitForPrison.SelectedIndex = 0;
            }
            else
            {
                unitForPrison.Enabled = false;
            }


            prisonSearchBtn = CreateAdvancedSearchBtn(1230, 200, "بــحــث", 150, prisonPanel);
            prisonSearchBtn.Click += (s, e) =>
            {
                string unit = unitForPrison.SelectedIndex == 0 ? "" : unitForPrison.Text;
                GridViewAdvancedSearch(unit, "", GlobalVars.activeCode, "", "", prisonDGV);
                UpdateCounter(prisonDGV);

                int visibleRowCount = prisonDGV.Rows.Cast<DataGridViewRow>().Count(r => r.Visible);
                if (visibleRowCount == 0)
                {
                    DialogResult result = MessageBox.Show("لا توجد نتائج مطابقة لمعايير البحث المدخلة.", "نتائج البحث", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    if (result == DialogResult.OK)
                    {
                        GridViewAdvancedSearch("", "", GlobalVars.activeCode, "", "", prisonDGV);
                        prisonDGV.FirstDisplayedScrollingRowIndex = 0;
                        unitForPrison.SelectedIndex = 0;
                        UpdateCounter(prisonDGV);
                    }
                }
            };

            prisonSearchReset = CreateAdvancedSearchBtn(1060, 200, "إعادة تعيين البحث", 150, prisonPanel);
            prisonSearchReset.Click += (s, e) =>
            {
                GridViewAdvancedSearch("", "", GlobalVars.activeCode, "", "", prisonDGV);
                prisonDGV.FirstDisplayedScrollingRowIndex = 0;
                unitForPrison.SelectedIndex = 0;
                UpdateCounter(prisonDGV);
            };

          

            //
            imgColPris = CreateImgGridView("درجة", "Rank");
            prisonDGV = CreateDataGridView(70, 300, 1770, 630, prisonPanel);
            prisonDGV.AllowUserToAddRows = false;
            prisonDGV.ReadOnly = true;
            prisonDGV.Columns.Add("Numbering", "م");
            prisonDGV.Columns.Add(imgColPris);
            prisonDGV.Columns.Add("id", "id");
            prisonDGV.Columns.Add("Name", "الاسـم");
            prisonDGV.Columns.Add("unit", "الوحدة");
            prisonDGV.Columns.Add("crime", "الجريمة");
            prisonDGV.Columns.Add("crimePeriod", "العقوبة");
            prisonDGV.Columns.Add("from", "من");
            prisonDGV.Columns.Add("to", "إلي");
            prisonDGV.Columns.Add("commander", "الآمر بالعقوبة");
            prisonDGV.Columns.Add("notes", "ملاحـظـات");
            prisonDGV.Columns.Add("UnitId", "uniId");
            prisonDGV.Columns.Add("xunit", "xunit");
            prisonDGV.Columns.Add("UnitCode", "UnitCode");
            prisonDGV.Columns["id"].Visible = false;
            prisonDGV.Columns["UnitId"].Visible = false;
            prisonDGV.Columns["UnitId"].Visible = false;
            prisonDGV.Columns["UnitCode"].Visible = false;
            prisonDGV.Columns["xunit"].Visible = false;




            // control width
            prisonDGV.Columns["Numbering"].Width = 45;
            prisonDGV.Columns["Rank"].Width = 100;
            prisonDGV.Columns["Name"].Width = 300;
            prisonDGV.Columns["unit"].Width = 150;
            prisonDGV.Columns["crime"].Width = 90;
            prisonDGV.Columns["crimePeriod"].Width = 100;
            prisonDGV.Columns["from"].Width = 150;
            prisonDGV.Columns["to"].Width = 150;
            prisonDGV.Columns["commander"].Width = 300;
            prisonDGV.Columns["notes"].Width = 400;
            //---------------------------------------

            // control font
            prisonDGV.ColumnHeadersDefaultCellStyle.Font = new Font("PT Bold Heading", 16);
            prisonDGV.DefaultCellStyle.Font = new Font("Segoe UI", 14, FontStyle.Regular);
            //---------------------------------------

            // control height
            prisonDGV.ColumnHeadersHeight = 50;
            prisonDGV.RowTemplate.Height = 80; // Applies to all rows
            prisonDGV.AllowUserToResizeColumns = false;
            prisonDGV.AllowUserToResizeRows = false;
            prisonDGV.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            prisonDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            prisonDGV.EnableHeadersVisualStyles = false;

            prisonDGV.RowHeadersWidth = 5;

            prisonDGV.EnableHeadersVisualStyles = false;
            prisonDGV.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            prisonDGV.ColumnHeadersDefaultCellStyle.BackColor = Color.LightGray;

            // Make all cells wrap text
            prisonDGV.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            //// Optional: center text vertically (for nicer appearance)
            //prisonDGV.DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopLeft;

            //// Make row height auto-size to fit content
            //prisonDGV.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;





            LoadPrisonData();
            //HideExpiredRows(prisonDGV);
            UpdateCounter(prisonDGV);

            prisonDGV.DefaultCellStyle.SelectionBackColor = prisonDGV.DefaultCellStyle.BackColor;
            prisonDGV.DefaultCellStyle.SelectionForeColor = prisonDGV.DefaultCellStyle.ForeColor;
            prisonDGV.ClearSelection();


            Label emptylbl = new Label
            {
                Location = new Point(600, 150),
                AutoSize = true,
                Text = "لا يــوجــد",
                Font = new Font("PT Bold Heading", 100, FontStyle.Bold),
                ForeColor = Color.Black,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter
            };

            if (prisonDGV.Rows.Count == 0)
            {
                emptylbl.Visible = true;
            }
            else
            {
                emptylbl.Visible = false;
            }


            prisonPanel.Controls.Add(pVlbl1);
            prisonPanel.Controls.Add(pVlbl2);
            prisonDGV.Controls.Add(emptylbl);
            this.Controls.Add(prisonPanel);

            this.Controls.Add(prisonPanel);
        }

        private void AbsentView(bool isVisiable = false)
        {
            absentPnl.Location = new Point(0, 92);
            absentPnl.Size = new Size(this.Width, this.Height);
            absentPnl.BackColor = Color.White;
            absentPnl.Visible = isVisiable;

            


            if (GlobalVars.userRole == "commander")
            {
                CreateHeadLbl(700, 30, 703, 52, "بيـان بالأفـراد الغـيـاب بـالـوحـدة", absentPnl, 32);
            }
            else if (GlobalVars.userRole == "super")
            {
                CreateHeadLbl(550, 30, 703, 52, "بيـان بالأفـراد الغـيـاب بوحـدات ومـسـتـودعـات الـوقـود", absentPnl, 32);
            }

            Label pVlbl1 = new Label
            {
                Location = new Point(1765, 190),
                Size = new Size(100, 40),
                Text = ": الوحدة",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.Black,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label pVlbl2 = new Label
            {
                Location = new Point(1765, 140),
                Size = new Size(100, 40),
                Text = ": الاسـم",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.Black,
                TextAlign = ContentAlignment.MiddleCenter
            };
            
            unitForAbsent = CreateSearchMenu(1400, 200, 350, absentPnl);
            if (GlobalVars.userRole == "super")
            {
                LoadUnitsIntoComboBox(unitForAbsent);
            }
            else if (GlobalVars.userRole == "commander" && (GlobalVars.activeUnitName.Contains("المجموعة") || GlobalVars.activeUnitName.Contains("المجموعه")))
            {
                unitForAbsent.Items.Add("-- اختر الوحدة --");
                unitForAbsent.Items.Add("المجموعة");
                unitForAbsent.Items.Add("الكتيبة");
                unitForAbsent.Items.Add("المستودع");
                unitForAbsent.SelectedIndex = 0;
            }
            else
            {
                unitForAbsent.Enabled = false;
            }
            //unitForAbsent.Items.Add("المجموعة");
            //unitForAbsent.Items.Add("الكتيبة");
            //unitForAbsent.Items.Add("المستودع");

            unitAbsBtn = CreateAdvancedSearchBtn(1280, 200, "بــحــث", 100, absentPnl);
            unitAbsBtn.Click += (s, e) =>
            {
                string unit = unitForAbsent.SelectedIndex == 0 ? "" : unitForAbsent.Text;
                GridViewAdvancedSearch(unit, "", GlobalVars.activeCode, "", "", absentDGV);
                UpdateCounter(absentDGV);

                int visibleRowCount = absentDGV.Rows.Cast<DataGridViewRow>().Count(r => r.Visible);
                if (visibleRowCount == 0)
                {
                    DialogResult result = MessageBox.Show("لا توجد نتائج مطابقة لمعايير البحث المدخلة.", "نتائج البحث", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    if (result == DialogResult.OK)
                    {
                        GridViewAdvancedSearch("", "", GlobalVars.activeCode, "", "", absentDGV);
                        absentDGV.FirstDisplayedScrollingRowIndex = 0;
                        unitForAbsent.SelectedIndex = 0;
                        UpdateCounter(absentDGV);
                    }
                }
            };
            
            nameforAbsBx = CreateSearchBox(1400, 145, 360, 50, " بحث بالرقـم العسكـري / الاسـم ", absentPnl);
            nameforAbsBx.TextChanged += (s, e) =>
            {
                GridViewSearch(nameforAbsBx.Text, "ID", "Name", absentDGV);
            };

            absentSearchReset = CreateAdvancedSearchBtn(1110, 200, "إعادة تعيين البحث", 150, absentPnl);
            absentSearchReset.Click += (s, e) =>
            {
                GridViewAdvancedSearch("", "", GlobalVars.activeCode, "", "", absentDGV);
                absentDGV.FirstDisplayedScrollingRowIndex = 0;
                unitForAbsent.SelectedIndex = 0;
                UpdateCounter(absentDGV);
            };

            //

            imgColAbs = CreateImgGridView("درجة", "Rank");
            absentDGV = CreateDataGridView(70, 300, 1760, 630, absentPnl);
            absentDGV.AllowUserToAddRows = false;
            absentDGV.ReadOnly = true;
            absentDGV.Columns.Add("Numbering", "م");
            absentDGV.Columns.Add(imgColAbs);
            absentDGV.Columns.Add("id", "رقم عسكري");
            absentDGV.Columns.Add("Name", "الاسـم");
            absentDGV.Columns.Add("unit", "الوحدة");
            absentDGV.Columns.Add("goneDate", "تاريخ الغياب");
            absentDGV.Columns.Add("goneHour", "سعت الغياب");
            absentDGV.Columns.Add("notes", "ملاحظات");
            absentDGV.Columns.Add("UnitId", "uniId");
            absentDGV.Columns.Add("UnitCode", "UnitCode");
            absentDGV.Columns["UnitId"].Visible = false;
            absentDGV.Columns["UnitCode"].Visible = false;




            // control width
            absentDGV.Columns["Numbering"].Width = 50;
            absentDGV.Columns["Rank"].Width = 150;
            absentDGV.Columns["id"].Width = 200;
            absentDGV.Columns["Name"].Width = 400;
            absentDGV.Columns["unit"].Width = 150;
            absentDGV.Columns["goneDate"].Width = 150;
            absentDGV.Columns["goneHour"].Width = 150;
            absentDGV.Columns["notes"].Width = 500;
            //---------------------------------------

            // control font
            absentDGV.ColumnHeadersDefaultCellStyle.Font = new Font("PT Bold Heading", 16);
            absentDGV.DefaultCellStyle.Font = new Font("Segoe UI", 14, FontStyle.Regular);
            //---------------------------------------

            // control height
            absentDGV.ColumnHeadersHeight = 50;
            absentDGV.RowTemplate.Height = 40; // Applies to all rows
            absentDGV.AllowUserToResizeColumns = false;
            absentDGV.AllowUserToResizeRows = false;
            absentDGV.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            absentDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            absentDGV.EnableHeadersVisualStyles = false;

            absentDGV.RowHeadersWidth = 5;

            absentDGV.EnableHeadersVisualStyles = false;
            absentDGV.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            absentDGV.ColumnHeadersDefaultCellStyle.BackColor = Color.LightGray;

            // Make all cells wrap text
            absentDGV.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            // Optional: center text vertically (for nicer appearance)
            //absentDGV.DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopLeft;

            //Make row height auto-size to fit content
            absentDGV.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;


            absentDGV.DefaultCellStyle.Padding = new Padding(5);


            LoadAbsentData();
            //HideExpiredRows(absentDGV);
            UpdateCounter(absentDGV);

            absentDGV.DefaultCellStyle.SelectionBackColor = absentDGV.DefaultCellStyle.BackColor;
            absentDGV.DefaultCellStyle.SelectionForeColor = absentDGV.DefaultCellStyle.ForeColor;
            absentDGV.ClearSelection();

            Label emptylbl = new Label
            {
                Location = new Point(600,150),
                AutoSize = true,
                Text = "لا يــوجــد",
                Font = new Font("PT Bold Heading", 100, FontStyle.Bold),
                ForeColor = Color.Black,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter
            };

            if (absentDGV.Rows.Count == 0)
            {
                emptylbl.Visible = true;
            }
            else
            {
                emptylbl.Visible = false;
            }

            absentPnl.Controls.Add(pVlbl1);
            absentPnl.Controls.Add(pVlbl2);
            absentDGV.Controls.Add(emptylbl);

            this.Controls.Add(absentPnl);
        }

        private void MentalView(bool isVisiable = false)
        {
            mentalPanel.Location = new Point(0, 92);
            mentalPanel.Size = new Size(this.Width, this.Height);
            mentalPanel.BackColor = Color.White;
            mentalPanel.Visible = isVisiable;

            CreateHeadLbl(600, 30, 703, 52, "كـشـف بأسمـاء الأفـراد ذات المواقـف العائليـة والأسـريـة", mentalPanel, 32);
            

            Label pVlbl1 = new Label
            {
                Location = new Point(1765, 190),
                Size = new Size(100, 40),
                Text = ": الوحدة",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.Black,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label pVlbl2 = new Label
            {
                Location = new Point(1765, 140),
                Size = new Size(100, 40),
                Text = ": الاسـم",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.Black,
                TextAlign = ContentAlignment.MiddleCenter
            };

            unitForMental = CreateSearchMenu(1400, 200, 350, mentalPanel);
            if (GlobalVars.userRole == "super")
            {
                LoadUnitsIntoComboBox(unitForMental);
            }
            else if (GlobalVars.userRole == "commander" && (GlobalVars.activeUnitName.Contains("المجموعة") || GlobalVars.activeUnitName.Contains("المجموعه")))
            {
                unitForMental.Items.Add("-- اختر الوحدة --");
                unitForMental.Items.Add("المجموعة");
                unitForMental.Items.Add("الكتيبة");
                unitForMental.Items.Add("المستودع");
                unitForMental.SelectedIndex = 0;
            }
            else
            {
                unitForMental.Enabled = false;
            }
            //unitForMental.Items.Add("المجموعة");
            //unitForMental.Items.Add("الكتيبة");
            //unitForMental.Items.Add("المستودع");

            unitSMBtn = CreateAdvancedSearchBtn(1280, 200, "بــحــث", 100, mentalPanel);
            unitSMBtn.Click += (s, e) =>
            {
                string unit = unitForMental.SelectedIndex == 0 ? "" : unitForMental.Text;
                GridViewAdvancedSearch(unit, "", GlobalVars.activeCode, "", "", mentDGV);
                UpdateCounter(mentDGV);

                int visibleRowCount = mentDGV.Rows.Cast<DataGridViewRow>().Count(r => r.Visible);
                if (visibleRowCount == 0)
                {
                    DialogResult result = MessageBox.Show("لا توجد نتائج مطابقة لمعايير البحث المدخلة.", "نتائج البحث", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    if (result == DialogResult.OK)
                    {
                        GridViewAdvancedSearch("", "", GlobalVars.activeCode, "", "", mentDGV);
                        mentDGV.FirstDisplayedScrollingRowIndex = 0;
                        unitForMental.SelectedIndex = 0;
                        UpdateCounter(mentDGV);
                    }
                }
            };


            mentalSearchReset = CreateAdvancedSearchBtn(1110, 200, "إعادة تعيين البحث", 150, mentalPanel);
            mentalSearchReset.Click += (s, e) =>
            {
                GridViewAdvancedSearch("", "", GlobalVars.activeCode, "", "", mentDGV);
                mentDGV.FirstDisplayedScrollingRowIndex = 0;
                unitForMental.SelectedIndex = 0;
                UpdateCounter(mentDGV);
            };

            nameSMBx = CreateSearchBox(1400, 145, 360, 50, " بحث بالرقـم العسكـري / الاسـم ", mentalPanel);
            nameSMBx.TextChanged += (s, e) =>
            {
                GridViewSearch(nameSMBx.Text, "ID", "Name", mentDGV);
            };

            ////x
            //dateSBtn = CreateAdvancedSearchBtn(1230, 135, "بــحــث", 100, fitnessPnl);

            //dateSBtn.Click += (s, e) =>
            //{
            //    int day = int.Parse(dayBx.Text.Trim());
            //    int month = int.Parse(monthBx.Text.Trim());
            //    int year = int.Parse(yearBx.Text.Trim());

            //    DateTime selectedDate = new DateTime(year, month, day);

            //    LoadFitnessDataByDate(selectedDate);
            //    UpdateCounter();
            //};

            //unitSBtn = CreateAdvancedSearchBtn(1480, 190, "بــحــث", 100, fitnessPnl);
            //unitSBtn.Click += (s, e) =>
            //{
            //    GridViewMenuSearch(unitM.Text);
            //};



            //dayBx = CreateSearchBox(1550, 135, 90, 14, " يوم ", fitnessPnl);
            //monthBx = CreateSearchBox(1450, 135, 90, 14, " شهر ", fitnessPnl);
            //yearBx = CreateSearchBox(1350, 135, 90, 14, " سنة", fitnessPnl);

            //
            imgColMent = CreateImgGridView("درجة", "Rank");
            mentDGV = CreateDataGridView(70, 300, 1770, 630, mentalPanel);
            mentDGV.AllowUserToAddRows = false;
            mentDGV.ReadOnly = true;
            mentDGV.Columns.Add("Numbering", "م");
            mentDGV.Columns.Add(imgColMent);
            mentDGV.Columns.Add("id", "رقم عسكري");
            mentDGV.Columns.Add("Name", "الاسـم");
            mentDGV.Columns.Add("Unit", "الوحدة");
            mentDGV.Columns.Add("WorkIn", "العمل القائم به بالوحدة");
            mentDGV.Columns.Add("WorkOut", "المهنة قبل التجنيد");
            mentDGV.Columns.Add("Level", "المستوي الثقافي");
            mentDGV.Columns.Add("Martial", "الحالة الاجتماعية");
            mentDGV.Columns.Add("Place", "محل الاقامة");
            mentDGV.Columns.Add("Cause", "موقف الجندي");
            mentDGV.Columns.Add("Order", "الاجراء المنفذ من قائد الوحدة");
            mentDGV.Columns.Add("UnitId", "uniId");
            mentDGV.Columns.Add("UnitCode", "UnitCode");
            mentDGV.Columns["UnitId"].Visible = false;
            mentDGV.Columns["id"].Visible = false;
            mentDGV.Columns["UnitCode"].Visible = false;




            // control width
            mentDGV.Columns["Numbering"].Width = 45;
            mentDGV.Columns["Rank"].Width = 100;
            mentDGV.Columns["Name"].Width = 350;
            mentDGV.Columns["Unit"].Width = 100;
            mentDGV.Columns["WorkIn"].Width = 100;
            mentDGV.Columns["WorkOut"].Width = 100;
            mentDGV.Columns["Level"].Width = 100;
            mentDGV.Columns["Martial"].Width = 100;
            mentDGV.Columns["Place"].Width = 100;
            mentDGV.Columns["Cause"].Width = 330;
            mentDGV.Columns["Order"].Width = 320;
            //---------------------------------------

            // control font
            mentDGV.ColumnHeadersDefaultCellStyle.Font = new Font("PT Bold Heading", 14);
            mentDGV.DefaultCellStyle.Font = new Font("Segoe UI", 14, FontStyle.Regular);
            //---------------------------------------

            // control height
            mentDGV.ColumnHeadersHeight = 130;
            mentDGV.RowTemplate.Height = 40; // Applies to all rows
            mentDGV.AllowUserToResizeColumns = false;
            mentDGV.AllowUserToResizeRows = false;
            mentDGV.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            mentDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            mentDGV.EnableHeadersVisualStyles = false;

            mentDGV.RowHeadersWidth = 5;

            mentDGV.EnableHeadersVisualStyles = false;
            mentDGV.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            mentDGV.ColumnHeadersDefaultCellStyle.BackColor = Color.LightGray;

            // Make all cells wrap text
            mentDGV.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            // Optional: center text vertically (for nicer appearance)
            mentDGV.DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopLeft;

            // Make row height auto-size to fit content
            mentDGV.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            mentDGV.DefaultCellStyle.SelectionBackColor = mentDGV.DefaultCellStyle.BackColor;
            mentDGV.DefaultCellStyle.SelectionForeColor = mentDGV.DefaultCellStyle.ForeColor;
            mentDGV.ClearSelection();

            mentDGV.DefaultCellStyle.Padding = new Padding(0, 10, 0, 10);

            LoadMentalData();

            Label emptylbl = new Label
            {
                Location = new Point(600, 150),
                AutoSize = true,
                Text = "لا يــوجــد",
                Font = new Font("PT Bold Heading", 100, FontStyle.Bold),
                ForeColor = Color.Black,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter
            };

            if (mentDGV.Rows.Count == 0)
            {
                emptylbl.Visible = true;
            }
            else
            {
                emptylbl.Visible = false;
            }



            mentalPanel.Controls.Add(pVlbl1);
            mentalPanel.Controls.Add(pVlbl2);
            mentDGV.Controls.Add(emptylbl);
            this.Controls.Add(mentalPanel);

            this.Controls.Add(mentalPanel);
        }

        private void FitnessView(bool isVisiable = false)
        {
            fitnessPnl.Location = new Point(0, 92);
            fitnessPnl.Size = new Size(this.Width, this.Height);
            fitnessPnl.BackColor = Color.White;
            fitnessPnl.Visible = isVisiable;

            CreateHeadLbl(650, 30, 703, 52, "كـشـف نتـائـج اختبـارات الليـاقـة البدنيـة", fitnessPnl, 32);
            //Location = new Point(1700, 180),
            //Location = new Point(1780, 130),
            Label pVlbl1 = new Label
            {
                Location = new Point(1765, 180),
                Size = new Size(100, 40),
                Text = ": الوحدة",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.Black,
                TextAlign = ContentAlignment.MiddleCenter
            };

            unitM = CreateSearchMenu(1600, 190 , 150 , fitnessPnl);
            unitM.Items.Add("المجموعة");
            unitM.Items.Add("الكتيبة");
            unitM.Items.Add("المستودع");
            //x
            dateSBtn = CreateAdvancedSearchBtn(1230, 135, "بــحــث", 100, fitnessPnl);

            dateSBtn.Click += (s, e) =>
            {
                int day = int.Parse(dayBx.Text.Trim());
                int month = int.Parse(monthBx.Text.Trim());
                int year = int.Parse(yearBx.Text.Trim());

                DateTime selectedDate = new DateTime(year, month, day);

                LoadFitnessDataByDate(selectedDate);
                UpdateCounter(fitDGV);
            };
            
            unitSBtn = CreateAdvancedSearchBtn(1480, 190, "بــحــث", 100, fitnessPnl);
            unitSBtn.Click += (s, e) =>
            {
                GridViewMenuNormalSearch(unitM.Text,fitDGV);
            };

            Label pVlbl2 = new Label
            {
                Location = new Point(1630, 130),
                Size = new Size(250, 40),
                Text = ": بـحـث بتاريخ الاختبار",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.Black,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label pVlbl3 = new Label
            {
                Location = new Point(970, 260),
                Size = new Size(250, 40),
                Text = "ضـــغـــط",
                Font = new Font("pt bold heading", 18, FontStyle.Regular),
                ForeColor = ColorTranslator.FromHtml("#5D8AA8"),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label pVlbl4 = new Label
            {
                Location = new Point(730, 260),
                Size = new Size(250, 40),
                Text = "بـــطـــن",
                Font = new Font("pt bold heading", 18, FontStyle.Regular),
                ForeColor = ColorTranslator.FromHtml("#D4A373"),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label pVlbl5 = new Label
            {
                Location = new Point(440, 260),
                Size = new Size(350, 40),
                Text = "جــري مــعــدل",
                Font = new Font("pt bold heading", 18, FontStyle.Regular),
                ForeColor = ColorTranslator.FromHtml("#7FB77E"),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label pVlbl6 = new Label
            {
                Location = new Point(250, 260),
                Size = new Size(250, 40),
                Text = "عــقــلــة",
                Font = new Font("pt bold heading", 18, FontStyle.Regular),
                ForeColor = ColorTranslator.FromHtml("#A084CA"),
                TextAlign = ContentAlignment.MiddleCenter
            };


            dayBx = CreateSearchBox(1550, 135, 90, 14, " يوم ",fitnessPnl);
            monthBx =  CreateSearchBox(1450, 135, 90, 14, " شهر ", fitnessPnl);
            yearBx =  CreateSearchBox(1350, 135, 90, 14, " سنة", fitnessPnl);

            //
            imgColFit = CreateImgGridView("درجة", "Rank");
            fitDGV = CreateDataGridView(70, 300, 1770, 630, fitnessPnl);
            fitDGV.AllowUserToAddRows = false;
            fitDGV.ReadOnly = true;
            fitDGV.Columns.Add("Numbering", "م");
            fitDGV.Columns.Add(imgColFit);
            fitDGV.Columns.Add("Name", "الاسـم");

            fitDGV.Columns.Add("1Count", "عدد");
            fitDGV.Columns.Add("1Percent", "نسبة");

            fitDGV.Columns.Add("2Count", "عدد");
            fitDGV.Columns.Add("2Percent", "نسبة");

            fitDGV.Columns.Add("3Count", "عدد");
            fitDGV.Columns.Add("3Percent", "نسبة");

            fitDGV.Columns.Add("4Count", "عدد");
            fitDGV.Columns.Add("4Percent", "نسبة");


            fitDGV.Columns.Add("TotalPercent", "النسبة الكلية");

            fitDGV.Columns.Add("date", "dt");
            fitDGV.Columns["date"].Visible = false;

            fitDGV.Columns.Add("unit", "uni");
            fitDGV.Columns["date"].Visible = false;



            // When building the columns
            //fitDGV.Columns.Add("PersonID", "PersonID");


            // control width
            fitDGV.Columns["Numbering"].Width = 50;
            fitDGV.Columns["Rank"].Width = 120;
            fitDGV.Columns["Name"].Width = 450;
            fitDGV.Columns["1Count"].Width = 120;
            fitDGV.Columns["1Percent"].Width = 120;
            fitDGV.Columns["2Count"].Width = 120;
            fitDGV.Columns["2Percent"].Width = 120;
            fitDGV.Columns["3Count"].Width = 120;
            fitDGV.Columns["3Percent"].Width = 120;
            fitDGV.Columns["4Count"].Width = 120;
            fitDGV.Columns["4Percent"].Width = 120;
            fitDGV.Columns["TotalPercent"].Width = 180;
            //---------------------------------------

            // control font
            fitDGV.ColumnHeadersDefaultCellStyle.Font = new Font("PT Bold Heading", 14);
            fitDGV.DefaultCellStyle.Font = new Font("Segoe UI", 14, FontStyle.Regular);
            //---------------------------------------

            // control height
            fitDGV.ColumnHeadersHeight = 50;
            fitDGV.RowTemplate.Height = 40; // Applies to all rows
            fitDGV.AllowUserToResizeColumns = false;
            fitDGV.AllowUserToResizeRows = false;
            fitDGV.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            fitDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            fitDGV.EnableHeadersVisualStyles = false;
            
            fitDGV.RowHeadersWidth = 5;

            fitDGV.EnableHeadersVisualStyles = false;
            fitDGV.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            //fitDGV.ColumnHeadersDefaultCellStyle.BackColor = Color.LightGray;
            fitDGV.Columns[3].HeaderCell.Style.BackColor = ColorTranslator.FromHtml("#5D8AA8");
            fitDGV.Columns[4].HeaderCell.Style.BackColor = ColorTranslator.FromHtml("#5D8AA8");
            fitDGV.Columns[3].DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#5D8AA8");
            fitDGV.Columns[4].DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#5D8AA8");

            fitDGV.Columns[5].HeaderCell.Style.BackColor = ColorTranslator.FromHtml("#D4A373");
            fitDGV.Columns[6].HeaderCell.Style.BackColor = ColorTranslator.FromHtml("#D4A373");
            fitDGV.Columns[5].DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#D4A373");
            fitDGV.Columns[6].DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#D4A373");

            fitDGV.Columns[7].HeaderCell.Style.BackColor = ColorTranslator.FromHtml("#7FB77E");
            fitDGV.Columns[8].HeaderCell.Style.BackColor = ColorTranslator.FromHtml("#7FB77E");
            fitDGV.Columns[7].DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#7FB77E");
            fitDGV.Columns[8].DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#7FB77E");

            fitDGV.Columns[9].HeaderCell.Style.BackColor = ColorTranslator.FromHtml("#A084CA");
            fitDGV.Columns[10].HeaderCell.Style.BackColor = ColorTranslator.FromHtml("#A084CA");
            fitDGV.Columns[9].DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#A084CA");
            fitDGV.Columns[10].DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#A084CA");

            fitDGV.DefaultCellStyle.SelectionBackColor = fitDGV.DefaultCellStyle.BackColor;
            fitDGV.DefaultCellStyle.SelectionForeColor = fitDGV.DefaultCellStyle.ForeColor;
            fitDGV.ClearSelection();

            LoadFitData();
            ShowClosestPastTest();

            fitnessPnl.Controls.Add(pVlbl1);
            fitnessPnl.Controls.Add(pVlbl2);
            fitnessPnl.Controls.Add(pVlbl3);
            fitnessPnl.Controls.Add(pVlbl4);
            fitnessPnl.Controls.Add(pVlbl5);
            fitnessPnl.Controls.Add(pVlbl6);
            this.Controls.Add(fitnessPnl);
        }

      


        // homeView Methods
        private void CreateHeadLbl(int xLoc, int yLoc, int xSize, int ySize, string lbl, Panel pnl, int fontSize)
        {
            Label lable6 = new Label
            {
                Location = new Point(xLoc, yLoc),
                AutoSize = true,
                Text = $"{lbl}",
                Font = new Font("PT Bold Heading", fontSize),
                ForeColor = Color.Black,
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnl.Controls.Add(lable6);
        }
        private void CreateMgLbl(int xLoc, int yLoc)
        {
            Label lable7 = new Label
            {
                Location = new Point(xLoc, yLoc),
                AutoSize = true,
                Text = "المـجـمـوعـة",
                Font = new Font("PT Bold Heading", 32),
                ForeColor = Color.MidnightBlue,
                TextAlign = ContentAlignment.MiddleCenter
            };

            homePanel.Controls.Add(lable7);
        }
        private void CreateKtLbl(int xLoc, int yLoc)
        {
            Label lable8 = new Label
            {
                Location = new Point(xLoc, yLoc),
                AutoSize = true,
                Text = "الـكـتـيـبـة",
                Font = new Font("PT Bold Heading", 28),
                ForeColor = Color.Red,
                TextAlign = ContentAlignment.MiddleCenter
            };

            homePanel.Controls.Add(lable8);
        }
        private void CreateMsLbl(int xLoc, int yLoc)
        {
            Label lable9 = new Label
            {
                Location = new Point(xLoc, yLoc),
                AutoSize = true,
                Text = "الـمـسـتـودع",
                Font = new Font("PT Bold Heading", 28),
                ForeColor = Color.ForestGreen,
                TextAlign = ContentAlignment.MiddleCenter
            };

            homePanel.Controls.Add(lable9);
        }

        private void CreateMgDoughnutChart(Panel pnl, double total, double totalExist, int xLoc, int yLoc, int size, string radius, int legFntSize, int annotationFntSize, string annotationTxt, Color existClr, string wordFilter, string unit)
        {
            // Check for no data
            bool noData = total <= 0 || totalExist <= 0;
            if (noData)
            {
                total = 1;       // tiny value so chart renders
                totalExist = 0;  // zero slice for "exist"
            }

            // Create chart
            var chart = new Chart
            {
                Size = new Size(size, size),
                Location = new Point(xLoc, yLoc)
            };

            chart.ChartAreas.Add(new ChartArea());

            // Create doughnut series
            var series = new Series("Results")
            {
                ChartType = SeriesChartType.Doughnut,
                IsValueShownAsLabel = true,
                Font = new Font("Segoe UI", 14, FontStyle.Bold)
            };
            series["DoughnutRadius"] = radius;

            // Add slices
            double totalExistPercent = (totalExist / total) * 100;
            var existPoint = series.Points.AddXY("الموجـود", totalExist);
            series.Points[existPoint].Color = existClr;
            series.Points[existPoint].LabelForeColor = Color.White;
            series.Points[existPoint].LegendText = $"{(int)Math.Round(totalExistPercent)}% الموجـود";

            int totalNonExist = (int)(total - totalExist);
            double totalNonExistPercent = (totalNonExist / total) * 100;
            var nonExistPoint = series.Points.AddXY("الخـوارج", totalNonExist);
            series.Points[nonExistPoint].Color = Color.Gray;
            series.Points[nonExistPoint].LabelForeColor = Color.White;
            series.Points[nonExistPoint].LegendText = $"{(int)Math.Round(totalNonExistPercent)}% الخـوارج";

            chart.Series.Add(series);

            // Legend
            var legend = new Legend
            {
                Docking = Docking.Bottom,
                Alignment = StringAlignment.Center,
                Font = new Font("Segoe UI", legFntSize, FontStyle.Bold)
            };
            chart.Legends.Add(legend);

            // Center annotation
            var annotation = new TextAnnotation
            {
                Text = noData ? "لا توجد بيانات" : $" {total} : {annotationTxt}",
                Font = new Font("Segoe UI", annotationFntSize, FontStyle.Bold),
                ForeColor = Color.Black,
                AnchorX = 50,
                AnchorY = 43
            };
            chart.Annotations.Add(annotation);

            chart.MouseClick += (s, e) =>
            {
                Chart_MouseClick(s, e, "الموجـود", wordFilter, unit);
            };

            // Add chart without clearing other controls
            pnl.Controls.Add(chart);
        }


        private void CreateSuccessRateChartFit(Panel pnl, double unitAverageSuccessPercent, int xLoc, int yLoc, int size, string radius, int legFntSize, int annotationFntSize, Color existClr)
        {
            // 🔹 Ensure percentage is valid
            if (unitAverageSuccessPercent < 0) unitAverageSuccessPercent = 0;
            if (unitAverageSuccessPercent > 100) unitAverageSuccessPercent = 100;

            double successValue = unitAverageSuccessPercent;
            double failValue = 100 - unitAverageSuccessPercent;

            // Handle case when there are no tests
            if (unitAverageSuccessPercent <= 0)
            {
                successValue = 0.1; // a tiny value so chart still draws
                failValue = 0.1;
            }


            // 🔹 Create chart
            var chart = new Chart
            {
                Size = new Size(size, size),
                Location = new Point(xLoc, yLoc),
                BackColor = Color.Transparent
            };

            var chartArea = new ChartArea { BackColor = Color.Transparent };
            chart.ChartAreas.Add(chartArea);

            var series = new Series("Results")
            {
                ChartType = SeriesChartType.Doughnut,
                IsValueShownAsLabel = false, // 🔹 Disable labels inside slices
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            };
            series["DoughnutRadius"] = radius;

            // 🔹 Success point
            var successPoint = series.Points.AddXY("نجاح", successValue);
            series.Points[successPoint].Color = existClr;
            series.Points[successPoint].Label = $"{(int)Math.Round(successValue)}%";
            series.Points[successPoint].LegendText = $"{(int)Math.Round(successValue)}% متوسـط النـجـاح";

            // 🔹 Fail point
            var failPoint = series.Points.AddXY("فشل", failValue);
            series.Points[failPoint].Color = Color.White;
            series.Points[failPoint].Label =  " ";
            //series.Points[failPoint].LegendText = $"{(int)Math.Round(failValue)}% متوسـط الفـشـل";

            chart.Series.Add(series);

            // 🔹 Legend
            var legend = new Legend
            {
                Docking = Docking.Bottom,
                Alignment = StringAlignment.Center,
                Font = new Font("Segoe UI", legFntSize, FontStyle.Bold)
            };
            chart.Legends.Add(legend);

            // 🔹 Annotation in center
            var annotation = new TextAnnotation
            {
                Text = unitAverageSuccessPercent <= 0 ? "لا توجد بيانات" : "متوسط النجاح",
                Font = new Font("Segoe UI", annotationFntSize, FontStyle.Bold),
                ForeColor = Color.Black,
                AnchorX = 50,
                AnchorY = 44,
                Alignment = ContentAlignment.MiddleCenter
            };
            chart.Annotations.Add(annotation);


            pnl.Controls.Add(chart);
        }


        private void CreateSuccessRateChartShoot(Panel pnl, double unitAverageSuccessPercent, int xLoc, int yLoc, int size, string radius, int legFntSize, int annotationFntSize, Color existClr)
        {
            // 🔹 Ensure percentage is valid
            if (unitAverageSuccessPercent < 0) unitAverageSuccessPercent = 0;
            if (unitAverageSuccessPercent > 100) unitAverageSuccessPercent = 100;

            double successValue = unitAverageSuccessPercent;
            double failValue = 100 - unitAverageSuccessPercent;

            // Handle case when there are no tests
            if (unitAverageSuccessPercent <= 0)
            {
                successValue = 0.1; // a tiny value so chart still draws
                failValue = 0.1;
            }


            // 🔹 Create chart
            var chart = new Chart
            {
                Size = new Size(size, size),
                Location = new Point(xLoc, yLoc),
                BackColor = Color.Transparent
            };

            var chartArea = new ChartArea { BackColor = Color.Transparent };
            chart.ChartAreas.Add(chartArea);

            var series = new Series("Results")
            {
                ChartType = SeriesChartType.Doughnut,
                IsValueShownAsLabel = false, // 🔹 Disable labels inside slices
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            };
            series["DoughnutRadius"] = radius;

            // 🔹 Success point
            var successPoint = series.Points.AddXY("نجاح", successValue);
            series.Points[successPoint].Color = existClr;
            series.Points[successPoint].Label = $"{(int)Math.Round(successValue)}%";
            series.Points[successPoint].LegendText = $"{(int)Math.Round(successValue)}% متوسـط النـجـاح";

            // 🔹 Fail point
            var failPoint = series.Points.AddXY("فشل", failValue);
            series.Points[failPoint].Color = Color.White;
            series.Points[failPoint].Label = " ";
            //series.Points[failPoint].LegendText = $"{(int)Math.Round(failValue)}% متوسـط الفـشـل";



            chart.Series.Add(series);

            // 🔹 Legend
            var legend = new Legend
            {
                Docking = Docking.Bottom,
                Alignment = StringAlignment.Center,
                Font = new Font("Segoe UI", legFntSize, FontStyle.Bold)
            };
            chart.Legends.Add(legend);

            // 🔹 Annotation in center
            var annotation = new TextAnnotation
            {
                Text = unitAverageSuccessPercent <= 0 ? "لا توجد بيانات" : "متوسط النجاح",
                Font = new Font("Segoe UI", annotationFntSize, FontStyle.Bold),
                ForeColor = Color.Black, 
                AnchorX = 50,
                AnchorY = 44,
                Alignment = ContentAlignment.MiddleCenter
            };
            chart.Annotations.Add(annotation);

            
            pnl.Controls.Add(chart);
        }


        private void CreateKtDoughnutChart(Panel pnl, double total, double totalExist, int xLoc, int yLoc, int size, string radius, int legFntSize, int annotationFntSize)
        {

            var chart = new Chart
            {
                Size = new Size(300, 350),
                Location = new Point(xLoc, yLoc)
            };


            var chartArea = new ChartArea();
            chart.ChartAreas.Add(chartArea);


            var series = new Series("Results")
            {
                ChartType = SeriesChartType.Doughnut,
                IsValueShownAsLabel = true,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
            };


            series["DoughnutRadius"] = "35";

            double totalExistPrecent = ((totalExist / total) * 100);
            var existPoint = series.Points.AddXY("الموجـود", totalExist);
            series.Points[existPoint].Color = Color.Red;
            series.Points[existPoint].LabelForeColor = Color.White;
            series.Points[existPoint].LegendText = $"{(int)Math.Round(totalExistPrecent)}% الموجـود";

            int totalNonExist = (int)(total - totalExist);
            double totalNonExistPrecent = ((totalNonExist / total) * 100);
            var nonExistPoint = series.Points.AddXY("الخـوارج", (total - totalExist));
            series.Points[nonExistPoint].Color = Color.Gray;
            series.Points[nonExistPoint].LabelForeColor = Color.White;
            series.Points[nonExistPoint].LegendText = $"{(int)Math.Round(totalNonExistPrecent)}% الخـوارج";



            chart.Series.Add(series);


            var legend = new Legend
            {
                Docking = Docking.Bottom,
                Alignment = StringAlignment.Center,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
            };
            chart.Legends.Add(legend);


            var annotation = new TextAnnotation
            {
                Text = $" {total}  : القـوة",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.Black,
                AnchorX = 50,
                AnchorY = 43
            };
            chart.Annotations.Add(annotation);

            chart.MouseClick += (s, e) =>
            {
                Chart_MouseClick(s, e, "الموجـود", "الكتيبة", "الـكـتـيـبـة");
            };


            pnl.Controls.Add(chart);
        }
        private void CreateMsDoughnutChart(Panel pnl, double total, double totalExist, int xLoc, int yLoc, int size, string radius, int legFntSize, int annotationFntSize)
        {

            var chart = new Chart
            {
                Size = new Size(300, 350),
                Location = new Point(xLoc, yLoc)
            };


            var chartArea = new ChartArea();
            chart.ChartAreas.Add(chartArea);


            var series = new Series("Results")
            {
                ChartType = SeriesChartType.Doughnut,
                IsValueShownAsLabel = true,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
            };


            series["DoughnutRadius"] = "35";

            double totalExistPrecent = ((totalExist / total) * 100);
            var existPoint = series.Points.AddXY("الموجـود", totalExist);
            series.Points[existPoint].Color = Color.ForestGreen;
            series.Points[existPoint].LabelForeColor = Color.White;
            series.Points[existPoint].LegendText = $"{(int)Math.Round(totalExistPrecent)}% الموجـود";


            int totalNonExist = (int)(total - totalExist);
            double totalNonExistPrecent = ((totalNonExist / total) * 100);
            var nonExistPoint = series.Points.AddXY("الخـوارج", totalNonExist);
            series.Points[nonExistPoint].Color = Color.Gray;
            series.Points[nonExistPoint].LabelForeColor = Color.White;
            series.Points[nonExistPoint].LegendText = $"{(int)Math.Round(totalNonExistPrecent)}% الخـوارج";



            chart.Series.Add(series);


            var legend = new Legend
            {
                Docking = Docking.Bottom,
                Alignment = StringAlignment.Center,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
            };
            chart.Legends.Add(legend);


            var annotation = new TextAnnotation
            {
                Text = $" {total}  : القـوة",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.Black,
                AnchorX = 50,
                AnchorY = 43
            };
            chart.Annotations.Add(annotation);

            chart.MouseClick += (s, e) =>
            {
                Chart_MouseClick(s, e, "الموجـود", "المستودع", "الـمـسـتـودع");
            };


            pnl.Controls.Add(chart);
        }


        private void Chart_MouseClick(object sender, MouseEventArgs e, string legendLbl, string wordFilter,string unitAr)
        {
            Chart chart = sender as Chart;

            // Detect click location
            HitTestResult result = chart.HitTest(e.X, e.Y);

            if (result.ChartElementType == ChartElementType.DataPoint || result.ChartElementType == ChartElementType.DataPointLabel)
            {
                int pointIndex = result.PointIndex;
                DataPoint point = chart.Series[0].Points[pointIndex];

                HandlePointClick(point.AxisLabel);

                // ناخد الاسم من الـ Legend
                string legendLabel = point.AxisLabel; // أو point.LegendText لو انت مخصصه

                if (legendLabel == legendLbl)
                {
                    //MessageBox.Show("تم النقر على الموجـود");
                    existPeople exist = new existPeople(wordFilter, unitAr);
                    exist.ShowDialog();
                }
                else if (legendLabel == "الخـوارج")
                {
                    //MessageBox.Show("تم النقر على الخـوارج");
                    nonExistPeople nonExist = new nonExistPeople(wordFilter, unitAr);
                    nonExist.ShowDialog();
                    
                }
            }
        }

        private void HandlePointClick(string label)
        {
            if (label == "موجود")
            {
                //new FormExist().Show();
                MessageBox.Show("تم النقر على الموجـود");
            }
            else if (label == "غير موجود")
            {
                //new FormNotExist().Show();
                MessageBox.Show("تم النقر على الخـوارج");
            }
        }



        //private Panel CreateRoundedPanel(string title, Panel parentPanel, int xLoc , int yLoc,int width = 200, int height = 100, int cornerRadius = 20, Color? backColor = null)
        //{
        //    // Create inner panel
        //    Panel panel = new Panel();
        //    panel.Size = new Size(width, height);
        //    panel.Location = new Point(xLoc, yLoc); // Example location, adjust as needed
        //    panel.BackColor = Color.Transparent; // Transparent because we'll draw the background manually
        //    //panel.DoubleBuffered = true; // Reduce flicker

        //    // Paint event to draw smooth rounded background
        //    panel.Paint += (s, e) =>
        //    {
        //        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        //        using (GraphicsPath path = new GraphicsPath())
        //        using (SolidBrush brush = new SolidBrush(backColor ?? Color.LightGray))
        //        {
        //            int radius = cornerRadius;

        //            path.AddArc(0, 0, radius, radius, 180, 90);
        //            path.AddArc(width - radius, 0, radius, radius, 270, 90);
        //            path.AddArc(width - radius, height - radius, radius, radius, 0, 90);
        //            path.AddArc(0, height - radius, radius, radius, 90, 90);
        //            path.CloseAllFigures();

        //            e.Graphics.FillPath(brush, path);
        //        }
        //    };

        //    // Add a label inside the panel
        //    Label lbl = new Label();
        //    lbl.Text = title;
        //    lbl.AutoSize = true;
        //    lbl.Location = new Point(lbl.Width / 2, lbl.Height /2 );
        //    lbl.Font = new Font("Segoe UI", 14, FontStyle.Bold);
        //    panel.Controls.Add(lbl);

        //    // Add the panel to the parent container
        //    parentPanel.Controls.Add(panel);

        //    return panel;
        //}


        // -------------------

        // PeopleView Methods


        private Panel CreateRoundedPanel( Panel parentPanel,int xLoc, int yLoc,int width = 200,int height = 100,int cornerRadius = 20, Color? initialColor = null)
        {
            // Create inner panel
            Panel panel = new Panel();
            panel.Size = new Size(width, height);
            panel.Location = new Point(xLoc, yLoc);
            panel.BackColor = Color.Transparent;
            //panel.DoubleBuffered = true;
            //panel.ResizeRedraw = true;

            // Store current color in Tag
            panel.Tag = initialColor ?? Color.LightGray;

            // Paint event to draw rounded panel
            panel.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                Color currentColor = (Color)panel.Tag;

                using (GraphicsPath path = new GraphicsPath())
                using (SolidBrush brush = new SolidBrush(currentColor))
                {
                    int r = cornerRadius;
                    int w = panel.Width;
                    int h = panel.Height;

                    path.AddArc(0, 0, r, r, 180, 90);
                    path.AddArc(w - r, 0, r, r, 270, 90);
                    path.AddArc(w - r, h - r, r, r, 0, 90);
                    path.AddArc(0, h - r, r, r, 90, 90);
                    path.CloseAllFigures();

                    e.Graphics.FillPath(brush, path);
                }
            };





            // Add the panel to the parent container
            parentPanel.Controls.Add(panel);

            return panel;
        }

        private Label CreatePanelLbls(string txt,Panel pnl,int xLoc,int yLoc,string fntName,int fntSize,FontStyle fntStyle, Color fntColor ) 
        {
            Label lbl  = new Label();

            lbl.Text = txt;
            lbl.AutoSize = true;
            lbl.ForeColor = fntColor;
            lbl.Location = new Point(xLoc, yLoc);
            lbl.Font = new Font(fntName, fntSize,fntStyle);

            pnl.Controls.Add(lbl);
            return lbl;
        }

        private Label CreateGreetingLbl(string txt, Panel pnl, int xLoc, int yLoc, string fntName, int fntSize, FontStyle fntStyle, Color fntColor)
        {
            Panel slidingPnl = new Panel
            {
                Size = new Size(500, 50),
                Location = new Point(1380, 22),
                BackColor = Color.Transparent
            };

            Label lblSliding = new Label
            {
                Text = $"اهلا بك في {GlobalVars.activeUnitName}",         // Your text here
                AutoSize = true,              // Let label size itself
                Font = new Font("PT Bold Heading", 19),
                
                //Location = new Point(250, 7), // Start position
                ForeColor = Color.SteelBlue,
                RightToLeft = RightToLeft.Yes
            };

            slidingPnl.Controls.Add(lblSliding);
            homePanel.Controls.Add(slidingPnl);
            return lblSliding;
        }

        private void CreateSuperView() 
        {

            //GlobalVars globalVars = new GlobalVars();

            //Panel slidingPnl = new Panel
            //{
            //    Size = new Size(this.Width, 50),
            //    Location = new Point(0, 22),
            //    BackColor = ColorTranslator.FromHtml("#f2f1f6")
            //};

            
            //Panel p1 = CreateRoundedPanel(slidingPnl, 1730, 5, 150, 40, 15, Color.White);
            //Label lbl1 = CreatePanelLbls("إدارة الوقود", p1, 25, 6, "Segoe UI", 14,FontStyle.Bold,Color.SteelBlue);
            //Panel p2 = CreateRoundedPanel(slidingPnl, 1460, 5, 250, 40, 15, Color.White);
            //Label lbl2 = CreatePanelLbls("المجموعة الأولي إمداد وقود", p2, 15, 6, "Segoe UI", 14, FontStyle.Bold, Color.SteelBlue);
            //Panel p3 = CreateRoundedPanel(slidingPnl, 1170, 5, 270, 40, 15, Color.White);
            //Label lbl3 = CreatePanelLbls("ورشة معدات الوقود الرئيسية", p3, 15, 6, "Segoe UI", 14, FontStyle.Bold, Color.SteelBlue);

            ////default case
            //p1.Tag = Color.SteelBlue;
            //lbl1.ForeColor = Color.White;
            //p1.Invalidate();
            ////

            //p1.Click += (s, e) => 
            //{
            //    p2Container.Visible = false;
            //    p3Container.Visible = false;
            //    CreateP1View(true);

            //    ClickEventsHelper(p1, p2, p3, lbl1, lbl2, lbl3);
            //};
            //lbl1.Click += (s, e) => 
            //{
            //    p2Container.Visible = false;
            //    p3Container.Visible = false;
            //    CreateP1View(true);

            //    ClickEventsHelper(p1, p2, p3, lbl1, lbl2, lbl3);
            //};



            //p2.Click += (s, e) =>
            //{
            //    p1Container.Visible = false;
            //    p3Container.Visible = false;
            //    CreateP2View(true);


            //    ClickEventsHelper(p2, p1, p3, lbl2, lbl1, lbl3);

            //};
            //lbl2.Click += (s, e) =>
            //{
            //    p1Container.Visible = false;
            //    p3Container.Visible = false;
            //    CreateP2View(true);


            //    ClickEventsHelper(p2, p1, p3, lbl2, lbl1, lbl3);
            //};



            //p3.Click += (s, e) =>
            //{
            //    p1Container.Visible = false;
            //    p2Container.Visible = false;
            //    CreateP3View(true);
                

            //    ClickEventsHelper(p3, p1, p2, lbl3, lbl2, lbl1);
            //};
            //lbl3.Click += (s, e) =>
            //{
            //    p1Container.Visible = false;
            //    p2Container.Visible = false;
            //    CreateP3View(true);


            //    ClickEventsHelper(p3, p1, p2, lbl3, lbl2, lbl1);
            //};



            if (GlobalVars.userRole == "super")
            {
                
                CreateP1View(true);
                Label greetingLbl = CreateGreetingLbl($"أهــلاً بــك فـي {GlobalVars.activeUnitName}", homePanel, 800, 10, "PT Bold Heading", 20, FontStyle.Regular, Color.SteelBlue);
                var btn = CreateModernButton(
    text: "اخـتـر الـوحـدة",
    width: 150,
    height: 40,
    location: new Point(1200, 30),
    normalColor: Color.FromArgb(52, 152, 219),
                  hoverColor: Color.FromArgb(41, 128, 185),
                  pressedColor: Color.FromArgb(31, 97, 141),
    onClick: (s, e) =>
    {
        this.Dispose();
        ResetGlobalVars();
        Units units = new Units();
        units.ShowDialog();
    }
);
                homePanel.Controls.Add(btn);
                //homePanel.Controls.Add(slidingPnl);
                //slidingPnl.Controls.Add(p1);
                //slidingPnl.Controls.Add(p2);
                //slidingPnl.Controls.Add(p3);
            }
            else if (GlobalVars.userRole == "commander")
            {
                CreateFirstView(GlobalVars.activeCode);
                //Label greetingLbl = CreatePanelLbls($"أهــلاً بــك فـي {GlobalVars.activeUnitName}", homePanel, homePanel.Width / 2, 25, "PT Bold Heading", 20, FontStyle.Regular, Color.SteelBlue);
            }



            homePanel.Controls.Add(p1Container);
            homePanel.Controls.Add(p2Container);
            homePanel.Controls.Add(p3Container);
           
        }

        private void ResetGlobalVars()
        {
            GlobalVars.unitTotal = 0;
            GlobalVars.unitTotalExist = 0;
            GlobalVars.unitTotalA = 0;
            GlobalVars.unitTotalExistA = 0;
            GlobalVars.unitTotalB = 0;
            GlobalVars.unitTotalExistB = 0;
            GlobalVars.unitTotalC = 0;
            GlobalVars.unitTotalExistC = 0;
            GlobalVars.mgTot = 0;
            GlobalVars.ktTot = 0;
            GlobalVars.msTot = 0;
            GlobalVars.mgExi = 0;
            GlobalVars.ktExi = 0;
            GlobalVars.msExi = 0;
            GlobalVars.mgAbs = 0;
            GlobalVars.ktAbs = 0;
            GlobalVars.msAbs = 0;


        }

        private void CreateFirstView(string id)
        {
            //ResetGlobalVars();
            //GlobalVars.activeIndex = unitId;
            LoadStats(id);

            p1Container.Size = new Size(homePanel.Width, homePanel.Height);
            p1Container.Location = new Point(0, 20);
            p1Container.BackColor = Color.Transparent;

            CreateStatPnl(p1Container);
            //CreateThingsPnl(p1Container);
            CreateShootPnl(p1Container);
            CreateFitPnl(p1Container);
            CreateBreaksPnl(p1Container);
        }

        private void CreateP1View(bool isVisible)
        {
            //ResetGlobalVars();
            LoadStats(GlobalVars.activeCode);

            p1Container.Size = new Size(homePanel.Width, homePanel.Height);
            p1Container.Location = new Point(0, 75);
            p1Container.BackColor = Color.Transparent;
            p1Container.Visible = isVisible;

            CreateStatPnl(p1Container);
            CreateThingsPnl(p1Container);
            CreateShootPnl(p1Container);
            CreateFitPnl(p1Container);
        }

        private void CreateP2View(bool isVisible)
        {
            ResetGlobalVars();
            GlobalVars.activeIndex = 2;
            LoadStats(GlobalVars.activeCode);

            p2Container.Size = new Size(homePanel.Width, homePanel.Height);
            p2Container.Location = new Point(0, 75);
            p2Container.BackColor = Color.Transparent;
            p2Container.Visible = isVisible;

            CreateStatPnl(p2Container);
            CreateThingsPnl(p2Container);
            CreateShootPnl(p2Container);
            CreateFitPnl(p2Container);
        }

        private void CreateP3View(bool isVisible)
        {
            ResetGlobalVars();
            GlobalVars.activeIndex = 3;
            LoadStats(GlobalVars.activeCode);

            p3Container.Size = new Size(homePanel.Width, homePanel.Height);
            p3Container.Location = new Point(0, 75);
            p3Container.BackColor = Color.Transparent;
            p3Container.Visible = isVisible;

            CreateStatPnl(p3Container);
            CreateThingsPnl(p3Container);
            CreateShootPnl(p3Container);
            CreateFitPnl(p3Container);
        }


        private void CreateCommanderView()
        {
            //// HomeView Content
            //int screenWidth = this.Width;
            //int screenHeight = this.Height;
            //int mgLbl = screenWidth - 400;
            //int ktLbl = mgLbl - screenWidth / 3; // /3 for equal spacing
            //int msLbl = ktLbl - screenWidth / 3;
            //int mgChartPosition = screenWidth - 450; //300 for borders == 1366 - 300 = 1066
            //int ktChartPosition = mgChartPosition - screenWidth / 3; // /3 for equal spacing 
            //int msChartPosition = ktChartPosition - screenWidth / 3;

            //int screenWdth = screenWidth - 615; // 615 is the width of the header label
            ////CreateHeadLbl(screenWdth / 2, 10, 615, 100, "قـوة المجموعـة الأولـي إمـداد وقـود ووحداتهـا الفرعيـة", homePanel,);
            //CreateHeadLbl(450, 30, 950, 100, "قــوة المجمـوعـة الأولـي إمـداد وقـود ووحـداتهـا الفـرعيـة", homePanel, 38);

            //CreateMgLbl(mgLbl, 200);
            //CreateMgDoughnutChart(_totals.mgTotal, _totals.mgExist, mgChartPosition, 300);

            //CreateKtLbl(ktLbl, 200);
            //CreateKtDoughnutChart(_totals.ktTotal, _totals.ktExist, ktChartPosition, 300);

            //CreateMsLbl(msLbl, 200);
            //CreateMsDoughnutChart(_totals.msTotal, _totals.msExist, msChartPosition, 300);
        }


        private void ClickEventsHelper(Panel activePnl,Panel pnl2,Panel pnl3,Label activeLbl, Label lbl2, Label lbl3)
        {
            activePnl.Tag = Color.SteelBlue;
            activePnl.Invalidate();
            activeLbl.ForeColor = Color.White;

            pnl2.Tag = Color.White;
            pnl2.Invalidate();
            lbl2.ForeColor = Color.SteelBlue;

            pnl3.Tag = Color.White;
            pnl3.Invalidate();
            lbl3.ForeColor = Color.SteelBlue;
        }


        private void CreateUiElements() 
        {
          

        }
       
        //

        private void CreateStatPnl(Panel pnel)
        {
            Panel statPnl = CreateRoundedPanel(pnel, 840, 20, 1050, 380, 20, Color.White);
            Label lbl = CreatePanelLbls("قـوة الـوحـدة", statPnl, 860, 5, "PT Bold Heading", 22, FontStyle.Regular, Color.Black);

            if (GlobalVars.activeUnitName.Contains("المجموعة") || GlobalVars.activeUnitName.Contains("المجموعه"))
            {
                CreateMgDoughnutChart(statPnl,GlobalVars.mgTot + GlobalVars.msTot + GlobalVars.ktTot, GlobalVars.mgExi + GlobalVars.msExi + GlobalVars.ktExi, 760, 65, 320, "35", 12, 14, "القوة", Color.SteelBlue, "","");
                CreateMgDoughnutChart(statPnl, GlobalVars.mgTot, GlobalVars.mgExi, 510, 90, 290, "35", 12, 13, "المجموعة", ColorTranslator.FromHtml("#bf9b30"), "", "المجموعة");
                CreateMgDoughnutChart(statPnl, GlobalVars.ktTot, GlobalVars.ktExi, 260, 90, 290, "35", 12, 13, "الكتيبة", ColorTranslator.FromHtml("#4A7537"), "", "الكتيبة");
                CreateMgDoughnutChart(statPnl, GlobalVars.msTot, GlobalVars.msExi, 10, 90, 290, "35", 12, 13, "المستودع", ColorTranslator.FromHtml("#c3b091"), "", "المستودع");
            } 
            else
            {
                CreateMgDoughnutChart(statPnl, GlobalVars.unitTotal, GlobalVars.unitTotalExist, 760, 65, 320, "35", 12, 14, "القوة", Color.SteelBlue, "", "");
                CreateMgDoughnutChart(statPnl, GlobalVars.unitTotalA, GlobalVars.unitTotalExistA, 510, 90, 290, "35", 12, 13, "قوة الضباط", ColorTranslator.FromHtml("#bf9b30"), "ضباط", "");
                CreateMgDoughnutChart(statPnl, GlobalVars.unitTotalB, GlobalVars.unitTotalExistB, 260, 90, 290, "35", 12, 13, "قوة الصف", ColorTranslator.FromHtml("#4A7537"), "صف", "");
                CreateMgDoughnutChart(statPnl, GlobalVars.unitTotalC, GlobalVars.unitTotalExistC, 10, 90, 290, "35", 12, 13, "قوة الجنود", ColorTranslator.FromHtml("#c3b091"), "جنود", "");
            }

               

            statPnl.Controls.Add(lbl);
        }

        //private void CreateStatPnl()
        //{
        //    p1Container.Controls.Add(BuildStatPnl());
        //    p2Container.Controls.Add(BuildStatPnl());
        //    p3Container.Controls.Add(BuildStatPnl());
        //}

        private void CreateThingsPnl(Panel pnel) 
        {
            Panel thingsPnl = CreateRoundedPanel(pnel, 840, 400, 1050, 450, 20, Color.White);
            Label thingsLbl = CreatePanelLbls("الحالات النفسية (المواقف الأسرية والعائلية)", thingsPnl, 550, 5, "PT Bold Heading", 22, FontStyle.Regular, Color.Black);

            //
            imgColMent = CreateImgGridView("درجة", "Rank");
            mentDGV = CreateDataGridView(10, 70, 1030, 360, thingsPnl);
            mentDGV.AllowUserToAddRows = false;
            mentDGV.ReadOnly = true;
            mentDGV.Columns.Add("Numbering", "م");
            mentDGV.Columns.Add(imgColMent);
            mentDGV.Columns.Add("Name", "الاسـم");
            mentDGV.Columns.Add("Level", "المستوي الثقافي");
            mentDGV.Columns.Add("Martial", "الحالة الاجتماعية");
            mentDGV.Columns.Add("Cause", "موقف الجندي");
            mentDGV.Columns.Add("Order", "الاجراء المنفذ من قائد الوحدة");




            // control width
            mentDGV.Columns["Numbering"].Width = 40;
            mentDGV.Columns["Rank"].Width = 50;
            mentDGV.Columns["Name"].Width = 250;
            mentDGV.Columns["Level"].Width = 85;
            mentDGV.Columns["Martial"].Width = 85;
            mentDGV.Columns["Cause"].Width = 248;
            mentDGV.Columns["Order"].Width = 248;
            //---------------------------------------

            // control font
            mentDGV.ColumnHeadersDefaultCellStyle.Font = new Font("PT Bold Heading", 14);
            mentDGV.DefaultCellStyle.Font = new Font("Segoe UI", 13, FontStyle.Regular);
            //---------------------------------------

            // control height
            mentDGV.ColumnHeadersHeight = 130;
            mentDGV.RowTemplate.Height = 40; // Applies to all rows
            mentDGV.AllowUserToResizeColumns = false;
            mentDGV.AllowUserToResizeRows = false;
            mentDGV.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            mentDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            mentDGV.EnableHeadersVisualStyles = false;

            mentDGV.RowHeadersWidth = 5;

            mentDGV.EnableHeadersVisualStyles = false;
            mentDGV.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            mentDGV.ColumnHeadersDefaultCellStyle.BackColor = Color.LightGray;

            // Make all cells wrap text
            mentDGV.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            // Optional: center text vertically (for nicer appearance)
            mentDGV.DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopLeft;

            // Make row height auto-size to fit content
            mentDGV.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            mentDGV.DefaultCellStyle.SelectionBackColor = mentDGV.DefaultCellStyle.BackColor;
            mentDGV.DefaultCellStyle.SelectionForeColor = mentDGV.DefaultCellStyle.ForeColor;
            mentDGV.ClearSelection();

            mentDGV.DefaultCellStyle.Padding = new Padding(0, 10, 0, 10);


            LoadPreMentalData();

            thingsPnl.Controls.Add(thingsLbl);
            thingsPnl.Controls.Add(mentDGV);
        }

       

        private void CreateShootPnl(Panel pnel) 
        {
            Panel shootPnl = CreateRoundedPanel(pnel, 980, 415, homePanel.Width /2 - 50, 500, 20, Color.White);
            Label shootLbl = CreatePanelLbls("الـرمـايـة", shootPnl, 770, 5, "PT Bold Heading", 22, FontStyle.Regular, Color.Black);

           
            CreateSuccessRateChartShoot(shootPnl, GlobalVars.unitAverageSuccessPercentSht, 0, 120, 250, "45", 11, 11, ColorTranslator.FromHtml("#c3b091"));


            imgColShoot = CreateImgGridView("درجة", "Rank");
            shootDGV = CreateDataGridView(250, 70, 630, 400, shootPnl);
            shootDGV.AllowUserToAddRows = false;
            shootDGV.ReadOnly = true;
            shootDGV.Columns.Add("Numbering", "م");
            shootDGV.Columns.Add(imgColShoot);
            shootDGV.Columns.Add("Name", "الاسـم");
            shootDGV.Columns.Add("Score", "النتيجة");
            shootDGV.Columns.Add("ScoreDescri", "النتيجة");
            shootDGV.Columns.Add("date", "تاريخ الاختبار");

            shootDGV.Columns["date"].Visible = false;
            shootDGV.Columns["Score"].Visible = false;
            // control width
            shootDGV.Columns["Numbering"].Width = 50;
            shootDGV.Columns["Rank"].Width = 100;
            shootDGV.Columns["Name"].Width = 305;
            shootDGV.Columns["Score"].Width = 120;
            shootDGV.Columns["ScoreDescri"].Width = 150;
            shootDGV.Columns["date"].Width = 110;
            //---------------------------------------

            // control font
            shootDGV.ColumnHeadersDefaultCellStyle.Font = new Font("PT Bold Heading", 14);
            shootDGV.DefaultCellStyle.Font = new Font("Segoe UI", 14, FontStyle.Regular);
            //---------------------------------------

            // control height
            shootDGV.ColumnHeadersHeight = 80;
            shootDGV.RowTemplate.Height = 40; // Applies to all rows
            shootDGV.AllowUserToResizeColumns = false;
            shootDGV.AllowUserToResizeRows = false;
            shootDGV.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            shootDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            shootDGV.EnableHeadersVisualStyles = false;

            shootDGV.RowHeadersWidth = 5;

            shootDGV.EnableHeadersVisualStyles = false;
            shootDGV.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            shootDGV.DefaultCellStyle.SelectionBackColor = shootDGV.DefaultCellStyle.BackColor;
            shootDGV.DefaultCellStyle.SelectionForeColor = shootDGV.DefaultCellStyle.ForeColor;
            shootDGV.ClearSelection();

            // Make all cells wrap text
            shootDGV.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            // Optional: center text vertically (for nicer appearance)
            shootDGV.DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopLeft;

            shootDGV.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            shootDGV.DefaultCellStyle.Padding = new Padding(0, 5, 0, 5);

            LoadPreShootData();

            if (shootDGV.Rows.Count > 0)
            {
                var btn = CreateModernButton(
    text: "عـرض التفـاصيـل",
    width: 150,
    height: 40,
    location: new Point(50, 70),
    normalColor: Color.FromArgb(52, 152, 219),
                  hoverColor: Color.FromArgb(41, 128, 185),
                  pressedColor: Color.FromArgb(31, 97, 141),
    onClick: (s, e) =>
    {
        ShootingTestsForm shootFrm = new ShootingTestsForm();
        shootFrm.ShowDialog();
    }
);

                shootPnl.Controls.Add(btn);
            }

            Label emptylbl = new Label
            {
                Location = new Point(150, 150),
                AutoSize = true,
                Text = "لا يــوجــد",
                Font = new Font("PT Bold Heading", 60, FontStyle.Bold),
                ForeColor = Color.Black,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter
            };

            if (shootDGV.Rows.Count == 0)
            {
                emptylbl.Visible = true;
            }
            else
            {
                emptylbl.Visible = false;
            }



            shootPnl.Controls.Add(shootLbl);
            shootPnl.Controls.Add(shootDGV);
            shootDGV.Controls.Add(emptylbl);

            //shootPnl.Controls.Add(emptylbl);shootPnl
        }

        private void CreateFitPnl(Panel pnel)
        {
            Panel fitPnl = CreateRoundedPanel(pnel, 10, 415, homePanel.Width/2, 500, 20, Color.White);
            Label fitLbl = CreatePanelLbls("اللـيـاقـة الـبـدنـيـة", fitPnl, 700, 5, "PT Bold Heading", 22, FontStyle.Regular, Color.Black);

            CreateSuccessRateChartFit(fitPnl,GlobalVars.unitAverageSuccessPercentFit, 0, 130, 250, "45", 11, 11, ColorTranslator.FromHtml("#c3b091"));

            //
            imgColFit = CreateImgGridView("درجة", "Rank");
            fitDGV = CreateDataGridView(250, 70, 680, 400, fitPnl);
            fitDGV.AllowUserToAddRows = false;
            fitDGV.ReadOnly = true;
            fitDGV.Columns.Add("Numbering", "م");
            fitDGV.Columns.Add(imgColFit);
            fitDGV.Columns.Add("Name", "الاسـم");
            fitDGV.Columns.Add("TotalPercent", "النسبة الكلية");

            fitDGV.Columns.Add("date", "تاريخ الاختبار");



            fitDGV.Columns["date"].Visible = false;

            // When building the columns
            //fitDGV.Columns.Add("PersonID", "PersonID");


            // control width
            fitDGV.Columns["Numbering"].Width = 50;
            fitDGV.Columns["Rank"].Width = 100;
            fitDGV.Columns["Name"].Width = 305;
            fitDGV.Columns["TotalPercent"].Width = 200;
            fitDGV.Columns["date"].Width = 110;
            //---------------------------------------

            // control font
            fitDGV.ColumnHeadersDefaultCellStyle.Font = new Font("PT Bold Heading", 14);
            fitDGV.DefaultCellStyle.Font = new Font("Segoe UI", 14, FontStyle.Regular);
            //---------------------------------------

            // control height
            fitDGV.ColumnHeadersHeight = 80;
            fitDGV.RowTemplate.Height = 40; // Applies to all rows
            fitDGV.AllowUserToResizeColumns = false;
            fitDGV.AllowUserToResizeRows = false;
            fitDGV.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            fitDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            fitDGV.EnableHeadersVisualStyles = false;

            fitDGV.RowHeadersWidth = 5;

            fitDGV.EnableHeadersVisualStyles = false;
            fitDGV.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            
            fitDGV.DefaultCellStyle.SelectionBackColor = fitDGV.DefaultCellStyle.BackColor;
            fitDGV.DefaultCellStyle.SelectionForeColor = fitDGV.DefaultCellStyle.ForeColor;
            fitDGV.ClearSelection();

            // Make all cells wrap text
            fitDGV.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            // Optional: center text vertically (for nicer appearance)
            fitDGV.DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopLeft;

            fitDGV.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            fitDGV.DefaultCellStyle.Padding = new Padding(0, 5, 0, 5);

            LoadPreFitData();

            if (fitDGV.Rows.Count > 0)
            {
                var btn = CreateModernButton(
                  text: "عـرض التفـاصيـل",
                  width: 150,
                  height: 40,
                  location: new Point(50, 70),
                  normalColor: Color.FromArgb(52, 152, 219),
                  hoverColor: Color.FromArgb(41, 128, 185),
                  pressedColor: Color.FromArgb(31, 97, 141),
                  onClick: (s, e) =>
                  {
                      FitTestsForm fitFrm = new FitTestsForm();
                      fitFrm.ShowDialog();
                  }
              );

                fitPnl.Controls.Add(btn);
            }

            Label emptylbl = new Label
            {
                Location = new Point(150, 150),
                AutoSize = true,
                Text = "لا يــوجــد",
                Font = new Font("PT Bold Heading", 60, FontStyle.Bold),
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

            fitPnl.Controls.Add(fitLbl);
            fitPnl.Controls.Add(fitDGV);
        }


        private void CreateBreaksPnl(Panel pnel)
        {
            Panel breaksPnl = CreateRoundedPanel(pnel, 10, 20, 820, 380, 20, Color.White);
            Label breaksLbl = CreatePanelLbls("الاجــازات", breaksPnl, 690, 5, "PT Bold Heading", 20, FontStyle.Regular, Color.Black);

            //CreateSuccessRateChartFit(fitPnl, GlobalVars.unitAverageSuccessPercentFit, 0, 60, 230, "45", 11, 11, ColorTranslator.FromHtml("#c3b091"), 10);

            //
            imgColBreak = CreateImgGridView("درجة", "Rank");
            breakDGV = CreateDataGridView(20, 60, 780, 300, breaksPnl);
            breakDGV.AllowUserToAddRows = false;
            breakDGV.ReadOnly = true;
            breakDGV.Columns.Add("Numbering", "م");
            breakDGV.Columns.Add(imgColBreak);
            breakDGV.Columns.Add("Name", "الاسـم");
            breakDGV.Columns.Add("Period", "الايام المُنقضية");

            breakDGV.Columns.Add("date", "موعد نزول الاجازة");
            //breakDGV.Columns["date"].Visible = false;




            // When building the columns
            //fitDGV.Columns.Add("PersonID", "PersonID");


            // control width
            breakDGV.Columns["Numbering"].Width = 50;
            breakDGV.Columns["Rank"].Width = 100;
            breakDGV.Columns["Name"].Width = 300;
            breakDGV.Columns["Period"].Width = 140;
            breakDGV.Columns["date"].Width = 170;
            //---------------------------------------

            // control font
            breakDGV.ColumnHeadersDefaultCellStyle.Font = new Font("PT Bold Heading", 14);
            breakDGV.DefaultCellStyle.Font = new Font("Segoe UI", 14, FontStyle.Regular);
            //---------------------------------------

            // control height
            breakDGV.ColumnHeadersHeight = 80;
            breakDGV.RowTemplate.Height = 40; // Applies to all rows
            breakDGV.AllowUserToResizeColumns = false;
            breakDGV.AllowUserToResizeRows = false;
            breakDGV.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            breakDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            breakDGV.EnableHeadersVisualStyles = false;

            breakDGV.RowHeadersWidth = 5;

            breakDGV.EnableHeadersVisualStyles = false;
            breakDGV.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            breakDGV.DefaultCellStyle.SelectionBackColor = breakDGV.DefaultCellStyle.BackColor;
            breakDGV.DefaultCellStyle.SelectionForeColor = breakDGV.DefaultCellStyle.ForeColor;
            breakDGV.ClearSelection();

            // Make all cells wrap text
            breakDGV.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            // Optional: center text vertically (for nicer appearance)
            breakDGV.DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopLeft;

            breakDGV.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            breakDGV.DefaultCellStyle.Padding = new Padding(0, 5, 0, 5);

            LoadPreBreaksData();


            Label emptylbl = new Label
            {
                Location = new Point(150, 100),
                AutoSize = true,
                Text = "لا يــوجــد",
                Font = new Font("PT Bold Heading", 60, FontStyle.Bold),
                ForeColor = Color.Black,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter
            };

            if (breakDGV.Rows.Count == 0)
            {
                emptylbl.Visible = true;
            }
            else
            {
                emptylbl.Visible = false;
            }
            breakDGV.Controls.Add(emptylbl);




            breaksPnl.Controls.Add(breaksLbl);
            breaksPnl.Controls.Add(breakDGV);
        }
        public Button CreateModernButton(string text, int width, int height, Point location, Color normalColor, Color hoverColor, Color pressedColor, EventHandler onClick)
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

            return btn;
        }

        private void CreateSearchArea() // int militaryId,int ssn, string name 
        {

            Label pVlbl1 = new Label
            {
                Location = new Point(1780, 130),
                Size = new Size(90, 40),
                Text = ": بـحـث",
                Font = new Font("Segoe UI", 18,FontStyle.Bold),
                ForeColor = Color.Black,
                TextAlign = ContentAlignment.MiddleCenter
            };


            militaryIdBx = CreateSearchBox(1420, 135,350, 250, " بحث بالرقـم العسكـري / الاسـم ",peoplePanel);
            militaryIdBx.TextChanged += (s, e) =>
            {
                GridViewSearch(militaryIdBx.Text, "ID", "Name", dgv);
                UpdateCounter(dgv);
            };
            //nameBx = CreateSearchBox(1090, 135, 360, 50, " الاســم ",peoplePanel);

            //ssnSearchBtn = CreateAdvancedSearchBtn(930, 135, "بحث برقم عسكري", 100,peoplePanel);
            //nameSearchBtn = CreateAdvancedSearchBtn(810, 135, "بحث بالاسم", 100, peoplePanel);

            //ssnSearchBtn.Click += (s, e) =>
            //{
            //    militaryIdBx.Focus();
            //    this.ActiveControl = null;
            //    nameBx.Clear();
            //};
            //nameSearchBtn.Click += (s, e) =>
            //{
            //    nameBx.Focus();
            //    this.ActiveControl = null;
            //    militaryIdBx.Clear();
            //};

            Label pVlbl2 = new Label
            {
                Location = new Point(1700, 180),
                Size = new Size(170, 40),
                Text = ": بـحـث متقـدم",
                Font = new Font("Segoe UI", 18,FontStyle.Bold),
                ForeColor = Color.Black,
                TextAlign = ContentAlignment.MiddleCenter
            };

            rankMenu = CreateSearchMenu(1130, 190,200,peoplePanel);
            rankMenu.Items.Add("-- اختر الرتبة / الدرجة --");
            rankMenu.Items.Add("ضباط");
            rankMenu.Items.Add("صف");
            rankMenu.Items.Add("جنود");
            rankMenu.SelectedIndex = 0;

            unitMenu = CreateSearchMenu(1350, 190, 350, peoplePanel);
            if (GlobalVars.userRole == "super")
            {
                LoadUnitsIntoComboBox(unitMenu);
            }
            else if (GlobalVars.userRole == "commander" && (GlobalVars.activeUnitName.Contains("المجموعة") || GlobalVars.activeUnitName.Contains("المجموعه")))
            {
                unitMenu.Items.Add("-- اختر الوحدة --");
                unitMenu.Items.Add("المجموعة");
                unitMenu.Items.Add("الكتيبة");
                unitMenu.Items.Add("المستودع");
                unitMenu.SelectedIndex = 0;
            }
            else 
            {
                unitMenu.Enabled = false;
            }

            existMenu = CreateSearchMenu(920, 190, 200, peoplePanel);
            existMenu.Items.Add("-- اختر التواجد --");
            existMenu.Items.Add("موجود");
            existMenu.Items.Add("خارج");
            existMenu.SelectedIndex = 0;

            activePersonsMenu = CreateSearchMenu(710, 190, 200, peoplePanel);
            activePersonsMenu.Items.Add("-- اختر الحالة --");
            activePersonsMenu.Items.Add("بالخدمة");
            activePersonsMenu.Items.Add("بالإحتياط");
            activePersonsMenu.SelectedIndex = 0;


            //advanced Search Logic
            advancedSearchBtn = CreateAdvancedSearchBtn(600, 190, "بـحـث", 100, peoplePanel);
            advancedSearchBtn.Click += (s, e) =>
            {
                string unit = unitMenu.SelectedIndex == 0 ? "" : unitMenu.Text;
                string rank = rankMenu.SelectedIndex == 0 ? "" : rankMenu.Text;
                string exist = existMenu.SelectedIndex == 0 ? "" : existMenu.Text;
                string active = activePersonsMenu.SelectedIndex == 0 ? "" : activePersonsMenu.Text;

                //int selectedUnit = unitMenu.SelectedIndex + 1;
                //string unitID = selectedUnit == 0 ? null : selectedUnit.ToString();

                GridViewAdvancedSearch(unit, rank, GlobalVars.activeCode, exist, active, dgv);
                int visibleRowCount = dgv.Rows.Cast<DataGridViewRow>().Count(r => r.Visible);
                if (visibleRowCount == 0)
                {
                    DialogResult result = MessageBox.Show("لا توجد نتائج مطابقة لمعايير البحث المدخلة.","نتائج البحث",MessageBoxButtons.OK,MessageBoxIcon.Information);

                    if (result == DialogResult.OK)
                    {
                        GridViewAdvancedSearch("", "", GlobalVars.activeCode, "", "", dgv);

                        int firstVisibleIndex = -1;

                        foreach (DataGridViewRow row in dgv.Rows)
                        {
                            bool isActive = row.Cells["currOR"].Value?.ToString() == "فعلي";
                            row.Visible = isActive;

                            if (isActive && firstVisibleIndex == -1)
                            {
                                firstVisibleIndex = row.Index;
                            }
                        }

                        // Scroll to first visible row if any
                        if (firstVisibleIndex != -1)
                        {
                            dgv.FirstDisplayedScrollingRowIndex = firstVisibleIndex;
                        }

                        // Reset dropdowns
                        unitMenu.SelectedIndex = 0;
                        rankMenu.SelectedIndex = 0;
                        existMenu.SelectedIndex = 0;
                        activePersonsMenu.SelectedIndex = 0;

                        // Update counter after visibility changes
                        UpdateCounter(dgv);
                    }


                }

                UpdateCounter(dgv);
            };

            resetAdvancedSearchBtn = CreateAdvancedSearchBtn(430, 190, "إعادة تعيين البحث", 150, peoplePanel);
            resetAdvancedSearchBtn.Click += (s, e) =>
            {
                // Reset searchBtn with empty filters
                GridViewAdvancedSearch("", "", GlobalVars.activeCode, "", "", dgv);

                int firstVisibleIndex = -1;

                foreach (DataGridViewRow row in dgv.Rows)
                {
                    bool isActive = row.Cells["currOR"].Value?.ToString() == "فعلي";
                    row.Visible = isActive;

                    if (isActive && firstVisibleIndex == -1)
                    {
                        firstVisibleIndex = row.Index;
                    }
                }

                // Scroll to first visible row if any
                if (firstVisibleIndex != -1)
                {
                    dgv.FirstDisplayedScrollingRowIndex = firstVisibleIndex;
                }

                // Reset dropdowns
                unitMenu.SelectedIndex = 0;
                rankMenu.SelectedIndex = 0;
                existMenu.SelectedIndex = 0;
                activePersonsMenu.SelectedIndex = 0;

                // Update counter after visibility changes
                UpdateCounter(dgv);
            };





            //nameBx.TextChanged += (s, e) =>
            //{
            //    GridViewSearch(nameBx.Text, "Name",personDGV);
            //};

            // help to control the searchBtn boxes
            //militaryIdBx.Enter += (s, e) =>
            //{
            //    //ssnBx.Enabled = false;
            //    nameBx.Enabled = false;
            //};

            //militaryIdBx.Leave += (s, e) =>
            //{
            //    //ssnBx.Enabled = true;
            //    nameBx.Enabled = true;
            //};

            //nameBx.Enter += (s, e) =>
            //{
            //    militaryIdBx.Enabled = false;
            //    //ssnBx.Enabled = false;
            //};

            //nameBx.Leave += (s, e) =>
            //{
            //    militaryIdBx.Enabled = true;
            //    //ssnBx.Enabled = true;
            //};
            //-----------------------------

            // constraints 
            militaryIdBx.KeyPress += (s, e) =>
            {
                char c = e.KeyChar;

                // Allow control keys and whitespace
                if (char.IsControl(c) || char.IsWhiteSpace(c))
                    return;

                // Accept Arabic letters and digits (Western + Arabic-Indic)
                if (!((c >= '\u0600' && c <= '\u06FF') ||  // Arabic
                      (c >= '\u0750' && c <= '\u077F') ||  // Arabic Supplement
                      (c >= '\u08A0' && c <= '\u08FF') ||  // Arabic Extended-A
                      (c >= '\u0660' && c <= '\u0669') ||  // Arabic-Indic digits
                      (c >= '0' && c <= '9')))             // Western digits
                {
                    e.Handled = true; // Block anything else
                }

            };

        
            //nameBx.KeyPress += (s, e) =>
            //{
            //    char c = e.KeyChar;
            //    // Allow control keys (Backspace, etc.) and whitespace
            //    if (char.IsControl(c) || char.IsWhiteSpace(c))
            //        return;

            //    // Accept only Arabic letters
            //    if (!((c >= '\u0600' && c <= '\u06FF') ||
            //          (c >= '\u0750' && c <= '\u077F') ||
            //          (c >= '\u08A0' && c <= '\u08FF')))
            //    {
            //        e.Handled = true; // Ignore non-Arabic input
            //    }
            //};
            // ------------------------------


            peoplePanel.Controls.Add(pVlbl1);
            peoplePanel.Controls.Add(pVlbl2);

            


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




        private TextBox CreateSearchBox(int xLoc,int yLoc, int xSize, int length, string hint,Panel pnl)
        {
            TextBox pVtxt = new TextBox
            {
                Location = new Point(xLoc, yLoc),
                Size = new Size(xSize, 40),
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.Black,
                BackColor = Color.White,
                RightToLeft = RightToLeft.Yes,
                PlaceholderText = $"{hint}",
                BorderStyle = BorderStyle.Fixed3D,
                MaxLength = length,

            };



            pnl.Controls.Add(pVtxt);
            return pVtxt;
        }

        
        private RadioButton CreateSearchRadio(int xLoc, string txt)
        {
            RadioButton radioBtn = new RadioButton
            {
                Location = new Point(xLoc, 140),
                AutoSize = true,
                Text = $"{txt}",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Standard,
                RightToLeft = RightToLeft.Yes,
            };


            peoplePanel.Controls.Add(radioBtn);
            return radioBtn;
        }

        private ComboBox CreateSearchMenu(int xLoc,int yLoc,int width,Panel pnl) 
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

        private Button CreateAdvancedSearchBtn(int xLoc, int yLoc,string txt,int width,Panel pnl)
        {
            Button SearchBtn = new Button
            {
                Location = new Point(xLoc, yLoc),
                AutoSize = true,
                Width = width,
                Text = $"{txt}",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Standard,

            };
            pnl.Controls.Add(SearchBtn);
            return SearchBtn;

        }



        private DataGridView CreateDataGridView(int xLoc, int yLoc , int xSize, int ySize, Panel pnl, TabPage tbPG = null) 
        {
            DataGridView dataGridView = new DataGridView
            {
                Location = new Point(xLoc, yLoc),
                Size = new Size(xSize, ySize),
                RightToLeft = RightToLeft.Yes,
            };



            if (tbPG != null)
            {
                tbPG.Controls.Add(dataGridView);
            }
            else
            {
                pnl.Controls.Add(dataGridView);
            } 
            return dataGridView;
        }

        private DataGridViewImageColumn CreateImgGridView(string headTxt,string headName)
        {
            DataGridViewImageColumn imgGridView = new DataGridViewImageColumn
            {
                HeaderText = headTxt,
                Name = headName,
                ImageLayout = DataGridViewImageCellLayout.Zoom
            };

            return imgGridView;
        }

        private void GridViewSearch(string searchQuery, string firstCellName, string secondCellName, DataGridView gv)
        {
            string normalizedSearch = NormalizeArabic(searchQuery);

            foreach (DataGridViewRow row in gv.Rows)
            {
                if (row.IsNewRow) continue;

                string firstValue = NormalizeArabic(row.Cells[firstCellName].Value?.ToString());
                string secondValue = NormalizeArabic(row.Cells[secondCellName].Value?.ToString());

                if ((firstValue.Contains(normalizedSearch)) || (secondValue.Contains(normalizedSearch)))
                {
                    row.Visible = true;
                }
                else
                {
                    row.Visible = false;
                }
            }
        }

        private void GridViewAdvancedSearch(string unit,string rank, string unitId, string existance,string activeOr,DataGridView DGV)
        {
            foreach (DataGridViewRow row in DGV.Rows)
            {
                if (row.IsNewRow) continue; 

                bool isMatch = true;

                if (!string.IsNullOrEmpty(unit))
                {
                    string[] mainUnits = { "المجموعة", "الكتيبة", "المستودع" };
                    string cellUnit = row.Cells["Unit"].Value?.ToString() ?? string.Empty;

                    if (unit == "وحدة اخري")
                    {
                        // ✅ Show only if NOT in any of the main units
                        if (mainUnits.Any(u => cellUnit.Contains(u)))
                        {
                            isMatch = false;
                        }
                    }
                    else
                    {
                        // ✅ Normal matching for the selected unit
                        if (string.IsNullOrEmpty(cellUnit) || !cellUnit.Contains(unit))
                        {
                            isMatch = false;
                        }
                    }
                }


                if (!string.IsNullOrEmpty(unitId))
                {
                    if (row.Cells["UnitCode"].Value == null ||
                        !row.Cells["UnitCode"].Value.ToString().Contains(unitId))
                    {
                        isMatch = false;
                    }
                }
                //if (unitId != -1)
                //{
                //    if (row.Cells["UnitId"].Value == null ||
                //        (int)row.Cells["UnitId"].Value != unitId)
                //    {
                //        isMatch = false;
                //    }
                //}


                if (!string.IsNullOrEmpty(existance))
                {
                    if (row.Cells["Availability"].Value == null ||
                        !row.Cells["Availability"].Value.ToString().Contains(existance))
                    {
                        isMatch = false;
                    }
                }


                if (!string.IsNullOrEmpty(rank))
                {
                    if (row.Cells["Identifier"].Value == null ||
                        !row.Cells["Identifier"].Value.ToString().Contains(rank))
                    {
                        isMatch = false;
                    }
                }

                if (!string.IsNullOrEmpty(activeOr))
                {
                    if (activeOr == "بالخدمة")
                    {
                        activeOr = "فعلي";
                    }
                    else if (activeOr == "بالإحتياط")
                    {
                        activeOr = "۱۳ تعبئة";
                    }

                    if (row.Cells["currOR"].Value == null ||
                        !row.Cells["currOR"].Value.ToString().Contains(activeOr))
                    {
                        isMatch = false;
                    }
                }

               

                row.Visible = isMatch;
            }
        }


      private void LoadAdvancedSearch(string rank, string unitId, string existance, DataGridView dgv)
{
    using (var conn = DbConnection.GetConnection())
    {
        conn.Open();

        // 👇 الأساس
        string query = @"
SELECT 
    p.PersonID, 
    p.MilitaryID, 
    p.FullName,  
    p.ExistOrNotExist,
    p.Identifier,
    r.RankName, 
    r.RankImage,
    p.UnitId
FROM Person p
LEFT JOIN MilitaryRank r ON p.RankID = r.RankID
WHERE 1=1";  

        using (var cmd = new MySqlCommand())
        {
            cmd.Connection = conn;

            // 🟢 فلترة بالوحدة
            if (!string.IsNullOrEmpty(unitId))
            {
                query += " AND p.UnitId = @unitId";
                cmd.Parameters.AddWithValue("@unitId", unitId);
            }

            // 🟢 فلترة بالحالة
            if (!string.IsNullOrEmpty(existance))
            {
                query += " AND p.ExistOrNotExist = @exist";
                cmd.Parameters.AddWithValue("@exist", existance);
            }

            // 🟢 فلترة بالرتبة
            if (!string.IsNullOrEmpty(rank))
            {
                query += " AND p.Identifier LIKE @rank";
                cmd.Parameters.AddWithValue("@rank", "%" + rank + "%");
            }

            cmd.CommandText = query;

            using (var reader = cmd.ExecuteReader())
            {
                dgv.Rows.Clear();
                int counter = 1;

                while (reader.Read())
                {
                    Image rankImage = null;
                    if (!(reader["RankImage"] is DBNull))
                    {
                        byte[] imgBytes = (byte[])reader["RankImage"];
                        using (var ms = new MemoryStream(imgBytes))
                        {
                            rankImage = Image.FromStream(ms);
                        }
                    }

                    dgv.Rows.Add(
                        counter++,
                        rankImage,
                        reader["MilitaryID"].ToString(),
                        reader["FullName"].ToString(),
                        reader["ExistOrNotExist"].ToString(),
                        reader["PersonID"].ToString(),
                        reader["UnitId"].ToString()
                    );
                }
            }
        }
    }
}





        // profileView Methods

        private void CreateInfoLabels(int xLoc,int yLoc,string txt, TabPage tabCtrl ) 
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

        private void CreateInfoCustomLabels(int xLoc, int yLoc, string txt, TabPage tabCtrl, int fntSize, FontStyle fntStyle,int xSize = 200)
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

        private void CreateInfoBxs(int xLoc, int yLoc,int xSize, string? txt, TabPage tabCtrl)
        {
            TextBox infoBxs = new TextBox
            {
                Location = new Point(xLoc, yLoc),
                Size = new Size(xSize, 40),
                Font = new Font("Segoe UI", 12),
                RightToLeft = RightToLeft.Yes,
                BorderStyle = BorderStyle.Fixed3D,
                ReadOnly = true,
                Enabled = false,
                Text = $"{txt}",
            };


            tabCtrl.Controls.Add(infoBxs);


        }


        private void LoadPersonsData()
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string query = @"
SELECT p.PersonID, p.MilitaryID, p.FullName, p.MilitarySpecial, 
       p.UnitName, p.PlaceOfBirth, p.CulturalLevel, p.MartialStatus, p.ExistOrNotExist, 
       p.Identifier, p.outWork, p.UnitId, p.DateOfRetirement,p.CurrentORBench,UnitCode,
       r.RankName
FROM Person p
LEFT JOIN MilitaryRank r ON p.RankID = r.RankID
WHERE p.UnitCode = @unitid
ORDER BY p.PersonID";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@unitid", GlobalVars.activeCode);

                    using (var reader = cmd.ExecuteReader())
                    {
                        dgv.Rows.Clear();
                        int counter = 1;

                        Image searchIcon = AppIconsHelper.searchIco; // from your helper

                        while (reader.Read())
                        {

                            Image rankImage = null;
                            string rankName = reader["RankName"].ToString();
                            if (!string.IsNullOrEmpty(rankName))
                            {
                                rankImage = AppIconsHelper.GetRankIcon(rankName);
                            }

                            string dateOfRetirementDisplay;
                            if (reader["DateOfRetirement"] is DBNull)
                            {
                                string identifier = reader["Identifier"].ToString();
                                dateOfRetirementDisplay = identifier switch
                                {
                                    "ضباط" => "عامل",
                                    "صف" => "متطوع",
                                    _ => ""
                                };
                            }
                            else
                            {
                                dateOfRetirementDisplay = Convert.ToDateTime(reader["DateOfRetirement"]).ToString("yyyy-MM-dd");
                            }

                            
                            dgv.Rows.Add(
                                counter++,
                                rankImage,
                                reader["MilitaryID"].ToString(),
                                reader["FullName"].ToString(),
                                reader["MilitarySpecial"].ToString(),
                                reader["UnitName"].ToString(),
                                reader["PlaceOfBirth"].ToString(),
                                reader["CulturalLevel"].ToString(),
                                reader["MartialStatus"].ToString(),
                                reader["ExistOrNotExist"].ToString(),
                                dateOfRetirementDisplay,
                                reader["PersonID"],
                                reader["Identifier"].ToString(),
                                reader["UnitId"].ToString(),
                                reader["CurrentORBench"].ToString(),
                                reader["UnitCode"].ToString()
                            );

                            // 🔹 Set searchBtn icon in row header
                            dgv.Rows[dgv.Rows.Count - 1].HeaderCell.Tag = searchIcon;
                        }
                    }
                }
            }

            // 🔹 CellPainting remains the same
            dgv.CellPainting += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex == -1)
                {
                    e.Paint(e.ClipBounds, DataGridViewPaintParts.All);

                    var row = dgv.Rows[e.RowIndex];
                    if (row.HeaderCell.Tag is Image icon)
                    {
                        int iconWidth = 16;
                        int iconHeight = 16;
                        int x = e.CellBounds.Left + (e.CellBounds.Width - iconWidth) / 2;
                        int y = e.CellBounds.Top + (e.CellBounds.Height - iconHeight) / 2;

                        e.Graphics.DrawImage(icon, x, y, iconWidth, iconHeight);
                    }

                    e.Handled = true;
                }
            };
        }


        private void LoadFitData()
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string query = @"
SELECT 
    f.TestID,
    f.PersonID,
    p.FullName,
    p.UnitName,
    r.RankImage,
r.RankName,
    f.TestDate,
    f.PushUps,
    f.PushUpsPercent,
    f.SitUps,
    f.SitUpsPercent,
    f.Running,
    f.RunningPercent,
    f.PullUps,
    f.PullUpsPercent,
    f.TotalPercent
FROM fitTests f
LEFT JOIN Person p ON f.PersonID = p.PersonID
LEFT JOIN MilitaryRank r ON p.RankID = r.RankID;";

                using (var cmd = new MySqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    fitDGV.Rows.Clear();
                    int counter = 1;

                    while (reader.Read())
                    {

                        // 🔹 Handle Rank image
                        //Image rankImage = null;
                        //if (!(reader["RankImage"] is DBNull))
                        //{
                        //    byte[] imgBytes = (byte[])reader["RankImage"];
                        //    using (var ms = new MemoryStream(imgBytes))
                        //    {
                        //        rankImage = Image.FromStream(ms);
                        //    }
                        //}

                        Image rankImage = null;
                        string rankName = reader["RankName"].ToString();
                        if (!string.IsNullOrEmpty(rankName))
                        {
                            rankImage = AppIconsHelper.GetRankIcon(rankName);
                        }

                        // 🔹 Add row to DataGridView
                        fitDGV.Rows.Add(
                            counter++,                        // Numbering
                            rankImage,
                            reader["FullName"].ToString(),   // Test Date
                            reader["PushUps"].ToString(),
                            reader["PushUpsPercent"].ToString(),
                            reader["SitUps"].ToString(),
                            reader["SitUpsPercent"].ToString(),
                            reader["Running"].ToString(),
                            reader["RunningPercent"].ToString(),
                            reader["PullUps"].ToString(),
                            reader["PullUpsPercent"].ToString(),
                            reader["TotalPercent"].ToString(),
                            reader["TestDate"].ToString(),
                            reader["UnitName"].ToString()
                        );
                    }
                }
            }


        }

        private void LoadPreFitData()
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string query = @"
SELECT 
    f.TestID,
    f.PersonID,
    p.FullName,
    p.UnitName,
    r.RankImage,
r.RankName,
    f.TestDate,
    f.PushUps,
    f.PushUpsPercent,
    f.SitUps,
    f.SitUpsPercent,
    f.Running,
    f.RunningPercent,
    f.PullUps,
    f.PullUpsPercent,
    f.TotalPercent
FROM fitTests f
LEFT JOIN Person p ON f.PersonID = p.PersonID
LEFT JOIN MilitaryRank r ON p.RankID = r.RankID
WHERE p.UnitCode = @unitid
  AND f.TestDate = (
      SELECT MAX(TestDate)
      FROM fitTests
      WHERE UnitCode = @unitid
  )
ORDER BY CAST(f.TotalPercent AS UNSIGNED) DESC;";


                using (var cmd = new MySqlCommand(query, conn))
                {
                    // 🔹 Bind the parameter
                    cmd.Parameters.AddWithValue("@unitid", GlobalVars.activeCode);

                    using (var reader = cmd.ExecuteReader())
                    {
                        fitDGV.Rows.Clear();
                        int counter = 1;

                        while (reader.Read())
                        {
                            // 🔹 Handle Rank image
                            //Image rankImage = null;
                            //if (!(reader["RankImage"] is DBNull))
                            //{
                            //    byte[] imgBytes = (byte[])reader["RankImage"];
                            //    using (var ms = new MemoryStream(imgBytes))
                            //    {
                            //        rankImage = Image.FromStream(ms);
                            //    }
                            //}
                            Image rankImage = null;
                            string rankName = reader["RankName"].ToString();
                            if (!string.IsNullOrEmpty(rankName))
                            {
                                rankImage = AppIconsHelper.GetRankIcon(rankName);
                            }


                            fitDGV.Rows.Add(
                                counter++,
                                rankImage,
                                reader["FullName"].ToString(),
                                reader["TotalPercent"].ToString(),
                                Convert.ToDateTime(reader["TestDate"]).ToString("yyyy-MM-dd")
                            );
                        }
                    }
                }
            }
        }

        private void LoadPreShootData()
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string query = @"
SELECT 
    s.TestID,
    s.PersonID,
    p.FullName,
    p.UnitName,
    r.RankImage,
    r.RankName,
    s.TestDate,
    s.Score,
    s.ScoreDescri
FROM shootingTests s
LEFT JOIN Person p ON s.PersonID = p.PersonID
LEFT JOIN MilitaryRank r ON p.RankID = r.RankID
WHERE p.UnitCode = @unitid
  AND s.TestDate = (
      SELECT MAX(TestDate)
      FROM shootingTests
      WHERE UnitCode = @unitid
  )
ORDER BY 
    FIELD(s.ScoreDescri, 'ضعيف', 'مقبول', 'جيد', 'امتياز') DESC,
    s.Score DESC;";



                using (var cmd = new MySqlCommand(query, conn))
                {
                    // 🔹 Bind the parameter
                    cmd.Parameters.AddWithValue("@unitid", GlobalVars.activeCode);

                    using (var reader = cmd.ExecuteReader())
                    {
                        shootDGV.Rows.Clear();
                        int counter = 1;

                        while (reader.Read())
                        {
                            // 🔹 Handle Rank image
                            //Image rankImage = null;
                            //if (!(reader["RankImage"] is DBNull))
                            //{
                            //    byte[] imgBytes = (byte[])reader["RankImage"];
                            //    using (var ms = new MemoryStream(imgBytes))
                            //    {
                            //        rankImage = Image.FromStream(ms);
                            //    }
                            //}

                            Image rankImage = null;
                            string rankName = reader["RankName"].ToString();
                            if (!string.IsNullOrEmpty(rankName))
                            {
                                rankImage = AppIconsHelper.GetRankIcon(rankName);
                            }

                            shootDGV.Rows.Add(
                                counter++,
                                rankImage,
                                reader["FullName"].ToString(),
                                reader["Score"].ToString(),
                                reader["ScoreDescri"].ToString(),
                                Convert.ToDateTime(reader["TestDate"]).ToString("yyyy-MM-dd")
                            );
                        }
                    }
                }
            }
        }


        private void LoadMentalData()
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string query = @"
SELECT 
    t.ThingID,
    t.PersonID,
    t.WorkIn,
    t.WorkOut,
    t.ClutLevel,
    t.Cause,
    t.CauseSituation,
    t.MartialStatus,
    p.MilitaryID,
    p.FullName,
    p.UnitName,
    p.UnitId,
    p.UnitCode,
    p.PlaceOfBirth,
    r.RankImage,
r.RankName
FROM Things t
LEFT JOIN Person p ON t.PersonID = p.PersonID
LEFT JOIN MilitaryRank r ON p.RankID = r.RankID
WHERE p.UnitCode = @unitid"; // 🔹 Always filter by active unit

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@unitid", GlobalVars.activeCode); // 🔹 Always set active unit

                    using (var reader = cmd.ExecuteReader())
                    {
                        mentDGV.Rows.Clear();
                        int counter = 1;

                        while (reader.Read())
                        {
                            //Image rankImage = null;
                            //if (!(reader["RankImage"] is DBNull))
                            //{
                            //    byte[] imgBytes = (byte[])reader["RankImage"];
                            //    using (var ms = new MemoryStream(imgBytes))
                            //    {
                            //        rankImage = Image.FromStream(ms);
                            //    }
                            //}

                            Image rankImage = null;
                            string rankName = reader["RankName"].ToString();
                            if (!string.IsNullOrEmpty(rankName))
                            {
                                rankImage = AppIconsHelper.GetRankIcon(rankName);
                            }

                            mentDGV.Rows.Add(
                                counter++,
                                rankImage,
                                reader["MilitaryID"].ToString(),
                                reader["FullName"].ToString(),
                                reader["UnitName"].ToString(),
                                reader["WorkIn"].ToString(),
                                reader["WorkOut"].ToString(),
                                reader["ClutLevel"].ToString(),
                                reader["MartialStatus"].ToString(),
                                reader["PlaceOfBirth"].ToString(),
                                reader["Cause"].ToString(),
                                reader["CauseSituation"].ToString(),
                                reader["UnitId"].ToString(),
                                reader["UnitCode"].ToString()
                            );
                        }
                    }
                }
            }
        }



        private void LoadPreMentalData()
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string query = @"
SELECT 
    t.ThingID,
    t.PersonID,
    t.WorkIn,
    t.WorkOut,
    t.ClutLevel,
    t.Cause,
    t.CauseSituation,
    t.MartialStatus,
    p.FullName,
    p.UnitName,
    p.PlaceOfBirth,
    r.RankImage
FROM Things t
LEFT JOIN Person p ON t.PersonID = p.PersonID
LEFT JOIN MilitaryRank r ON p.RankID = r.RankID
WHERE p.UnitId = @unitid
";

                //// 🔹 If user is commander, filter by unit
                //if (userRole == "commander")
                //{
                //    query += " WHERE p.UnitId = @unitid";
                //}

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@unitid", GlobalVars.activeIndex);

                    using (var reader = cmd.ExecuteReader())
                    {
                        mentDGV.Rows.Clear();
                        int counter = 1;

                        while (reader.Read())
                        {
                            // 🔹 Handle Rank image
                            Image rankImage = null;
                            if (!(reader["RankImage"] is DBNull))
                            {
                                byte[] imgBytes = (byte[])reader["RankImage"];
                                using (var ms = new MemoryStream(imgBytes))
                                {
                                    rankImage = Image.FromStream(ms);
                                }
                            }

                            // 🔹 Add row to DataGridView
                            mentDGV.Rows.Add(
                                counter++,
                                rankImage,
                                reader["FullName"].ToString(),
                                reader["ClutLevel"].ToString(),
                                reader["MartialStatus"].ToString(),
                                reader["Cause"].ToString(),
                                reader["CauseSituation"].ToString()
                            );
                        }
                    }
                }
            }
        }



        private void LoadPrisonData()
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string query = @"
SELECT 
    j.JudgementID,
    j.PersonID,
    j.JudgementReason,
    j.JudgementPeriod,
    j.FromDate,
    j.ToDate,
    j.JudgementCommander,
    j.FullName AS outsiderName,
    j.ExternalUnit,
    j.notes,
    j.UnitID,
    j.UnitCode,
    j.Identifier,
    p.MilitaryID,
    p.FullName,
    p.UnitName,
    p.UnitCode,
    r.RankImage,
r.RankName,
    def.RankImage AS DefaultRankImage
FROM judgement j
LEFT JOIN Person p ON j.PersonID = p.PersonID
LEFT JOIN MilitaryRank r ON p.RankID = r.RankID
LEFT JOIN MilitaryRank def ON def.RankID = 1
WHERE j.UnitCode = @unitid AND j.Identifier = 'حبس';"; // 🔹 Always filter by active unit

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@unitid", GlobalVars.activeCode); // 🔹 Always set active unit

                    using (var reader = cmd.ExecuteReader())
                    {
                        prisonDGV.Rows.Clear();
                        int counter = 1;

                        while (reader.Read())
                        {
                            Image rankImage = null;
                            string rankName = reader["RankName"].ToString() ;
                            if (!string.IsNullOrEmpty(rankName))
                            {
                                rankImage = AppIconsHelper.GetRankIcon(rankName);
                            }
                            else 
                            {
                                rankImage = AppIconsHelper.GetRankIcon("جندي");
                            }

                                DateTime fromDate = Convert.ToDateTime(reader["FromDate"]);
                            DateTime toDate = Convert.ToDateTime(reader["ToDate"]);

                            string fromDateFormatted = fromDate.ToString("yyyy-MM-dd");
                            string toDateFormatted = toDate.ToString("yyyy-MM-dd");

                            string fullReason = reader["JudgementReason"]?.ToString() ?? "";
                            string firstWord = fullReason.Split(' ')[0];

                            if (reader["PersonID"] == DBNull.Value)
                            {
                                prisonDGV.Rows.Add(
                                    counter++,
                                    rankImage,
                                    reader["MilitaryID"].ToString(),
                                    reader["outsiderName"].ToString(),
                                    reader["ExternalUnit"].ToString(),
                                    firstWord,
                                    reader["JudgementPeriod"].ToString(),
                                    fromDateFormatted,
                                    toDateFormatted,
                                    reader["JudgementCommander"].ToString(),
                                    reader["notes"].ToString(),
                                    reader["UnitId"].ToString(),
                                    reader["ExternalUnit"].ToString(),
                                    reader["UnitCode"].ToString()


                                );
                            }
                            else
                            {
                                prisonDGV.Rows.Add(
                                    counter++,
                                    rankImage,
                                    reader["MilitaryID"].ToString(),
                                    reader["FullName"].ToString(),
                                    reader["UnitName"].ToString(),
                                    firstWord,
                                    reader["JudgementPeriod"].ToString(),
                                    fromDateFormatted,
                                    toDateFormatted,
                                    reader["JudgementCommander"].ToString(),
                                    reader["notes"].ToString(),
                                    reader["UnitId"].ToString(),
                                    reader["ExternalUnit"].ToString(),
                                    reader["UnitCode"].ToString()
                                );
                            }
                        }
                    }
                }
            }
        }



        private void LoadAbsentData()
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string query = @"
SELECT 
    a.AbsID,
    a.PersonID,
    a.AbsDate,
    a.AbsHour,
    a.Notes,
    p.MilitaryID,
    p.FullName,
    p.UnitName,
    p.UnitId,
    p.UnitCode,
    r.RankImage,
r.RankName
FROM Absent a
LEFT JOIN Person p ON a.PersonID = p.PersonID
LEFT JOIN MilitaryRank r ON p.RankID = r.RankID
WHERE p.UnitCode = @unitid"; 

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@unitid", GlobalVars.activeCode); // 🔹 Always set active unit

                    using (var reader = cmd.ExecuteReader())
                    {
                        absentDGV.Rows.Clear();
                        int counter = 1;

                        while (reader.Read())
                        {
                            //Image rankImage = null;
                            //if (!(reader["RankImage"] is DBNull))
                            //{
                            //    byte[] imgBytes = (byte[])reader["RankImage"];
                            //    using (var ms = new MemoryStream(imgBytes))
                            //    {
                            //        rankImage = Image.FromStream(ms);
                            //    }
                            //}

                            Image rankImage = null;
                            string rankName = reader["RankName"].ToString();
                            if (!string.IsNullOrEmpty(rankName))
                            {
                                rankImage = AppIconsHelper.GetRankIcon(rankName);
                            }

                            DateTime fromDate = Convert.ToDateTime(reader["AbsDate"]);
                            string fromDateFormatted = fromDate.ToString("yyyy-MM-dd");

                            absentDGV.Rows.Add(
                                counter++,
                                rankImage,
                                reader["MilitaryID"].ToString(),
                                reader["FullName"].ToString(),
                                reader["UnitName"].ToString(),
                                fromDateFormatted,
                                reader["AbsHour"].ToString(),
                                reader["Notes"].ToString(),
                                reader["UnitId"].ToString(),
                                reader["UnitCode"].ToString()
                            );
                        }
                    }
                }
            }
        }


        private void LoadPreBreaksData()
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string query = @"
SELECT 
    p.PersonID, 
    p.MilitaryID, 
    p.FullName,  
    p.ExistOrNotExist,
    r.RankName, 
    r.RankImage,
    MAX(b.DateTo) AS LastBreakDate,
    DATEDIFF(CURDATE(), MAX(b.DateTo)) AS DaysInUnit,
    CASE 
        WHEN DATEDIFF(CURDATE(), MAX(b.DateTo)) = 14 THEN DATE_ADD(MAX(b.DateTo), INTERVAL 14 DAY)
        WHEN DATEDIFF(CURDATE(), MAX(b.DateTo)) = 21 THEN DATE_ADD(MAX(b.DateTo), INTERVAL 21 DAY)
        WHEN DATEDIFF(CURDATE(), MAX(b.DateTo)) = 28 THEN DATE_ADD(MAX(b.DateTo), INTERVAL 28 DAY)
    END AS DueBreakDate
FROM Person p
LEFT JOIN MilitaryRank r ON p.RankID = r.RankID
LEFT JOIN breaks b ON p.PersonID = b.PersonID
WHERE p.ExistOrNotExist = 'موجود'
  AND p.UnitCode = @unitid
GROUP BY 
    p.PersonID, 
    p.MilitaryID, 
    p.FullName, 
    p.ExistOrNotExist, 
    r.RankName, 
    r.RankImage
HAVING 
    DaysInUnit IN (14, 21, 28);";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@unitid", GlobalVars.activeCode);

                    using (var reader = cmd.ExecuteReader())
                    {
                        breakDGV.Rows.Clear();
                        int counter = 1;

                        while (reader.Read())
                        {
                            Image rankImage = null;
                            string rankName = reader["RankName"].ToString();
                            if (!string.IsNullOrEmpty(rankName))
                            {
                                rankImage = AppIconsHelper.GetRankIcon(rankName);
                            }

                            int daysInUnit = reader["DaysInUnit"] is DBNull ? 0 : Convert.ToInt32(reader["DaysInUnit"]);

                            string dueDate = "";
                            if (!(reader["DueBreakDate"] is DBNull))
                                dueDate = Convert.ToDateTime(reader["DueBreakDate"]).ToString("yyyy-MM-dd");

                            breakDGV.Rows.Add(
                                counter++,
                                rankImage,
                                reader["FullName"].ToString(),
                                daysInUnit + " يوم",
                                dueDate
                            );
                        }
                    }
                }
            }
        }




        private void ShowClosestPastTest()
        {
            DateTime today = DateTime.Today;
            DateTime closestDate = DateTime.MinValue;

            // 1️⃣ Find the closest past date
            foreach (DataGridViewRow row in fitDGV.Rows)
            {
                if (row.Cells["date"].Value != null && row.Visible)
                {
                    if (DateTime.TryParse(row.Cells["date"].Value.ToString(), out DateTime rowDate))
                    {
                        if (rowDate <= today && rowDate > closestDate)
                        {
                            closestDate = rowDate;
                        }
                    }
                }
            }

            // 2️⃣ Show only rows with that closest date
            foreach (DataGridViewRow row in fitDGV.Rows)
            {
                if (row.Cells["date"].Value != null)
                {
                    if (DateTime.TryParse(row.Cells["date"].Value.ToString(), out DateTime rowDate))
                    {
                        row.Visible = rowDate.Date == closestDate.Date;
                    }
                    else
                    {
                        row.Visible = false;
                    }
                }
                else
                {
                    row.Visible = false;
                }
            }

            // 3️⃣ Update the counter after filtering
            UpdateCounter(fitDGV);
        }


        private void LoadFitnessDataByDate(DateTime testDate)
        {
            // Loop through all rows in the DataGridView
            foreach (DataGridViewRow row in fitDGV.Rows)
            {
                if (row.Cells["date"].Value != null)
                {
                    // Convert the cell value to DateTime
                    DateTime rowDate;
                    if (DateTime.TryParse(row.Cells["date"].Value.ToString(), out rowDate))
                    {
                        // Show row if the date matches, otherwise hide it
                        row.Visible = rowDate.Date == testDate.Date;
                    }
                    else
                    {
                        row.Visible = false; // hide if value cannot be parsed
                    }
                }
                else
                {
                    row.Visible = false; // hide if null
                }
            }
        }


        private void UpdateCounter(DataGridView gv)
        {
            int counter = 1;
            foreach (DataGridViewRow row in gv.Rows)
            {
                if (row.Visible) // only count visible rows
                {
                    row.Cells["Numbering"].Value = counter++; // replace "Counter" with your numbering column name
                }
            }
        }


        private void GridViewMenuSearch(string unitName, DataGridView gv)
        {
            foreach (DataGridViewRow row in gv.Rows)
            {
                if (row.IsNewRow) continue; // تجاهل الصف الفاضي

                bool isMatch = true;
                string cellValue = row.Cells["Unit"].Value?.ToString() ?? "";

                // الشرط الجديد: التواريخ
                DateTime today = DateTime.Today;
                DateTime toDate;

                // لو الخلية فاضية أو التاريخ خلص => نخفي الصف
                if (!DateTime.TryParse(row.Cells["to"].Value?.ToString(), out toDate) || toDate < today)
                {
                    isMatch = false;
                }

                if (!string.IsNullOrEmpty(unitName))
                {
                    if (unitName == "خارج الوحدة")
                    {
                        // هيظهر الصفوف اللي مش تبع (المجموعة، الكتيبة، المستودع)
                        string[] excludedUnits = { "المجموعة", "الكتيبة", "المستودع" };
                        if (excludedUnits.Any(u => cellValue.Contains(u)))
                        {
                            isMatch = false;
                        }
                    }
                    else
                    {
                        // البحث العادي: لازم يحتوي على الكلمة اللي كتبها المستخدم
                        if (!cellValue.Contains(unitName))
                        {
                            isMatch = false;
                        }

                        // إضافة شرط: لو الصف خارج الوحدة نخفيه
                        if (cellValue.Contains("خارج الوحدة"))
                        {
                            isMatch = false;
                        }
                    }
                }

                row.Visible = isMatch;
            }
        }

        private void GridViewMenuNormalSearch(string unitName, DataGridView gv)
        {
            foreach (DataGridViewRow row in gv.Rows)
            {
                if (row.IsNewRow) continue; // تجاهل الصف الفاضي

                bool isMatch = true;
                string cellValue = row.Cells["Unit"].Value?.ToString() ?? "";

                if (!string.IsNullOrEmpty(unitName))
                {
                    // البحث العادي: لازم يحتوي على الكلمة اللي كتبها المستخدم
                    if (!cellValue.Contains(unitName))
                    {
                        isMatch = false;
                    }
                }

                row.Visible = isMatch;
            }
        }


        private void HideAllPanels()
        {
            homePanel?.Hide();
            peoplePanel?.Hide();
            prisonPanel?.Hide();
            mentalPanel?.Hide();
            absentPnl?.Hide();
            fitnessPnl?.Hide();
        }

        private void ShowPanel(ref Panel panel, Action createAction)
        {
            // Hide all panels
            HideAllPanels();

            // Create panel if not already
            if (panel == null)
            {
                panel = new Panel
                {
                    Location = new Point(0, 92),
                    Size = new Size(this.Width, this.Height),
                    BackColor = ColorTranslator.FromHtml("#f2f1f6"),
                    Visible = true
                };

                createAction?.Invoke(); // populate inner controls once
                this.Controls.Add(panel);
            }

            // Show panel
            panel.Visible = true;
            panel.BringToFront();
        }


        private void HideExpiredRows(DataGridView dgv)
        {
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) continue;

                var toValue = row.Cells["to"].Value?.ToString();

                if (DateTime.TryParse(toValue, out DateTime toDate))
                {
                    if (toDate < DateTime.Now.Date)
                    {
                        row.Visible = false; // يخفي الرو
                    }
                    else
                    {
                        row.Visible = true;  // يسيب الرو ظاهر
                    }
                }
            }
        }

        


        private void LoadFullPersonInfo(int personId)
{

            
}




        // --------------------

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



        public static string NormalizeArabic(string input)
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
                .Replace(" ", "") 
                .Trim();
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



        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        
    }



}
