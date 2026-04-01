
using MySql.Data.MySqlClient;

namespace PMapp
{
    partial class LoginForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            lbl1 = new Label();
            lbl2 = new Label();
            pnl1 = new Panel();
            lnklbl1 = new LinkLabel();
            btn1 = new Button();
            txtbx2 = new TextBox();
            txtbx1 = new TextBox();
            lbl6 = new Label();
            lbl4 = new Label();
            lbl3 = new Label();
            lbl5 = new Label();
            pictureBox1 = new PictureBox();
            pnl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lbl1
            // 
            lbl1.AutoSize = true;
            lbl1.FlatStyle = FlatStyle.Flat;
            lbl1.Font = new Font("PT Bold Heading", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 178);
            lbl1.Location = new Point(202, 12);
            lbl1.Name = "lbl1";
            lbl1.RightToLeft = RightToLeft.Yes;
            lbl1.Size = new Size(134, 38);
            lbl1.TabIndex = 0;
            lbl1.Text = "أهـــــلاً بـــــك";
            lbl1.TextAlign = ContentAlignment.MiddleCenter;
            lbl1.Click += label1_Click;
            // 
            // lbl2
            // 
            lbl2.AutoSize = true;
            lbl2.FlatStyle = FlatStyle.Flat;
            lbl2.Font = new Font("PT Bold Heading", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 178);
            lbl2.Location = new Point(160, 94);
            lbl2.Name = "lbl2";
            lbl2.RightToLeft = RightToLeft.Yes;
            lbl2.Size = new Size(241, 38);
            lbl2.TabIndex = 0;
            lbl2.Text = "إدارة الوقـود للقـوات المسلحـة";
            lbl2.Click += label1_Click;
            // 
            // pnl1
            // 
            pnl1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnl1.BackColor = Color.White;
            pnl1.BackgroundImageLayout = ImageLayout.Zoom;
            pnl1.BorderStyle = BorderStyle.FixedSingle;
            pnl1.Controls.Add(lnklbl1);
            pnl1.Controls.Add(btn1);
            pnl1.Controls.Add(txtbx2);
            pnl1.Controls.Add(txtbx1);
            pnl1.Controls.Add(lbl6);
            pnl1.Controls.Add(lbl4);
            pnl1.Controls.Add(lbl3);
            pnl1.Location = new Point(12, 146);
            pnl1.Name = "pnl1";
            pnl1.Size = new Size(526, 294);
            pnl1.TabIndex = 1;
            // 
            // lnklbl1
            // 
            lnklbl1.AutoSize = true;
            lnklbl1.DisabledLinkColor = Color.Red;
            lnklbl1.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lnklbl1.ForeColor = Color.Black;
            lnklbl1.LinkColor = Color.Red;
            lnklbl1.Location = new Point(139, 262);
            lnklbl1.Name = "lnklbl1";
            lnklbl1.Size = new Size(249, 20);
            lnklbl1.TabIndex = 6;
            lnklbl1.TabStop = true;
            lnklbl1.Text = "لا توجد بيانات ؟ قم بتسجيل وحدتك أولاً";
            lnklbl1.VisitedLinkColor = Color.Red;
            lnklbl1.LinkClicked += lnklbl1_LinkClicked;
            // 
            // btn1
            // 
            btn1.BackColor = Color.Black;
            btn1.Font = new Font("PT Bold Heading", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 178);
            btn1.ForeColor = Color.White;
            btn1.Location = new Point(20, 204);
            btn1.Name = "btn1";
            btn1.Size = new Size(481, 52);
            btn1.TabIndex = 5;
            btn1.Text = "تسجيل الدخول";
            btn1.UseVisualStyleBackColor = false;
            btn1.Click += loginBtn_Click;
            // 
            // txtbx2
            // 
            txtbx2.BackColor = Color.White;
            txtbx2.CausesValidation = false;
            txtbx2.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtbx2.Location = new Point(20, 162);
            txtbx2.Name = "txtbx2";
            txtbx2.PasswordChar = '*';
            txtbx2.RightToLeft = RightToLeft.No;
            txtbx2.Size = new Size(478, 33);
            txtbx2.TabIndex = 1;
            txtbx2.TextChanged += txtbx2_TextChanged;
            // 
            // txtbx1
            // 
            txtbx1.BackColor = Color.White;
            txtbx1.CausesValidation = false;
            txtbx1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtbx1.Location = new Point(20, 86);
            txtbx1.Name = "txtbx1";
            txtbx1.RightToLeft = RightToLeft.No;
            txtbx1.Size = new Size(478, 33);
            txtbx1.TabIndex = 0;
            txtbx1.TextChanged += txtbx1_TextChanged;
            // 
            // lbl6
            // 
            lbl6.AutoSize = true;
            lbl6.FlatStyle = FlatStyle.Flat;
            lbl6.Font = new Font("PT Bold Heading", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 178);
            lbl6.Location = new Point(391, 121);
            lbl6.Name = "lbl6";
            lbl6.RightToLeft = RightToLeft.Yes;
            lbl6.Size = new Size(110, 38);
            lbl6.TabIndex = 3;
            lbl6.Text = "كلمة المرور :";
            lbl6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbl4
            // 
            lbl4.AutoSize = true;
            lbl4.FlatStyle = FlatStyle.Flat;
            lbl4.Font = new Font("PT Bold Heading", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 178);
            lbl4.Location = new Point(366, 45);
            lbl4.Name = "lbl4";
            lbl4.RightToLeft = RightToLeft.Yes;
            lbl4.Size = new Size(135, 38);
            lbl4.TabIndex = 3;
            lbl4.Text = "اسم المستخدم :";
            lbl4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbl3
            // 
            lbl3.AutoSize = true;
            lbl3.BackColor = Color.Transparent;
            lbl3.FlatStyle = FlatStyle.Flat;
            lbl3.Font = new Font("PT Bold Heading", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 178);
            lbl3.Location = new Point(182, 3);
            lbl3.Name = "lbl3";
            lbl3.RightToLeft = RightToLeft.Yes;
            lbl3.Size = new Size(159, 38);
            lbl3.TabIndex = 2;
            lbl3.Text = "تسجيــل الدخــول";
            lbl3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbl5
            // 
            lbl5.AutoSize = true;
            lbl5.FlatStyle = FlatStyle.Flat;
            lbl5.Font = new Font("PT Bold Heading", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 178);
            lbl5.Location = new Point(242, 53);
            lbl5.Name = "lbl5";
            lbl5.RightToLeft = RightToLeft.Yes;
            lbl5.Size = new Size(47, 38);
            lbl5.TabIndex = 0;
            lbl5.Text = "فـي";
            lbl5.Click += label1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = ImageLayout.Center;
            pictureBox1.Location = new Point(-34, 1);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(130, 101);
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(550, 446);
            Controls.Add(pictureBox1);
            Controls.Add(pnl1);
            Controls.Add(lbl5);
            Controls.Add(lbl2);
            Controls.Add(lbl1);
            DoubleBuffered = true;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            Load += LoginForm_Load;
            pnl1.ResumeLayout(false);
            pnl1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            
        }

        #endregion

        private Label lbl1;
        private Label lbl2;
        private Panel pnl1;
        private Label lbl3;
        private TextBox txtbx1;
        private Label lbl4;
        private Label lbl5;
        private Label lbl6;
        private TextBox txtbx2;
        private LinkLabel lnklbl1;
        private Button btn1;
        private PictureBox pictureBox1;
    }
}
