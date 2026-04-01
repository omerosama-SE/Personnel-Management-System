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
    public partial class FitTestsForm : Form
    {

        DataGridView fitDGV;
        DataGridViewImageColumn imgColFit;
        public FitTestsForm()
        {
            InitializeComponent();

           

            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;  // Set the form border style to fixed single cannot be resized
            this.MaximizeBox = false; // Disable maximize button in the title bar
            this.Text = GlobalVars.activeUnitName;
            this.Icon = AppIconsHelper.appIco;

            CreateHeadLbl(450, 20, "بيان بنتائج اختبارات اللياقة البدنية", 24);

            //
            Label pVlbl3 = new Label
            {
                Location = new Point(680, 100),
                AutoSize = true,
                Text = "ضـــغـــط",
                Font = new Font("pt bold heading", 16, FontStyle.Regular),
                ForeColor = ColorTranslator.FromHtml("#5D8AA8"),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label pVlbl4 = new Label
            {
                Location = new Point(560, 100),
                AutoSize = true,
                Text = "بـــطـــن",
                Font = new Font("pt bold heading", 16, FontStyle.Regular),
                ForeColor = ColorTranslator.FromHtml("#D4A373"),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label pVlbl5 = new Label
            {
                Location = new Point(410, 100),
                AutoSize = true,
                Text = "جـري مـعـدل",
                Font = new Font("pt bold heading", 16, FontStyle.Regular),
                ForeColor = ColorTranslator.FromHtml("#7FB77E"),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label pVlbl6 = new Label
            {
                Location = new Point(300, 100),
                AutoSize = true,
                Text = "عــقــلــة",
                Font = new Font("pt bold heading", 16, FontStyle.Regular),
                ForeColor = ColorTranslator.FromHtml("#A084CA"),
                TextAlign = ContentAlignment.MiddleCenter
            };




            //
            imgColFit = CreateImgGridView("درجة", "Rank");
            fitDGV = CreateDataGridView(10, 140, 1240, 530);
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

            fitDGV.Columns.Add("date", "تاريخ الاختبار");
            fitDGV.Columns["date"].Visible = true;

            fitDGV.Columns.Add("unit", "uni");
            fitDGV.Columns["unit"].Visible = false;



            // When building the columns
            //fitDGV.Columns.Add("PersonID", "PersonID");


            // control width
            fitDGV.Columns["Numbering"].Width = 50;
            fitDGV.Columns["Rank"].Width = 80;
            fitDGV.Columns["Name"].Width = 320;
            fitDGV.Columns["1Count"].Width = 50;
            fitDGV.Columns["1Percent"].Width = 80;
            fitDGV.Columns["2Count"].Width = 50;
            fitDGV.Columns["2Percent"].Width = 80;
            fitDGV.Columns["3Count"].Width = 50;
            fitDGV.Columns["3Percent"].Width = 80;
            fitDGV.Columns["4Count"].Width = 50;
            fitDGV.Columns["4Percent"].Width = 80;
            fitDGV.Columns["TotalPercent"].Width = 123;
            fitDGV.Columns["date"].Width = 123;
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


            this.Controls.Add(pVlbl3);
            this.Controls.Add(pVlbl4);
            this.Controls.Add(pVlbl5);
            this.Controls.Add(pVlbl6);
            fitDGV.RowHeadersWidth = 5;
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
LEFT JOIN MilitaryRank r ON p.RankID = r.RankID
WHERE p.UnitCode = @unitid
ORDER BY f.TestDate DESC;";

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
                            Image rankImage = null;
                            string rankName = reader["RankName"].ToString();
                            if (!string.IsNullOrEmpty(rankName))
                            {
                                rankImage = AppIconsHelper.GetRankIcon(rankName);
                            }

                            // 🔹 Add row to DataGridView
                            fitDGV.Rows.Add(
                                counter++,
                                rankImage,
                                reader["FullName"].ToString(),
                                reader["PushUps"].ToString(),
                                reader["PushUpsPercent"].ToString(),
                                reader["SitUps"].ToString(),
                                reader["SitUpsPercent"].ToString(),
                                reader["Running"].ToString(),
                                reader["RunningPercent"].ToString(),
                                reader["PullUps"].ToString(),
                                reader["PullUpsPercent"].ToString(),
                                reader["TotalPercent"].ToString(),
                                Convert.ToDateTime(reader["TestDate"]).ToString("yyyy-MM-dd"),
                                reader["UnitName"].ToString()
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
                        fitDGV.Rows.Clear();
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

                            fitDGV.Rows.Add(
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
