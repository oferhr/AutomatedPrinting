namespace AutomatedPrinting
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.txtDir = new System.Windows.Forms.TextBox();
            this.btnDir = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.cboTrays = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.bCancel = new System.Windows.Forms.Button();
            this.bStart = new System.Windows.Forms.Button();
            this.txtDetails = new System.Windows.Forms.RichTextBox();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.lblPR = new System.Windows.Forms.Label();
            this.cboMain = new System.Windows.Forms.ComboBox();
            this.chkSub = new System.Windows.Forms.CheckBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cboPrintName = new System.Windows.Forms.ComboBox();
            this.chkArchive = new System.Windows.Forms.CheckBox();
            this.cboBlank = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.chbDirs = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.label1.Location = new System.Drawing.Point(714, 58);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 22);
            this.label1.TabIndex = 0;
            this.label1.Text = "תקיית מקור";
            // 
            // txtDir
            // 
            this.txtDir.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.txtDir.Location = new System.Drawing.Point(66, 60);
            this.txtDir.Name = "txtDir";
            this.txtDir.ReadOnly = true;
            this.txtDir.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtDir.Size = new System.Drawing.Size(525, 21);
            this.txtDir.TabIndex = 1;
            // 
            // btnDir
            // 
            this.btnDir.Location = new System.Drawing.Point(597, 58);
            this.btnDir.Name = "btnDir";
            this.btnDir.Size = new System.Drawing.Size(75, 23);
            this.btnDir.TabIndex = 2;
            this.btnDir.Text = "בחר תקייה";
            this.btnDir.UseVisualStyleBackColor = true;
            this.btnDir.Click += new System.EventHandler(this.btnDir_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.label2.Location = new System.Drawing.Point(678, 148);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(136, 22);
            this.label2.TabIndex = 3;
            this.label2.Text = "מדפסת לחוצצים";
            // 
            // cboTrays
            // 
            this.cboTrays.FormattingEnabled = true;
            this.cboTrays.Location = new System.Drawing.Point(377, 148);
            this.cboTrays.Name = "cboTrays";
            this.cboTrays.Size = new System.Drawing.Size(265, 21);
            this.cboTrays.TabIndex = 4;
            this.cboTrays.SelectedIndexChanged += new System.EventHandler(this.cboTrays_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.label3.Location = new System.Drawing.Point(686, 104);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(131, 22);
            this.label3.TabIndex = 5;
            this.label3.Text = "מדפסת לקבצים";
            // 
            // bCancel
            // 
            this.bCancel.Location = new System.Drawing.Point(301, 415);
            this.bCancel.Name = "bCancel";
            this.bCancel.Size = new System.Drawing.Size(75, 23);
            this.bCancel.TabIndex = 7;
            this.bCancel.Text = "סגור";
            this.bCancel.UseVisualStyleBackColor = true;
            this.bCancel.Click += new System.EventHandler(this.bCancel_Click);
            // 
            // bStart
            // 
            this.bStart.Location = new System.Drawing.Point(432, 415);
            this.bStart.Name = "bStart";
            this.bStart.Size = new System.Drawing.Size(75, 23);
            this.bStart.TabIndex = 8;
            this.bStart.Text = "התחל";
            this.bStart.UseVisualStyleBackColor = true;
            this.bStart.Click += new System.EventHandler(this.bStart_Click);
            // 
            // txtDetails
            // 
            this.txtDetails.BackColor = System.Drawing.Color.Silver;
            this.txtDetails.Location = new System.Drawing.Point(12, 495);
            this.txtDetails.Name = "txtDetails";
            this.txtDetails.ReadOnly = true;
            this.txtDetails.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.txtDetails.Size = new System.Drawing.Size(770, 119);
            this.txtDetails.TabIndex = 9;
            this.txtDetails.Text = "";
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(93, 457);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(526, 23);
            this.progressBar1.Step = 1;
            this.progressBar1.TabIndex = 10;
            // 
            // lblPR
            // 
            this.lblPR.AutoSize = true;
            this.lblPR.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.lblPR.Location = new System.Drawing.Point(648, 460);
            this.lblPR.Name = "lblPR";
            this.lblPR.Size = new System.Drawing.Size(64, 20);
            this.lblPR.TabIndex = 11;
            this.lblPR.Text = "0 / 100";
            // 
            // cboMain
            // 
            this.cboMain.FormattingEnabled = true;
            this.cboMain.Location = new System.Drawing.Point(377, 103);
            this.cboMain.Name = "cboMain";
            this.cboMain.Size = new System.Drawing.Size(265, 21);
            this.cboMain.TabIndex = 12;
            this.cboMain.SelectedIndexChanged += new System.EventHandler(this.cboMain_SelectedIndexChanged);
            // 
            // chkSub
            // 
            this.chkSub.AutoSize = true;
            this.chkSub.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.chkSub.Location = new System.Drawing.Point(630, 289);
            this.chkSub.Name = "chkSub";
            this.chkSub.Size = new System.Drawing.Size(171, 26);
            this.chkSub.TabIndex = 13;
            this.chkSub.Text = "חפש בתתי תיקיות";
            this.chkSub.UseVisualStyleBackColor = true;
            this.chkSub.CheckedChanged += new System.EventHandler(this.chkSub_CheckedChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.label4.Location = new System.Drawing.Point(587, 255);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(214, 22);
            this.label4.TabIndex = 14;
            this.label4.Text = "הדפסת שם קובץ בדף ירוק";
            // 
            // cboPrintName
            // 
            this.cboPrintName.FormattingEnabled = true;
            this.cboPrintName.Items.AddRange(new object[] {
            "כן",
            "לא"});
            this.cboPrintName.Location = new System.Drawing.Point(525, 259);
            this.cboPrintName.Name = "cboPrintName";
            this.cboPrintName.Size = new System.Drawing.Size(45, 21);
            this.cboPrintName.TabIndex = 15;
            this.cboPrintName.SelectedIndexChanged += new System.EventHandler(this.cboPrintName_SelectedIndexChanged);
            // 
            // chkArchive
            // 
            this.chkArchive.AutoSize = true;
            this.chkArchive.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.chkArchive.Location = new System.Drawing.Point(621, 331);
            this.chkArchive.Name = "chkArchive";
            this.chkArchive.Size = new System.Drawing.Size(180, 26);
            this.chkArchive.TabIndex = 16;
            this.chkArchive.Text = "הכנת תיקיה לארכיון";
            this.chkArchive.UseVisualStyleBackColor = true;
            this.chkArchive.CheckedChanged += new System.EventHandler(this.chkArchive_CheckedChanged);
            // 
            // cboBlank
            // 
            this.cboBlank.FormattingEnabled = true;
            this.cboBlank.Items.AddRange(new object[] {
            "כן",
            "לא"});
            this.cboBlank.Location = new System.Drawing.Point(622, 221);
            this.cboBlank.Name = "cboBlank";
            this.cboBlank.Size = new System.Drawing.Size(45, 21);
            this.cboBlank.TabIndex = 18;
            this.cboBlank.SelectedIndexChanged += new System.EventHandler(this.cboBlank_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.label5.Location = new System.Drawing.Point(684, 217);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(117, 22);
            this.label5.TabIndex = 17;
            this.label5.Text = "הדפס דף ירוק";
            // 
            // chbDirs
            // 
            this.chbDirs.AutoSize = true;
            this.chbDirs.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.chbDirs.Location = new System.Drawing.Point(621, 373);
            this.chbDirs.Name = "chbDirs";
            this.chbDirs.Size = new System.Drawing.Size(173, 26);
            this.chbDirs.TabIndex = 19;
            this.chbDirs.Text = "הדפסה לפי תיקיות";
            this.chbDirs.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(813, 626);
            this.Controls.Add(this.chbDirs);
            this.Controls.Add(this.cboBlank);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.chkArchive);
            this.Controls.Add(this.cboPrintName);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.chkSub);
            this.Controls.Add(this.cboMain);
            this.Controls.Add(this.lblPR);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.txtDetails);
            this.Controls.Add(this.bStart);
            this.Controls.Add(this.bCancel);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cboTrays);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnDir);
            this.Controls.Add(this.txtDir);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtDir;
        private System.Windows.Forms.Button btnDir;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cboTrays;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button bCancel;
        private System.Windows.Forms.Button bStart;
        private System.Windows.Forms.RichTextBox txtDetails;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label lblPR;
        private System.Windows.Forms.ComboBox cboMain;
        private System.Windows.Forms.CheckBox chkSub;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cboPrintName;
        private System.Windows.Forms.CheckBox chkArchive;
        private System.Windows.Forms.ComboBox cboBlank;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.CheckBox chbDirs;
    }
}

