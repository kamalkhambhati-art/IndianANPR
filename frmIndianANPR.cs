using System;
using System.Drawing;
using System.Windows.Forms;

namespace IndianANPR
{
    public partial class frmIndianANPR : Form
    {
        private string _selectedImagePath = string.Empty;
        private AnprEngine? _engine;

        public frmIndianANPR()
        {
            InitializeComponent();
            
            // Purpose: Pre-load models upon form opening so there's no lag during detection processing
            try
            {
               _engine = new AnprEngine();
            }
            catch (Exception ex)
            {
               MessageBox.Show("Initialization Warning: " + ex.Message, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// Purpose: Shows dialog to the user to choose their target image file and displays it
        /// Logic: Filter limits choice to standard image types. Shows it in pictureBox.
        /// </summary>
        private void btnOpenImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Select Vehicle Image";
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;";
                
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    _selectedImagePath = ofd.FileName;
                    // Properly clean older images to prevent memory leaks
                    pictureBoxMain.Image?.Dispose(); 
                    pictureBoxMain.Image = Image.FromFile(_selectedImagePath);
                    txtResults.Clear();
                }
            }
        }

        /// <summary>
        /// Purpose: Wraps the engine execution and handles displaying the output coordinates and texts
        /// Logic: Sends path to engine. Updates the UI on completion.
        /// normal programmer note: Button is disabled so users don't spam click and crash memory limits
        /// </summary>
        private void btnStartDetection_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedImagePath))
            {
                MessageBox.Show("Please open an image first.");
                return;
            }

            if (_engine == null)
            {
                MessageBox.Show("Models failed to load properly. Cannot process image. Ensure best.onnx is downloaded.");
                return;
            }

            btnStartDetection.Enabled = false;
            txtResults.Text = "Processing...\r\n";
            Application.DoEvents(); // Force UI update immediately before freezing

            try
            {
                // Deconstruct tuple output
                var (modifiedImage, results) = _engine.ProcessImage(_selectedImagePath);
                
                // Display new bounded image
                pictureBoxMain.Image?.Dispose(); // Free old memory
                pictureBoxMain.Image = modifiedImage;

                // Loop results and show numbers one per line as requested by user
                txtResults.Clear();
                if (results.Count == 0)
                {
                    txtResults.Text = "No plates detected.";
                }
                else
                {
                    foreach(var res in results)
                    {
                        txtResults.AppendText(string.IsNullOrEmpty(res.PlateText) ? "[Detected, text unreadable]\r\n" : $"{res.PlateText}\r\n");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error processing image: {ex.Message}", "Processing Error");
            }
            finally
            {
                btnStartDetection.Enabled = true;
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _engine?.Dispose();
            base.OnFormClosed(e);
        }
    }
}
