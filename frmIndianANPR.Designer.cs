namespace IndianANPR
{
    partial class frmIndianANPR
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnOpenImage;
        private System.Windows.Forms.Button btnStartDetection;
        private System.Windows.Forms.PictureBox pictureBoxMain;
        private System.Windows.Forms.TextBox txtResults;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            btnOpenImage = new Button();
            btnStartDetection = new Button();
            pictureBoxMain = new PictureBox();
            txtResults = new TextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBoxMain).BeginInit();
            SuspendLayout();
            // 
            // btnOpenImage
            // 
            btnOpenImage.Location = new Point(12, 12);
            btnOpenImage.Name = "btnOpenImage";
            btnOpenImage.Size = new Size(200, 40);
            btnOpenImage.TabIndex = 0;
            btnOpenImage.Text = "Open Image";
            btnOpenImage.UseVisualStyleBackColor = true;
            btnOpenImage.Click += btnOpenImage_Click;
            // 
            // btnStartDetection
            // 
            btnStartDetection.Location = new Point(12, 58);
            btnStartDetection.Name = "btnStartDetection";
            btnStartDetection.Size = new Size(200, 40);
            btnStartDetection.TabIndex = 1;
            btnStartDetection.Text = "Start Detection Process";
            btnStartDetection.UseVisualStyleBackColor = true;
            btnStartDetection.Click += btnStartDetection_Click;
            // 
            // pictureBoxMain
            // 
            pictureBoxMain.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pictureBoxMain.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxMain.Location = new Point(218, 12);
            pictureBoxMain.Name = "pictureBoxMain";
            pictureBoxMain.Size = new Size(570, 426);
            pictureBoxMain.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxMain.TabIndex = 3;
            pictureBoxMain.TabStop = false;
            // 
            // txtResults
            // 
            txtResults.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            txtResults.Location = new Point(12, 104);
            txtResults.Multiline = true;
            txtResults.Name = "txtResults";
            txtResults.ScrollBars = ScrollBars.Vertical;
            txtResults.Size = new Size(200, 334);
            txtResults.TabIndex = 2;
            // 
            // frmIndianANPR
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBoxMain);
            Controls.Add(txtResults);
            Controls.Add(btnStartDetection);
            Controls.Add(btnOpenImage);
            Name = "frmIndianANPR";
            Text = "Offline Indian ANPR";
            ((System.ComponentModel.ISupportInitialize)pictureBoxMain).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
