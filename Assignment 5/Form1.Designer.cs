namespace Assignment_5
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
            this.coinFlipHeads = new System.Windows.Forms.PictureBox();
            this.coinFlipTails = new System.Windows.Forms.PictureBox();
            this.Headbutton = new System.Windows.Forms.Button();
            this.Tailsbutton = new System.Windows.Forms.Button();
            this.Exitbutton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.coinFlipHeads)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.coinFlipTails)).BeginInit();
            this.SuspendLayout();
            // 
            // coinFlipHeads
            // 
            this.coinFlipHeads.Image = ((System.Drawing.Image)(resources.GetObject("coinFlipHeads.Image")));
            this.coinFlipHeads.Location = new System.Drawing.Point(21, 22);
            this.coinFlipHeads.Name = "coinFlipHeads";
            this.coinFlipHeads.Size = new System.Drawing.Size(95, 92);
            this.coinFlipHeads.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.coinFlipHeads.TabIndex = 0;
            this.coinFlipHeads.TabStop = false;
            // 
            // coinFlipTails
            // 
            this.coinFlipTails.Image = ((System.Drawing.Image)(resources.GetObject("coinFlipTails.Image")));
            this.coinFlipTails.Location = new System.Drawing.Point(175, 22);
            this.coinFlipTails.Name = "coinFlipTails";
            this.coinFlipTails.Size = new System.Drawing.Size(95, 92);
            this.coinFlipTails.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.coinFlipTails.TabIndex = 1;
            this.coinFlipTails.TabStop = false;
            this.coinFlipTails.Click += new System.EventHandler(this.coinFlipTails_Click);
            // 
            // Headbutton
            // 
            this.Headbutton.Location = new System.Drawing.Point(21, 131);
            this.Headbutton.Name = "Headbutton";
            this.Headbutton.Size = new System.Drawing.Size(79, 43);
            this.Headbutton.TabIndex = 2;
            this.Headbutton.Text = "Show Heads";
            this.Headbutton.UseVisualStyleBackColor = true;
            this.Headbutton.Click += new System.EventHandler(this.Headbutton_Click);
            // 
            // Tailsbutton
            // 
            this.Tailsbutton.Location = new System.Drawing.Point(106, 133);
            this.Tailsbutton.Name = "Tailsbutton";
            this.Tailsbutton.Size = new System.Drawing.Size(79, 49);
            this.Tailsbutton.TabIndex = 3;
            this.Tailsbutton.Text = "Show Tails";
            this.Tailsbutton.UseVisualStyleBackColor = true;
            this.Tailsbutton.Click += new System.EventHandler(this.Tailsbutton_Click);
            // 
            // Exitbutton
            // 
            this.Exitbutton.Location = new System.Drawing.Point(191, 131);
            this.Exitbutton.Name = "Exitbutton";
            this.Exitbutton.Size = new System.Drawing.Size(79, 43);
            this.Exitbutton.TabIndex = 4;
            this.Exitbutton.Text = "Exit";
            this.Exitbutton.UseVisualStyleBackColor = true;
            this.Exitbutton.Click += new System.EventHandler(this.Exitbutton_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(296, 194);
            this.Controls.Add(this.Exitbutton);
            this.Controls.Add(this.Tailsbutton);
            this.Controls.Add(this.Headbutton);
            this.Controls.Add(this.coinFlipTails);
            this.Controls.Add(this.coinFlipHeads);
            this.Name = "Form1";
            this.Text = "Heads or Tails";
            ((System.ComponentModel.ISupportInitialize)(this.coinFlipHeads)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.coinFlipTails)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox coinFlipHeads;
        private System.Windows.Forms.PictureBox coinFlipTails;
        private System.Windows.Forms.Button Headbutton;
        private System.Windows.Forms.Button Tailsbutton;
        private System.Windows.Forms.Button Exitbutton;
    }
}

