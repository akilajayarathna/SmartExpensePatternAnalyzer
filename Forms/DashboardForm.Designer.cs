namespace SmartExpensePatternAnalyzer.Forms
{
    partial class DashboardForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DashboardForm));
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panelScore = new System.Windows.Forms.Panel();
            this.lblClassification = new System.Windows.Forms.Label();
            this.lblScore = new System.Windows.Forms.Label();
            this.lblTrend = new System.Windows.Forms.Label();
            this.lblTotalSavings = new System.Windows.Forms.Label();
            this.lblTotalExpense = new System.Windows.Forms.Label();
            this.lblTotalIncome = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.formsPlotBar = new ScottPlot.FormsPlot();
            this.formsPlotPie = new ScottPlot.FormsPlot();
            this.formsPlotLine = new ScottPlot.FormsPlot();
            this.lstAlerts = new System.Windows.Forms.ListBox();
            this.cmbYear = new System.Windows.Forms.ComboBox();
            this.lblYear = new System.Windows.Forms.Label();
            this.cmbMonth = new System.Windows.Forms.ComboBox();
            this.btnLoad = new System.Windows.Forms.Button();
            this.lblMonth = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panelScore.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.lblTitle);
            this.panel1.Controls.Add(this.formsPlotBar);
            this.panel1.Controls.Add(this.formsPlotPie);
            this.panel1.Controls.Add(this.formsPlotLine);
            this.panel1.Controls.Add(this.lstAlerts);
            this.panel1.Controls.Add(this.cmbYear);
            this.panel1.Controls.Add(this.lblYear);
            this.panel1.Controls.Add(this.cmbMonth);
            this.panel1.Controls.Add(this.btnLoad);
            this.panel1.Controls.Add(this.lblMonth);
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1308, 1031);
            this.panel1.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(240)))), ((int)(((byte)(255)))));
            this.panel2.Controls.Add(this.panelScore);
            this.panel2.Controls.Add(this.lblTrend);
            this.panel2.Controls.Add(this.lblTotalSavings);
            this.panel2.Controls.Add(this.lblTotalExpense);
            this.panel2.Controls.Add(this.lblTotalIncome);
            this.panel2.Location = new System.Drawing.Point(65, 159);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1175, 116);
            this.panel2.TabIndex = 34;
            // 
            // panelScore
            // 
            this.panelScore.Controls.Add(this.lblClassification);
            this.panelScore.Controls.Add(this.lblScore);
            this.panelScore.Location = new System.Drawing.Point(980, 16);
            this.panelScore.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelScore.Name = "panelScore";
            this.panelScore.Size = new System.Drawing.Size(164, 82);
            this.panelScore.TabIndex = 36;
            // 
            // lblClassification
            // 
            this.lblClassification.AutoSize = true;
            this.lblClassification.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblClassification.Location = new System.Drawing.Point(18, 43);
            this.lblClassification.Name = "lblClassification";
            this.lblClassification.Size = new System.Drawing.Size(115, 23);
            this.lblClassification.TabIndex = 6;
            this.lblClassification.Text = "Classification";
            // 
            // lblScore
            // 
            this.lblScore.AutoSize = true;
            this.lblScore.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblScore.Location = new System.Drawing.Point(18, 10);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(54, 23);
            this.lblScore.TabIndex = 11;
            this.lblScore.Text = "Score";
            // 
            // lblTrend
            // 
            this.lblTrend.AutoSize = true;
            this.lblTrend.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTrend.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(72)))));
            this.lblTrend.Location = new System.Drawing.Point(503, 60);
            this.lblTrend.Name = "lblTrend";
            this.lblTrend.Size = new System.Drawing.Size(70, 28);
            this.lblTrend.TabIndex = 35;
            this.lblTrend.Text = "Trend:";
            // 
            // lblTotalSavings
            // 
            this.lblTotalSavings.AutoSize = true;
            this.lblTotalSavings.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotalSavings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(72)))));
            this.lblTotalSavings.Location = new System.Drawing.Point(32, 60);
            this.lblTotalSavings.Name = "lblTotalSavings";
            this.lblTotalSavings.Size = new System.Drawing.Size(89, 28);
            this.lblTotalSavings.TabIndex = 34;
            this.lblTotalSavings.Text = "Savings:";
            // 
            // lblTotalExpense
            // 
            this.lblTotalExpense.AutoSize = true;
            this.lblTotalExpense.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotalExpense.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(72)))));
            this.lblTotalExpense.Location = new System.Drawing.Point(503, 16);
            this.lblTotalExpense.Name = "lblTotalExpense";
            this.lblTotalExpense.Size = new System.Drawing.Size(94, 28);
            this.lblTotalExpense.TabIndex = 33;
            this.lblTotalExpense.Text = "Expense:";
            // 
            // lblTotalIncome
            // 
            this.lblTotalIncome.AutoSize = true;
            this.lblTotalIncome.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotalIncome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(72)))));
            this.lblTotalIncome.Location = new System.Drawing.Point(32, 16);
            this.lblTotalIncome.Name = "lblTotalIncome";
            this.lblTotalIncome.Size = new System.Drawing.Size(86, 28);
            this.lblTotalIncome.TabIndex = 32;
            this.lblTotalIncome.Text = "Income:";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(561, 17);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(50, 55);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 33;
            this.pictureBox1.TabStop = false;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(60)))), ((int)(((byte)(237)))));
            this.lblTitle.Location = new System.Drawing.Point(643, 30);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(138, 32);
            this.lblTitle.TabIndex = 32;
            this.lblTitle.Text = "Dashboard";
            // 
            // formsPlotBar
            // 
            this.formsPlotBar.Location = new System.Drawing.Point(483, 622);
            this.formsPlotBar.Margin = new System.Windows.Forms.Padding(5);
            this.formsPlotBar.Name = "formsPlotBar";
            this.formsPlotBar.Size = new System.Drawing.Size(513, 338);
            this.formsPlotBar.TabIndex = 27;
            // 
            // formsPlotPie
            // 
            this.formsPlotPie.Location = new System.Drawing.Point(65, 424);
            this.formsPlotPie.Margin = new System.Windows.Forms.Padding(5);
            this.formsPlotPie.Name = "formsPlotPie";
            this.formsPlotPie.Size = new System.Drawing.Size(353, 452);
            this.formsPlotPie.TabIndex = 26;
            // 
            // formsPlotLine
            // 
            this.formsPlotLine.Location = new System.Drawing.Point(440, 391);
            this.formsPlotLine.Margin = new System.Windows.Forms.Padding(5);
            this.formsPlotLine.Name = "formsPlotLine";
            this.formsPlotLine.Size = new System.Drawing.Size(800, 225);
            this.formsPlotLine.TabIndex = 25;
            // 
            // lstAlerts
            // 
            this.lstAlerts.BackColor = System.Drawing.Color.White;
            this.lstAlerts.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstAlerts.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lstAlerts.FormattingEnabled = true;
            this.lstAlerts.ItemHeight = 23;
            this.lstAlerts.Location = new System.Drawing.Point(65, 318);
            this.lstAlerts.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lstAlerts.Name = "lstAlerts";
            this.lstAlerts.Size = new System.Drawing.Size(1175, 23);
            this.lstAlerts.TabIndex = 24;
            // 
            // cmbYear
            // 
            this.cmbYear.FormattingEnabled = true;
            this.cmbYear.Location = new System.Drawing.Point(483, 107);
            this.cmbYear.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbYear.Name = "cmbYear";
            this.cmbYear.Size = new System.Drawing.Size(121, 28);
            this.cmbYear.TabIndex = 22;
            // 
            // lblYear
            // 
            this.lblYear.AutoSize = true;
            this.lblYear.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblYear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(72)))));
            this.lblYear.Location = new System.Drawing.Point(375, 112);
            this.lblYear.Name = "lblYear";
            this.lblYear.Size = new System.Drawing.Size(43, 23);
            this.lblYear.TabIndex = 21;
            this.lblYear.Text = "Year";
            // 
            // cmbMonth
            // 
            this.cmbMonth.FormattingEnabled = true;
            this.cmbMonth.Location = new System.Drawing.Point(189, 107);
            this.cmbMonth.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbMonth.Name = "cmbMonth";
            this.cmbMonth.Size = new System.Drawing.Size(121, 28);
            this.cmbMonth.TabIndex = 20;
            // 
            // btnLoad
            // 
            this.btnLoad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(60)))), ((int)(((byte)(237)))));
            this.btnLoad.FlatAppearance.BorderSize = 0;
            this.btnLoad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoad.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLoad.ForeColor = System.Drawing.Color.White;
            this.btnLoad.Location = new System.Drawing.Point(669, 98);
            this.btnLoad.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(98, 37);
            this.btnLoad.TabIndex = 19;
            this.btnLoad.Text = "Load";
            this.btnLoad.UseVisualStyleBackColor = false;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // lblMonth
            // 
            this.lblMonth.AutoSize = true;
            this.lblMonth.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMonth.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(72)))));
            this.lblMonth.Location = new System.Drawing.Point(61, 112);
            this.lblMonth.Name = "lblMonth";
            this.lblMonth.Size = new System.Drawing.Size(63, 23);
            this.lblMonth.TabIndex = 18;
            this.lblMonth.Text = "Month";
            // 
            // DashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1332, 1055);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "DashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Dashboard";
            this.Load += new System.EventHandler(this.DashboardForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panelScore.ResumeLayout(false);
            this.panelScore.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblTitle;
        private ScottPlot.FormsPlot formsPlotBar;
        private ScottPlot.FormsPlot formsPlotPie;
        private ScottPlot.FormsPlot formsPlotLine;
        private System.Windows.Forms.ListBox lstAlerts;
        private System.Windows.Forms.ComboBox cmbYear;
        private System.Windows.Forms.Label lblYear;
        private System.Windows.Forms.ComboBox cmbMonth;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Label lblMonth;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panelScore;
        private System.Windows.Forms.Label lblClassification;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblTrend;
        private System.Windows.Forms.Label lblTotalSavings;
        private System.Windows.Forms.Label lblTotalExpense;
        private System.Windows.Forms.Label lblTotalIncome;
    }
}