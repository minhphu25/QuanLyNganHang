namespace Bank_Manage
{
    partial class FormHome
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormHome));
            this.pnform = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // pnform
            // 
            this.pnform.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pnform.BackgroundImage")));
            this.pnform.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnform.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnform.Location = new System.Drawing.Point(0, 0);
            this.pnform.Name = "pnform";
            this.pnform.Size = new System.Drawing.Size(1095, 616);
            this.pnform.TabIndex = 4;
            // 
            // FormHome
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1095, 616);
            this.Controls.Add(this.pnform);
            this.Name = "FormHome";
            this.Text = "FormHome";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnform;
    }
}