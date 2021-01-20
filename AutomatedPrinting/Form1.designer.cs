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
            this.lll = new System.Windows.Forms.Label();
            this.bCancel = new System.Windows.Forms.Button();
            this.bStart = new System.Windows.Forms.Button();
            this.txtDetails = new System.Windows.Forms.RichTextBox();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.lblPR = new System.Windows.Forms.Label();
            this.chkSub = new System.Windows.Forms.CheckBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cboPrintName = new System.Windows.Forms.ComboBox();
            this.chkArchive = new System.Windows.Forms.CheckBox();
            this.cboBlank = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cboPrinter = new System.Windows.Forms.ComboBox();
            this.cboFiles = new System.Windows.Forms.ComboBox();
            this.cboSep = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.bArchiveBrowse = new System.Windows.Forms.Button();
            this.txtArchive = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.label1.Location = new System.Drawing.Point(714, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 22);
            this.label1.TabIndex = 0;
            this.label1.Text = "תקיית מקור";
            // 
            // txtDir
            // 
            this.txtDir.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.txtDir.Location = new System.Drawing.Point(64, 25);
            this.txtDir.Name = "txtDir";
            this.txtDir.ReadOnly = true;
            this.txtDir.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtDir.Size = new System.Drawing.Size(525, 21);
            this.txtDir.TabIndex = 1;
            // 
            // btnDir
            // 
            this.btnDir.Location = new System.Drawing.Point(595, 23);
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
            this.label2.Location = new System.Drawing.Point(673, 161);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 22);
            this.label2.TabIndex = 3;
            this.label2.Text = "מגש קבצים";
            // 
            // lll
            // 
            this.lll.AutoSize = true;
            this.lll.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.lll.Location = new System.Drawing.Point(667, 116);
            this.lll.Name = "lll";
            this.lll.Size = new System.Drawing.Size(106, 22);
            this.lll.TabIndex = 5;
            this.lll.Tag = "";
            this.lll.Text = "בחר מדפסת";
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
            // chkSub
            // 
            this.chkSub.AutoSize = true;
            this.chkSub.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.chkSub.Location = new System.Drawing.Point(603, 331);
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
            this.label4.Location = new System.Drawing.Point(560, 293);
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
            this.cboPrintName.Location = new System.Drawing.Point(483, 297);
            this.cboPrintName.Name = "cboPrintName";
            this.cboPrintName.Size = new System.Drawing.Size(45, 21);
            this.cboPrintName.TabIndex = 15;
            this.cboPrintName.SelectedIndexChanged += new System.EventHandler(this.cboPrintName_SelectedIndexChanged);
            // 
            // chkArchive
            // 
            this.chkArchive.AutoSize = true;
            this.chkArchive.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.chkArchive.Location = new System.Drawing.Point(594, 373);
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
            "לא",
            "בין קובץ לקובץ",
            "בין תיקיה לתיקיה",
            "גם בין קבצים וגם בין תיקיות"});
            this.cboBlank.Location = new System.Drawing.Point(373, 259);
            this.cboBlank.Name = "cboBlank";
            this.cboBlank.Size = new System.Drawing.Size(188, 21);
            this.cboBlank.TabIndex = 18;
            this.cboBlank.SelectedIndexChanged += new System.EventHandler(this.cboBlank_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.label5.Location = new System.Drawing.Point(657, 258);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(117, 22);
            this.label5.TabIndex = 17;
            this.label5.Text = "הדפס דף ירוק";
            // 
            // cboPrinter
            // 
            this.cboPrinter.FormattingEnabled = true;
            this.cboPrinter.Location = new System.Drawing.Point(372, 120);
            this.cboPrinter.Name = "cboPrinter";
            this.cboPrinter.Size = new System.Drawing.Size(246, 21);
            this.cboPrinter.TabIndex = 20;
            this.cboPrinter.SelectedIndexChanged += new System.EventHandler(this.cboPrinter_SelectedIndexChanged);
            // 
            // cboFiles
            // 
            this.cboFiles.FormattingEnabled = true;
            this.cboFiles.Location = new System.Drawing.Point(372, 162);
            this.cboFiles.Name = "cboFiles";
            this.cboFiles.Size = new System.Drawing.Size(246, 21);
            this.cboFiles.TabIndex = 24;
            this.cboFiles.SelectedIndexChanged += new System.EventHandler(this.cboFiles_SelectedIndexChanged);
            // 
            // cboSep
            // 
            this.cboSep.FormattingEnabled = true;
            this.cboSep.Location = new System.Drawing.Point(372, 211);
            this.cboSep.Name = "cboSep";
            this.cboSep.Size = new System.Drawing.Size(246, 21);
            this.cboSep.TabIndex = 23;
            this.cboSep.SelectedIndexChanged += new System.EventHandler(this.cboSep_SelectedIndexChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.label6.Location = new System.Drawing.Point(657, 211);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(116, 22);
            this.label6.TabIndex = 25;
            this.label6.Text = "מגש מפרידים";
            // 
            // bArchiveBrowse
            // 
            this.bArchiveBrowse.Location = new System.Drawing.Point(595, 62);
            this.bArchiveBrowse.Name = "bArchiveBrowse";
            this.bArchiveBrowse.Size = new System.Drawing.Size(75, 23);
            this.bArchiveBrowse.TabIndex = 28;
            this.bArchiveBrowse.Text = "בחר תקייה";
            this.bArchiveBrowse.UseVisualStyleBackColor = true;
            this.bArchiveBrowse.Click += new System.EventHandler(this.bArchiveBrowse_Click);
            // 
            // txtArchive
            // 
            this.txtArchive.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.txtArchive.Location = new System.Drawing.Point(64, 64);
            this.txtArchive.Name = "txtArchive";
            this.txtArchive.ReadOnly = true;
            this.txtArchive.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtArchive.Size = new System.Drawing.Size(525, 21);
            this.txtArchive.TabIndex = 27;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.label3.Location = new System.Drawing.Point(707, 60);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(107, 22);
            this.label3.TabIndex = 26;
            this.label3.Text = "תקיית ארכיון";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(813, 626);
            this.Controls.Add(this.bArchiveBrowse);
            this.Controls.Add(this.txtArchive);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.cboFiles);
            this.Controls.Add(this.cboSep);
            this.Controls.Add(this.cboPrinter);
            this.Controls.Add(this.cboBlank);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.chkArchive);
            this.Controls.Add(this.cboPrintName);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.chkSub);
            this.Controls.Add(this.lblPR);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.txtDetails);
            this.Controls.Add(this.bStart);
            this.Controls.Add(this.bCancel);
            this.Controls.Add(this.lll);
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
        private System.Windows.Forms.Label lll;
        private System.Windows.Forms.Button bCancel;
        private System.Windows.Forms.Button bStart;
        private System.Windows.Forms.RichTextBox txtDetails;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label lblPR;
        private System.Windows.Forms.CheckBox chkSub;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cboPrintName;
        private System.Windows.Forms.CheckBox chkArchive;
        private System.Windows.Forms.ComboBox cboBlank;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cboPrinter;
        private System.Windows.Forms.ComboBox cboFiles;
        private System.Windows.Forms.ComboBox cboSep;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button bArchiveBrowse;
        private System.Windows.Forms.TextBox txtArchive;
        private System.Windows.Forms.Label label3;
    }
}

