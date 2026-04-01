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
    public partial class ShootingTestsForm : Form
    {
        DataGridView shootingDGV;
        DataGridViewImageColumn imgColShoot;

        public ShootingTestsForm()
        {
            InitializeComponent();

            
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;  // Set the form border style to fixed single cannot be resized
            this.MaximizeBox = false; // Disable maximize button in the title bar
            this.Text = GlobalVars.activeUnitName;
            this.Icon = AppIconsHelper.appIco;

            CreateHeadLbl(470, 20, "بيـان بنتـائـج الـرمـايـة", 24);

            //
            imgColShoot = CreateImgGridView("درجة", "Rank");
            shootingDGV = CreateDataGridView(85, 90 , 1110, 580);
            shootingDGV.AllowUserToAddRows = false;
            shootingDGV.ReadOnly = true;
            shootingDGV.Columns.Add("Numbering", "م");
            shootingDGV.Columns.Add(imgColShoot);
            shootingDGV.Columns.Add("Name", "الاسـم");

            shootingDGV.Columns.Add("Score", "النتيجة");
            shootingDGV.Columns.Add("ScoreDescri", "التقدير");

            shootingDGV.Columns.Add("date", "تاريخ الاختبار");
            shootingDGV.Columns["date"].Visible = true;




            // When building the columns
            //fitDGV.Columns.Add("PersonID", "PersonID");


            // control width
            shootingDGV.Columns["Numbering"].Width = 50;
            shootingDGV.Columns["Rank"].Width = 150;
            shootingDGV.Columns["Name"].Width = 450;
            shootingDGV.Columns["Score"].Width = 150;
            shootingDGV.Columns["ScoreDescri"].Width = 150;
            shootingDGV.Columns["date"].Width = 150;
            //---------------------------------------

            // control font
            shootingDGV.ColumnHeadersDefaultCellStyle.Font = new Font("PT Bold Heading", 14);
            shootingDGV.DefaultCellStyle.Font = new Font("Segoe UI", 14, FontStyle.Regular);
            //---------------------------------------

            // control height
            shootingDGV.ColumnHeadersHeight = 50;
            shootingDGV.RowTemplate.Height = 40; // Applies to all rows
            shootingDGV.AllowUserToResizeColumns = false;
            shootingDGV.AllowUserToResizeRows = false;
            shootingDGV.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            shootingDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            shootingDGV.EnableHeadersVisualStyles = false;

            shootingDGV.RowHeadersWidth = 5;

            shootingDGV.EnableHeadersVisualStyles = false;
            shootingDGV.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            //fitDGV.ColumnHeadersDefaultCellStyle.BackColor = Color.LightGray;
          
            shootingDGV.DefaultCellStyle.SelectionBackColor = shootingDGV.DefaultCellStyle.BackColor;
            shootingDGV.DefaultCellStyle.SelectionForeColor = shootingDGV.DefaultCellStyle.ForeColor;
            shootingDGV.ClearSelection();

            LoadShootingData();

            shootingDGV.RowHeadersWidth = 5;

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

        private void LoadShootingData()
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
ORDER BY s.TestDate DESC;";


                using (var cmd = new MySqlCommand(query, conn))
                {
                    // 🔹 Bind the parameter
                    cmd.Parameters.AddWithValue("@unitid", GlobalVars.activeCode);

                    using (var reader = cmd.ExecuteReader())
                    {
                        shootingDGV.Rows.Clear();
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

                            shootingDGV.Rows.Add(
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
