namespace SelectLevels
{
    partial class SelectLevel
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SelectLevel));
            this.pnlEasy = new System.Windows.Forms.Panel();
            this.pnlMedium = new System.Windows.Forms.Panel();
            this.pnlHard = new System.Windows.Forms.Panel();
            this.pnlBack = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // pnlEasy
            // 
            this.pnlEasy.BackColor = System.Drawing.Color.Transparent;
            this.pnlEasy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlEasy.Location = new System.Drawing.Point(297, 218);
            this.pnlEasy.Name = "pnlEasy";
            this.pnlEasy.Size = new System.Drawing.Size(392, 79);
            this.pnlEasy.TabIndex = 0;
            this.pnlEasy.Click += new System.EventHandler(this.pnlEasy_Click);
            // 
            // pnlMedium
            // 
            this.pnlMedium.BackColor = System.Drawing.Color.Transparent;
            this.pnlMedium.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlMedium.Location = new System.Drawing.Point(297, 314);
            this.pnlMedium.Name = "pnlMedium";
            this.pnlMedium.Size = new System.Drawing.Size(392, 88);
            this.pnlMedium.TabIndex = 1;
            this.pnlMedium.Click += new System.EventHandler(this.pnlMedium_Click);
            // 
            // pnlHard
            // 
            this.pnlHard.BackColor = System.Drawing.Color.Transparent;
            this.pnlHard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlHard.Location = new System.Drawing.Point(297, 408);
            this.pnlHard.Name = "pnlHard";
            this.pnlHard.Size = new System.Drawing.Size(392, 74);
            this.pnlHard.TabIndex = 2;
            this.pnlHard.Click += new System.EventHandler(this.pnlHard_Click);
            // 
            // pnlBack
            // 
            this.pnlBack.BackColor = System.Drawing.Color.Transparent;
            this.pnlBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlBack.Location = new System.Drawing.Point(347, 513);
            this.pnlBack.Name = "pnlBack";
            this.pnlBack.Size = new System.Drawing.Size(303, 60);
            this.pnlBack.TabIndex = 3;
            this.pnlBack.Click += new System.EventHandler(this.pnlBack_Click);
            // 
            // SelectLevel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.pnlHard);
            this.Controls.Add(this.pnlMedium);
            this.Controls.Add(this.pnlEasy);
            this.Controls.Add(this.pnlBack);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "SelectLevel";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Flappy Bird";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlEasy;
        private System.Windows.Forms.Panel pnlMedium;
        private System.Windows.Forms.Panel pnlHard;
        private System.Windows.Forms.Panel pnlBack;
    }
}

