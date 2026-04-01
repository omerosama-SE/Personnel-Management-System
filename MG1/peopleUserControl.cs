using Microsoft.VisualBasic.Devices;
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
    public partial class peopleCard : UserControl
    {
        public peopleCard()
        {
            InitializeComponent();
            this.BackColor = Color.White;
            this.BorderStyle = BorderStyle.FixedSingle;
            Padding = new Padding(10);

            createSearchContainer();
        }

        Label id;
        PictureBox searchImgBx;
        PictureBox availabeImgBx;
        PictureBox rankImgBx;
        Label personIdLbl;
        Label personNameLbl;

        public void createSearchContainer()
        {
            
            searchImgBx = new PictureBox
            {
                SizeMode = PictureBoxSizeMode.StretchImage,
                Size = new Size(24, 24),
                Location = new Point(10, 20),
                Cursor = Cursors.Hand
            };

            availabeImgBx = new PictureBox
            {
                Size = new Size(15, 15),
                Location = new Point(40, 20) 
            };

           
            id = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(70, 20)
            };

            rankImgBx = new PictureBox
            {
                SizeMode = PictureBoxSizeMode.Zoom,
                Size = new Size(32, 32),
                Location = new Point(100, 20)
            };

            personIdLbl = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 10),
                Location = new Point(150, 20)
            };

            personNameLbl = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Italic),
                Location = new Point(200, 20)
            };

         
            

            this.Controls.Add(id);
            this.Controls.Add(personIdLbl);
            this.Controls.Add(personNameLbl);
            this.Controls.Add(searchImgBx);
            this.Controls.Add(availabeImgBx);
            this.Controls.Add(rankImgBx);
        }

        // Properties
        public string LabelTitle
        {
            get => id.Text;
            set => id.Text = value;
        }

        public string PersonId
        {
            get => personIdLbl.Text;
            set => personIdLbl.Text = value;
        }

        public string PersonName
        {
            get => personNameLbl.Text;
            set => personNameLbl.Text = value;
        }

        public Image Available
        {
            get => availabeImgBx.Image;
            set => availabeImgBx.Image = value;
        }

        public Image RankImage
        {
            get => rankImgBx.Image;
            set => rankImgBx.Image = value;
        }
    }

}
