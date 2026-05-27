namespace REMI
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
            this.Iesire = new System.Windows.Forms.Button();
            this.Start = new System.Windows.Forms.Button();
            this.REMI = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // Iesire
            // 
            this.Iesire.BackColor = System.Drawing.Color.Black;
            this.Iesire.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("Iesire.BackgroundImage")));
            this.Iesire.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Iesire.CausesValidation = false;
            this.Iesire.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.Iesire.FlatAppearance.BorderSize = 0;
            this.Iesire.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Iesire.Font = new System.Drawing.Font("Ravie", 16.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Iesire.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Iesire.Image = ((System.Drawing.Image)(resources.GetObject("Iesire.Image")));
            this.Iesire.Location = new System.Drawing.Point(380, 433);
            this.Iesire.Name = "Iesire";
            this.Iesire.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Iesire.Size = new System.Drawing.Size(163, 85);
            this.Iesire.TabIndex = 1;
            this.Iesire.Text = "Iesire";
            this.Iesire.UseVisualStyleBackColor = false;
            this.Iesire.Click += new System.EventHandler(this.Iesire_Click);
            // 
            // Start
            // 
            this.Start.BackColor = System.Drawing.SystemColors.Desktop;
            this.Start.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("Start.BackgroundImage")));
            this.Start.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Start.Cursor = System.Windows.Forms.Cursors.Default;
            this.Start.FlatAppearance.BorderSize = 0;
            this.Start.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Start.Font = new System.Drawing.Font("Ravie", 16.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Start.Image = ((System.Drawing.Image)(resources.GetObject("Start.Image")));
            this.Start.Location = new System.Drawing.Point(380, 322);
            this.Start.Margin = new System.Windows.Forms.Padding(0);
            this.Start.Name = "Start";
            this.Start.Size = new System.Drawing.Size(163, 73);
            this.Start.TabIndex = 0;
            this.Start.Text = "Start";
            this.Start.UseVisualStyleBackColor = false;
            this.Start.Click += new System.EventHandler(this.button1_Click);
            // 
            // REMI
            // 
            this.REMI.Font = new System.Drawing.Font("Rockwell", 24F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.REMI.Image = ((System.Drawing.Image)(resources.GetObject("REMI.Image")));
            this.REMI.Location = new System.Drawing.Point(416, 79);
            this.REMI.MaximumSize = new System.Drawing.Size(1000, 1000);
            this.REMI.Name = "REMI";
            this.REMI.Size = new System.Drawing.Size(141, 62);
            this.REMI.TabIndex = 2;
            this.REMI.Text = "REMI";
            this.REMI.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.REMI.UseWaitCursor = true;
            this.REMI.Click += new System.EventHandler(this.label1_Click);
            // 
            // textBox1
            // 
            this.textBox1.BackColor = System.Drawing.SystemColors.Window;
            this.textBox1.Location = new System.Drawing.Point(148, 166);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(131, 22);
            this.textBox1.TabIndex = 3;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Menu;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(894, 727);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.REMI);
            this.Controls.Add(this.Iesire);
            this.Controls.Add(this.Start);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "Remi-joc";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button Start;
        private System.Windows.Forms.Button Iesire;
        public System.Windows.Forms.Label REMI;
        private System.Windows.Forms.TextBox textBox1;
    }
}

