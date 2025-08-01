namespace weatherApp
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.TBCity = new System.Windows.Forms.TextBox();
            this.SearchBtn = new System.Windows.Forms.Button();
            this.lbCondition = new System.Windows.Forms.Label();
            this.lbRegion = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.lbTemp = new System.Windows.Forms.Label();
            this.lbHumidity = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.lbPressure = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.lbSpeed = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.piIcon = new System.Windows.Forms.PictureBox();
            this.label8 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.piIcon)).BeginInit();
            this.SuspendLayout();
            // 
            // TBCity
            // 
            this.TBCity.BackColor = System.Drawing.Color.AliceBlue;
            this.TBCity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TBCity.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TBCity.Location = new System.Drawing.Point(120, 131);
            this.TBCity.Name = "TBCity";
            this.TBCity.Size = new System.Drawing.Size(185, 26);
            this.TBCity.TabIndex = 1;
            // 
            // SearchBtn
            // 
            this.SearchBtn.BackColor = System.Drawing.Color.Transparent;
            this.SearchBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SearchBtn.Font = new System.Drawing.Font("Trebuchet MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SearchBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.SearchBtn.Location = new System.Drawing.Point(328, 131);
            this.SearchBtn.Name = "SearchBtn";
            this.SearchBtn.Size = new System.Drawing.Size(75, 26);
            this.SearchBtn.TabIndex = 2;
            this.SearchBtn.Text = "Search";
            this.SearchBtn.UseVisualStyleBackColor = false;
            this.SearchBtn.Click += new System.EventHandler(this.SearchBtn_Click);
            // 
            // lbCondition
            // 
            this.lbCondition.AutoSize = true;
            this.lbCondition.BackColor = System.Drawing.Color.Transparent;
            this.lbCondition.Font = new System.Drawing.Font("Trebuchet MS", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCondition.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.lbCondition.Location = new System.Drawing.Point(51, 240);
            this.lbCondition.Name = "lbCondition";
            this.lbCondition.Size = new System.Drawing.Size(101, 27);
            this.lbCondition.TabIndex = 3;
            this.lbCondition.Text = "Condition";
            // 
            // lbRegion
            // 
            this.lbRegion.AutoSize = true;
            this.lbRegion.BackColor = System.Drawing.Color.Transparent;
            this.lbRegion.Font = new System.Drawing.Font("Trebuchet MS", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbRegion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.lbRegion.Location = new System.Drawing.Point(51, 204);
            this.lbRegion.Name = "lbRegion";
            this.lbRegion.Size = new System.Drawing.Size(73, 27);
            this.lbRegion.TabIndex = 4;
            this.lbRegion.Text = "Region";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.Font = new System.Drawing.Font("Trebuchet MS", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.label11.Location = new System.Drawing.Point(51, 277);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(144, 27);
            this.label11.TabIndex = 5;
            this.label11.Text = "Temperature :";
            // 
            // lbTemp
            // 
            this.lbTemp.AutoSize = true;
            this.lbTemp.BackColor = System.Drawing.Color.Transparent;
            this.lbTemp.Font = new System.Drawing.Font("Trebuchet MS", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTemp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.lbTemp.Location = new System.Drawing.Point(201, 277);
            this.lbTemp.Name = "lbTemp";
            this.lbTemp.Size = new System.Drawing.Size(48, 27);
            this.lbTemp.TabIndex = 6;
            this.lbTemp.Text = "N/A";
            // 
            // lbHumidity
            // 
            this.lbHumidity.AutoSize = true;
            this.lbHumidity.BackColor = System.Drawing.Color.Transparent;
            this.lbHumidity.Font = new System.Drawing.Font("Trebuchet MS", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbHumidity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.lbHumidity.Location = new System.Drawing.Point(201, 315);
            this.lbHumidity.Name = "lbHumidity";
            this.lbHumidity.Size = new System.Drawing.Size(48, 27);
            this.lbHumidity.TabIndex = 8;
            this.lbHumidity.Text = "N/A";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.Transparent;
            this.label13.Font = new System.Drawing.Font("Trebuchet MS", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.label13.Location = new System.Drawing.Point(51, 315);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(109, 27);
            this.label13.TabIndex = 7;
            this.label13.Text = "Humidity :";
            // 
            // lbPressure
            // 
            this.lbPressure.AutoSize = true;
            this.lbPressure.BackColor = System.Drawing.Color.Transparent;
            this.lbPressure.Font = new System.Drawing.Font("Trebuchet MS", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPressure.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.lbPressure.Location = new System.Drawing.Point(465, 315);
            this.lbPressure.Name = "lbPressure";
            this.lbPressure.Size = new System.Drawing.Size(48, 27);
            this.lbPressure.TabIndex = 12;
            this.lbPressure.Text = "N/A";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.Transparent;
            this.label14.Font = new System.Drawing.Font("Trebuchet MS", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.label14.Location = new System.Drawing.Point(323, 315);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(106, 27);
            this.label14.TabIndex = 11;
            this.label14.Text = "Pressure :";
            // 
            // lbSpeed
            // 
            this.lbSpeed.AutoSize = true;
            this.lbSpeed.BackColor = System.Drawing.Color.Transparent;
            this.lbSpeed.Font = new System.Drawing.Font("Trebuchet MS", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSpeed.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.lbSpeed.Location = new System.Drawing.Point(465, 277);
            this.lbSpeed.Name = "lbSpeed";
            this.lbSpeed.Size = new System.Drawing.Size(48, 27);
            this.lbSpeed.TabIndex = 10;
            this.lbSpeed.Text = "N/A";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.BackColor = System.Drawing.Color.Transparent;
            this.label16.Font = new System.Drawing.Font("Trebuchet MS", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.label16.Location = new System.Drawing.Point(323, 277);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(136, 27);
            this.label16.TabIndex = 9;
            this.label16.Text = "Wind Speed :";
            // 
            // piIcon
            // 
            this.piIcon.BackColor = System.Drawing.Color.Transparent;
            this.piIcon.Location = new System.Drawing.Point(56, 160);
            this.piIcon.Name = "piIcon";
            this.piIcon.Size = new System.Drawing.Size(58, 30);
            this.piIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.piIcon.TabIndex = 13;
            this.piIcon.TabStop = false;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Trebuchet MS", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.label8.Location = new System.Drawing.Point(51, 129);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(63, 27);
            this.label8.TabIndex = 14;
            this.label8.Text = "City :";
            // 
            // Form1
            // 
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(846, 496);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.piIcon);
            this.Controls.Add(this.lbPressure);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.lbSpeed);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.lbHumidity);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.lbTemp);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.lbRegion);
            this.Controls.Add(this.lbCondition);
            this.Controls.Add(this.SearchBtn);
            this.Controls.Add(this.TBCity);
            this.DoubleBuffered = true;
            ((System.ComponentModel.ISupportInitialize)(this.piIcon)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label labelSunrise;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label labelSunset;
        private System.Windows.Forms.Label labelPressure;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label labelSpeed;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.PictureBox picIcon;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox TBCity;
        private System.Windows.Forms.Button SearchBtn;
        private System.Windows.Forms.Label lbCondition;
        private System.Windows.Forms.Label lbRegion;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label lbTemp;
        private System.Windows.Forms.Label lbHumidity;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label lbPressure;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label lbSpeed;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.PictureBox piIcon;
        private System.Windows.Forms.Label label8;
    }
}

