using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1.X509;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PMapp
{
    public partial class existPeople : Form
    {

        DataGridView dgv;
        DataGridViewImageColumn imgCol;
        public existPeople(string wordFilter,string unitAr)
        {
            InitializeComponent();
            
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;  // Set the form border style to fixed single cannot be resized
            this.MaximizeBox = false; // Disable maximize button in the title bar
            this.Text = GlobalVars.activeUnitName;
            this.Icon = AppIconsHelper.appIco;



            CreateHeadLbl(250, 20, "بـيـان الأفـراد المتـواجـديـن بـالـوحـدة", 24);

            

            //
            imgCol = CreateImgGridView("رتبة / درجة", "Rank");
            dgv = CreateDataGridView(15, 130, 950, 540);
            dgv.AllowUserToAddRows = false;
            dgv.ReadOnly = true;
            dgv.Columns.Add("Numbering", "م");
            dgv.Columns.Add(imgCol);
            dgv.Columns.Add("ID", "رقـم عسكـري");
            dgv.Columns.Add("Name", "الاسـم");
            dgv.Columns.Add("DaysGone", "الايام المُنقضية");
            //personDGV.Columns.Add("From", "مــن");
            //personDGV.Columns.Add("To", "إلــي");
            dgv.Columns.Add("PersonID", "PersonID");
            dgv.Columns["PersonID"].Visible = false;


            dgv.Columns["PersonID"].Visible = false; // hide it from the user
            dgv.Columns["DaysGone"].Visible = true; // hide it from the user



            // control width
            //personDGV.Columns["Numbering"].Width = 50;
            //personDGV.Columns["Rank"].Width = 120;
            //personDGV.Columns["ID"].Width = 150;
            //personDGV.Columns["Name"].Width = 425;
            //personDGV.Columns["DaysGone"].Width = 180;

            dgv.Columns["Numbering"].Width = 60;
            dgv.Columns["Rank"].Width = 150;
            dgv.Columns["ID"].Width = 150;
            dgv.Columns["Name"].Width = 360;
            dgv.Columns["DaysGone"].Width = 200;

            //personDGV.Columns["From"].Width = 150;
            //personDGV.Columns["To"].Width = 150;
            //personDGV.Columns["Availability"].Width = 115;
            //---------------------------------------

            // control font
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("PT Bold Heading", 14);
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
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.LightGray;



            //------------------------------
            //personDGV.TopLeftHeaderCell.Visible = false;
            //personDGV.TopLeftHeaderCell.Style.Font = new Font("PT Bold Heading", 16);
            dgv.RowHeadersWidth = 5;
            //personDGV.RowHeadersDefaultCellStyle.BackColor = Color.LightGray;
            //

            //LoadPersonsData(unit);
            //LoadInsiders(wordFilter);
            LoadInsiders2(wordFilter, unitAr);


            Label emptylbl = new Label
            {
                Location = new Point(300, 100),
                AutoSize = true,
                Text = "لا يــوجــد",
                Font = new Font("PT Bold Heading", 100, FontStyle.Bold),
                ForeColor = Color.Black,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter
            };

            if (dgv.Rows.Count == 0)
            {
                emptylbl.Visible = true;
            }
            else
            {
                emptylbl.Visible = false;
            }
            dgv.Controls.Add(emptylbl);


        }

        private void LoadPersonsData(string unit)
        {

            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string query = @"
SELECT p.PersonID, p.MilitaryID, p.FullName,  
       p.ExistOrNotExist,
       r.RankName, r.RankImage
FROM Person p
LEFT JOIN MilitaryRank r ON p.RankID = r.RankID
WHERE p.ExistOrNotExist = 'موجود'
  AND p.UnitName = @unit"; 

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@unit", unit);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        dgv.Rows.Clear();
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

                            // 🔹 Add row (Availability column empty)
                            dgv.Rows.Add(
                                counter++,                        // Numbering
                                rankImage,                        // Rank Image
                                reader["MilitaryID"].ToString(), // ID
                                reader["FullName"].ToString(),   // Name
                                reader["PersonID"]               // PersonID
                            );
                        }
                    }
                }
            }




        }

        private void LoadInsiders(string ident)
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
    DATEDIFF(CURDATE(), MAX(b.DateTo)) AS DaysInUnit
FROM Person p
LEFT JOIN MilitaryRank r ON p.RankID = r.RankID
LEFT JOIN breaks b ON p.PersonID = b.PersonID
WHERE p.ExistOrNotExist = 'موجود'";

                // Filter by identifier if passed
                if (!string.IsNullOrEmpty(ident))
                {
                    query += " AND p.Identifier = @ident";
                }

                query += " GROUP BY p.PersonID, p.MilitaryID, p.FullName, p.ExistOrNotExist, r.RankName, r.RankImage";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    if (!string.IsNullOrEmpty(ident))
                        cmd.Parameters.AddWithValue("@ident", ident);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        dgv.Rows.Clear();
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

                            int daysInUnit = 0;
                            if (!(reader["DaysInUnit"] is DBNull))
                                daysInUnit = Convert.ToInt32(reader["DaysInUnit"]);

                            // 🔹 Add row to DataGridView
                            dgv.Rows.Add(
                                counter++,                        // Numbering
                                rankImage,                        // Rank Image
                                reader["MilitaryID"].ToString(),  // ID
                                reader["FullName"].ToString(),    // Name
                                daysInUnit + " يوم",                        // Days in unit
                                reader["PersonID"]                // PersonID
                            );
                        }
                    }
                }
            }
        }


        private void LoadInsiders2(string ident = null, string unit = null)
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
                    DATEDIFF(CURDATE(), MAX(b.DateTo)) AS DaysInUnit
                FROM Person p
                LEFT JOIN MilitaryRank r ON p.RankID = r.RankID
                LEFT JOIN breaks b ON p.PersonID = b.PersonID
                WHERE p.ExistOrNotExist = 'موجود'
                  AND p.UnitCode = @activeUnitId"; // 🔹 always filter by active unit

                //string query = @"
                //SELECT 
                //    p.PersonID, 
                //    p.MilitaryID, 
                //    p.FullName,  
                //    p.ExistOrNotExist,
                //    r.RankName, 
                //    r.RankImage,
                //    MAX(b.DateTo) AS LastBreakDate,
                //    DATEDIFF(CURDATE(), MAX(b.DateTo)) AS DaysInUnit
                //FROM Person p
                //LEFT JOIN MilitaryRank r ON p.RankID = r.RankID
                //LEFT JOIN breaks b ON p.PersonID = b.PersonID
                //WHERE p.ExistOrNotExist = 'موجود'
                //  AND p.UnitId = @activeUnitId
                //GROUP BY p.PersonID, p.MilitaryID, p.FullName, p.ExistOrNotExist, r.RankName, r.RankImage
                //HAVING DaysInUnit <= 21
                //ORDER BY DaysInUnit DESC";



                // Optional: filter by identifier if passed
                if (!string.IsNullOrEmpty(ident))
                {
                    query += " AND p.Identifier = @ident";
                }

                // Optional: filter by unit name if passed
                if (!string.IsNullOrEmpty(unit))
                {
                    query += " AND p.UnitName = @unit";
                }

                query += " GROUP BY p.PersonID, p.MilitaryID, p.FullName, p.ExistOrNotExist, r.RankName, r.RankImage";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@activeUnitId", GlobalVars.activeCode); // 🔹 always filter by active unit

                    if (!string.IsNullOrEmpty(ident))
                        cmd.Parameters.AddWithValue("@ident", ident);
                    if (!string.IsNullOrEmpty(unit))
                        cmd.Parameters.AddWithValue("@unit", unit);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        dgv.Rows.Clear();
                        int counter = 1;

                        while (reader.Read())
                        {
                            // 🔹 Handle Rank image
                            Image rankImage = null;
                            string rankName = reader["RankName"].ToString();
                            if (!string.IsNullOrEmpty(rankName))
                            {
                                rankImage = AppIconsHelper.GetRankIcon(rankName);
                            }

                            int daysInUnit = 0;
                            if (!(reader["DaysInUnit"] is DBNull))
                                daysInUnit = Convert.ToInt32(reader["DaysInUnit"]);

                            // 🔹 Add row to DataGridView
                            dgv.Rows.Add(
                                counter++,                        // Numbering
                                rankImage,                        // Rank Image
                                reader["MilitaryID"].ToString(),  // ID
                                reader["FullName"].ToString(),    // Name
                                daysInUnit + " يوم",              // Days in unit
                                reader["PersonID"]                // PersonID
                            );
                        }
                    }
                }
            }
        }




        private void CreateHeadLbl(int xLoc, int yLoc, string lbl, int fontSize)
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
            this.Controls.Add(lable6);
        }

        private DataGridView CreateDataGridView(int xLoc, int yLoc, int xSize, int ySize, TabPage tbPG = null)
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

        private DataGridViewImageColumn CreateImgGridView(string headTxt, string headName)
        {
            DataGridViewImageColumn imgGridView = new DataGridViewImageColumn
            {
                HeaderText = headTxt,
                Name = headName,
                ImageLayout = DataGridViewImageCellLayout.Zoom
            };


            return imgGridView;
        }
    }
}
