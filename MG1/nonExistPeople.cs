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
    public partial class nonExistPeople : Form
    {

        DataGridView dgv;
        DataGridViewImageColumn imgCol;
        public nonExistPeople(string wordFilter, string unitAr)
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;  // Set the form border style to fixed single cannot be resized
            this.MaximizeBox = false; // Disable maximize button in the title bar
            this.Text = GlobalVars.activeUnitName;
            this.Icon = AppIconsHelper.appIco;

            //CreateHeadLbl(250, 20, $"بـيـان الأفـراد المتـواجـديـن ب{unitAr}", 24);
            CreateHeadLbl(450, 20, "بـيـان الأفـراد الـخـوارج بـالـوحـدة", 24);

            //
            imgCol = CreateImgGridView("رتبة / درجة", "Rank");
            dgv = CreateDataGridView(15, 130, 1230, 540);
            dgv.AllowUserToAddRows = false;
            dgv.ReadOnly = true;
            dgv.Columns.Add("Numbering", "م");
            dgv.Columns.Add(imgCol);
            dgv.Columns.Add("ID", "رقـم عسكـري / تحقيـق الشخصيـة");
            dgv.Columns.Add("Name", "الاسـم");
            dgv.Columns.Add("OutCause", "الـتـمـام");
            dgv.Columns.Add("To", "عـودة");
            //personDGV.Columns.Add("To", "إلــي");
            dgv.Columns.Add("PersonID", "PersonID");


            dgv.Columns["PersonID"].Visible = false; // hide it from the user



            // control width
            dgv.Columns["Numbering"].Width = 45;
            dgv.Columns["Rank"].Width = 130;
            dgv.Columns["ID"].Width = 250;
            dgv.Columns["Name"].Width = 350;
            dgv.Columns["OutCause"].Width = 230;
            //personDGV.Columns["From"].Width = 124;
            dgv.Columns["To"].Width = 220;
            //---------------------------------------

            // control font
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("PT Bold Heading", 12);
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
            //LoadOutsiders(wordFilter);
            LoadOutsiders2(wordFilter, unitAr);
            //LoadNonExist("ضباط"); 
            //LoadNonExist("صف");
            //LoadNonExist("جنود");

            // After you load your data
            var sortedRows = dgv.Rows.Cast<DataGridViewRow>()
     .Where(r => !r.IsNewRow)
     .OrderByDescending(r =>
         r.Cells["To"].Value != null &&
         r.Cells["To"].Value != DBNull.Value &&
         !string.IsNullOrWhiteSpace(r.Cells["To"].Value.ToString())
     )
     .ToList();

            dgv.Rows.Clear();
            foreach (var row in sortedRows)
            {
                dgv.Rows.Add(row.Cells.Cast<DataGridViewCell>().Select(c => c.Value).ToArray());
            }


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
SELECT 
    p.PersonID, 
    p.MilitaryID, 
    p.FullName,  
    p.ExistOrNotExist,
    p.goneWhere,
    p.goneDate,
    r.RankName, 
    r.RankImage
FROM Person p
LEFT JOIN MilitaryRank r 
    ON p.RankID = r.RankID
WHERE p.ExistOrNotExist = 'خارج'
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
                            // 🔹 Rank Image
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
                                counter++,                                  // #
                                rankImage,                                  // Rank Image
                                reader["MilitaryID"].ToString(),            // ID
                                reader["FullName"].ToString(),
                                reader["goneWhere"].ToString(),
                                reader["goneDate"] == DBNull.Value ? "" : Convert.ToDateTime(reader["goneDate"]).ToString("yyyy-MM-dd"),
                                reader["PersonID"]  
                            );
                        }
                    }
                }
            }
        }

        private void LoadOutsiders(string ident = null)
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
    p.goneWhere,
    p.goneDate,
    r.RankName, 
    r.RankImage
FROM Person p
LEFT JOIN MilitaryRank r 
    ON p.RankID = r.RankID
WHERE p.ExistOrNotExist = 'خارج'";

                // if we passed an ident, filter by it
                if (!string.IsNullOrEmpty(ident))
                {
                    query += " AND p.Identifier = @ident";
                }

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
                                reader["goneWhere"].ToString(),
                                reader["goneDate"] == DBNull.Value ? "" : Convert
                                     .ToDateTime(reader["goneDate"])
                                     .ToString("yyyy-MM-dd"),
                                reader["PersonID"]
                            );
                        }
                    }
                }
            }
        }

        private void LoadOutsiders2(string ident = null, string unit = null)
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
    p.goneWhere,
    p.goneDate,
    r.RankName, 
    r.RankImage
FROM Person p
LEFT JOIN MilitaryRank r 
    ON p.RankID = r.RankID
WHERE p.ExistOrNotExist = 'خارج'
  AND p.UnitCode = @activeUnitId"; // 🔹 always filter by active unit

                // Optional: filter by ident if passed
                if (!string.IsNullOrEmpty(ident))
                {
                    query += " AND p.Identifier = @ident";
                }

                // Optional: filter by unit if passed (additional filter)
                if (!string.IsNullOrEmpty(unit))
                {
                    query += " AND p.UnitName = @unit";
                }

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

                            // 🔹 Add row to DataGridView
                            dgv.Rows.Add(
                                counter++,                                    // #
                                rankImage,                                    // Rank Image
                                reader["MilitaryID"].ToString(),             // ID
                                reader["FullName"].ToString(),               // Name
                                reader["goneWhere"].ToString(),              // Gone Where
                                reader["goneDate"] == DBNull.Value
                                    ? ""
                                    : Convert.ToDateTime(reader["goneDate"]).ToString("yyyy-MM-dd"), // Gone Date
                                reader["PersonID"]                           // PersonID
                            );
                        }
                    }
                }
            }
        }



        private void LoadNonExist(string ident)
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
    p.goneWhere,
    p.goneDate,
    r.RankName, 
    r.RankImage
FROM Person p
LEFT JOIN MilitaryRank r 
    ON p.RankID = r.RankID
WHERE p.ExistOrNotExist = 'خارج'
  AND p.Identifier = @ident";



                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ident", ident);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        dgv.Rows.Clear();
                        int counter = 1;

                        while (reader.Read())
                        {
                            // 🔹 Rank Image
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
                                counter++,                                  // #
                                rankImage,                                  // Rank Image
                                reader["MilitaryID"].ToString(),            // ID
                                reader["FullName"].ToString(),
                                reader["goneWhere"].ToString(),
                                reader["goneDate"] == DBNull.Value ? "" : Convert.ToDateTime(reader["goneDate"]).ToString("yyyy-MM-dd"),
                                reader["PersonID"]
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
