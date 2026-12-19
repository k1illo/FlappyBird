namespace MenuForm
{
    partial class MenuForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MenuForm));
            this.pnlLevels = new System.Windows.Forms.Panel();
            this.pnlPlay = new System.Windows.Forms.Panel();
            this.pnlExit = new System.Windows.Forms.Panel();
            this.pnlSettings = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // pnlLevels
            // 
            this.pnlLevels.BackColor = System.Drawing.Color.Transparent;
            this.pnlLevels.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlLevels.Location = new System.Drawing.Point(290, 368);
            this.pnlLevels.Name = "pnlLevels";
            this.pnlLevels.Size = new System.Drawing.Size(405, 70);
            this.pnlLevels.TabIndex = 0;
            this.pnlLevels.Click += new System.EventHandler(this.pnlLevels_Click);
            // 
            // pnlPlay
            // 
            this.pnlPlay.BackColor = System.Drawing.Color.Transparent;
            this.pnlPlay.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlPlay.Location = new System.Drawing.Point(269, 273);
            this.pnlPlay.Name = "pnlPlay";
            this.pnlPlay.Size = new System.Drawing.Size(463, 81);
            this.pnlPlay.TabIndex = 1;
            this.pnlPlay.Click += new System.EventHandler(this.pnlPlay_Click);
            // 
            // pnlExit
            // 
            this.pnlExit.BackColor = System.Drawing.Color.Transparent;
            this.pnlExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlExit.Location = new System.Drawing.Point(290, 511);
            this.pnlExit.Name = "pnlExit";
            this.pnlExit.Size = new System.Drawing.Size(405, 61);
            this.pnlExit.TabIndex = 2;
            this.pnlExit.Click += new System.EventHandler(this.pnlExit_Click);
            // 
            // pnlSettings
            // 
            this.pnlSettings.BackColor = System.Drawing.Color.Transparent;
            this.pnlSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlSettings.Location = new System.Drawing.Point(290, 444);
            this.pnlSettings.Name = "pnlSettings";
            this.pnlSettings.Size = new System.Drawing.Size(405, 61);
            this.pnlSettings.TabIndex = 3;
            this.pnlSettings.Click += new System.EventHandler(this.pnlSettings_Click);
            // 
            // MenuForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(5)))), ((int)(((byte)(8)))));
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.pnlSettings);
            this.Controls.Add(this.pnlExit);
            this.Controls.Add(this.pnlPlay);
            this.Controls.Add(this.pnlLevels);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "MenuForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Flappy Bird";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlLevels;
        private System.Windows.Forms.Panel pnlPlay;
        private System.Windows.Forms.Panel pnlExit;
        private System.Windows.Forms.Panel pnlSettings;
    }
}

