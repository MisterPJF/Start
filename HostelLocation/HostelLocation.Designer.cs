namespace HostelLocation
{
    partial class HostelLocation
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HostelLocation));
            this.btnLondon = new System.Windows.Forms.Button();
            this.btnSelect = new System.Windows.Forms.Button();
            this.btnDublin = new System.Windows.Forms.Button();
            this.lblHostel = new System.Windows.Forms.Label();
            this.lblChoice = new System.Windows.Forms.Label();
            this.lblDone = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            this.picLondon = new System.Windows.Forms.PictureBox();
            this.picDublin = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.picLondon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picDublin)).BeginInit();
            this.SuspendLayout();
            // 
            // btnLondon
            // 
            this.btnLondon.BackColor = System.Drawing.Color.Moccasin;
            this.btnLondon.Location = new System.Drawing.Point(238, 250);
            this.btnLondon.Name = "btnLondon";
            this.btnLondon.Size = new System.Drawing.Size(75, 23);
            this.btnLondon.TabIndex = 0;
            this.btnLondon.Text = "London Hostel";
            this.btnLondon.UseVisualStyleBackColor = false;
            this.btnLondon.Click += new System.EventHandler(this.btnLondon_Click);
            // 
            // btnSelect
            // 
            this.btnSelect.BackColor = System.Drawing.Color.Moccasin;
            this.btnSelect.Location = new System.Drawing.Point(365, 250);
            this.btnSelect.Name = "btnSelect";
            this.btnSelect.Size = new System.Drawing.Size(75, 23);
            this.btnSelect.TabIndex = 1;
            this.btnSelect.Text = "Select Location";
            this.btnSelect.UseVisualStyleBackColor = false;
            this.btnSelect.Click += new System.EventHandler(this.btnSelect_Click);
            // 
            // btnDublin
            // 
            this.btnDublin.BackColor = System.Drawing.Color.Moccasin;
            this.btnDublin.Location = new System.Drawing.Point(487, 250);
            this.btnDublin.Name = "btnDublin";
            this.btnDublin.Size = new System.Drawing.Size(75, 23);
            this.btnDublin.TabIndex = 2;
            this.btnDublin.Text = "Dublin Hostel";
            this.btnDublin.UseVisualStyleBackColor = false;
            this.btnDublin.Click += new System.EventHandler(this.btnDublin_Click);
            // 
            // lblHostel
            // 
            this.lblHostel.AutoSize = true;
            this.lblHostel.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHostel.Location = new System.Drawing.Point(268, 38);
            this.lblHostel.Name = "lblHostel";
            this.lblHostel.Size = new System.Drawing.Size(264, 26);
            this.lblHostel.TabIndex = 3;
            this.lblHostel.Text = "Select a Hostel location";
            this.lblHostel.Visible = false;
            // 
            // lblChoice
            // 
            this.lblChoice.AutoSize = true;
            this.lblChoice.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChoice.Location = new System.Drawing.Point(175, 293);
            this.lblChoice.Name = "lblChoice";
            this.lblChoice.Size = new System.Drawing.Size(451, 26);
            this.lblChoice.TabIndex = 4;
            this.lblChoice.Text = "Identify your choice and then select a location";
            // 
            // lblDone
            // 
            this.lblDone.AutoSize = true;
            this.lblDone.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDone.Location = new System.Drawing.Point(223, 345);
            this.lblDone.Name = "lblDone";
            this.lblDone.Size = new System.Drawing.Size(355, 26);
            this.lblDone.TabIndex = 5;
            this.lblDone.Text = "You have selected a hostel location";
            this.lblDone.Visible = false;
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.Moccasin;
            this.btnExit.Location = new System.Drawing.Point(363, 381);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(75, 23);
            this.btnExit.TabIndex = 6;
            this.btnExit.Text = "Exit Window";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // picLondon
            // 
            this.picLondon.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("picLondon.BackgroundImage")));
            this.picLondon.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picLondon.Location = new System.Drawing.Point(211, 94);
            this.picLondon.Name = "picLondon";
            this.picLondon.Size = new System.Drawing.Size(180, 150);
            this.picLondon.TabIndex = 7;
            this.picLondon.TabStop = false;
            this.picLondon.Visible = false;
            // 
            // picDublin
            // 
            this.picDublin.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("picDublin.BackgroundImage")));
            this.picDublin.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picDublin.Location = new System.Drawing.Point(409, 94);
            this.picDublin.Name = "picDublin";
            this.picDublin.Size = new System.Drawing.Size(180, 150);
            this.picDublin.TabIndex = 8;
            this.picDublin.TabStop = false;
            this.picDublin.Visible = false;
            // 
            // HostelLocation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Beige;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.picDublin);
            this.Controls.Add(this.picLondon);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.lblDone);
            this.Controls.Add(this.lblChoice);
            this.Controls.Add(this.lblHostel);
            this.Controls.Add(this.btnDublin);
            this.Controls.Add(this.btnSelect);
            this.Controls.Add(this.btnLondon);
            this.Name = "HostelLocation";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.picLondon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picDublin)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnLondon;
        private System.Windows.Forms.Button btnSelect;
        private System.Windows.Forms.Button btnDublin;
        private System.Windows.Forms.Label lblHostel;
        private System.Windows.Forms.Label lblChoice;
        private System.Windows.Forms.Label lblDone;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.PictureBox picLondon;
        private System.Windows.Forms.PictureBox picDublin;
    }
}

