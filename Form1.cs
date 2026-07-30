using System.Drawing.Imaging;

namespace topaz
{
    public partial class Form1 : Form
    {
        // LCD prompt/button graphics, loaded once from the imgs/ folder next to the
        // executable and reused for the form's lifetime (disposed in Dispose).
        readonly Bitmap sign = new(Path.Combine(Application.StartupPath, "imgs", "Sign.bmp"));
        readonly Bitmap done = new(Path.Combine(Application.StartupPath, "imgs", "Done.bmp"));
        readonly Bitmap clear = new(Path.Combine(Application.StartupPath, "imgs", "Clear.bmp"));
        readonly Bitmap please = new(Path.Combine(Application.StartupPath, "imgs", "Please.bmp"));

        public Form1()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Show which build this is, quietly, in the bottom-right corner.
            VersionBadge.AttachTo(this);
            InitializeTablet();
        }

        // Powers on the pad, paints the static Sign/Clear/Done layout to the LCD,
        // then arms the ink-capture window and the Clear/Done hotspots.
        private void InitializeTablet()
        {
            sigPlusNET1.SetTabletState(1); // 1 = tablet on, collecting signature
            sigPlusNET1.SetTranslateBitmapEnable(false);

            // Draw the prompt/button bitmaps into the background image buffer (layer 2)
            sigPlusNET1.LCDSendGraphic(1, 2, 0, 0, sign);
            sigPlusNET1.LCDSendGraphic(1, 2, 199, 48, done);
            sigPlusNET1.LCDSendGraphic(1, 2, 196, 5, clear);

            sigPlusNET1.SetDisplayPenWidth(10);

            sigPlusNET1.ClearTablet();
            sigPlusNET1.ClearSigWindow(1);
            sigPlusNET1.LCDRefresh(2, 0, 0, 240, 64); // Promote the background buffer to the visible foreground
            sigPlusNET1.KeyPadAddHotSpot(2, 1, 191, 0, 55, 22); // Hotspot 2 = CLEAR (over the Clear bitmap)
            sigPlusNET1.KeyPadAddHotSpot(3, 1, 194, 45, 48, 22); // Hotspot 3 = DONE (over the Done bitmap)
            sigPlusNET1.LCDSetWindow(17, 17, 174, 44);
            sigPlusNET1.SetSigWindow(1, 17, 17, 174, 44); // Restrict ink to the boxed signing area
            sigPlusNET1.SetLCDCaptureMode(2); // 2 = persistent ink (strokes stay until cleared)
        }

        // Restore the pad to its default idle state so it isn't left mid-capture.
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            sigPlusNET1.LCDRefresh(0, 0, 0, 240, 64);
            sigPlusNET1.LCDSetWindow(0, 0, 240, 64);
            sigPlusNET1.SetSigWindow(1, 0, 0, 240, 64);
            sigPlusNET1.KeyPadClearHotSpotList();
            sigPlusNET1.SetLCDCaptureMode(1); // 1 = default (non-persistent) capture mode
            sigPlusNET1.SetTabletState(0); // 0 = tablet off
        }

        // Routes pen-up events to the on-pad Clear/Done hotspots tapped with the stylus.
        private void sigPlusNET1_PenUp(object sender, EventArgs e)
        {
            if (sigPlusNET1.KeyPadQueryHotSpot(2) > 0) // CLEAR tapped
            {
                ClearSignature();
            }
            else if (sigPlusNET1.KeyPadQueryHotSpot(3) > 0) // DONE tapped
            {
                sigPlusNET1.ClearSigWindow(1);

                if (sigPlusNET1.NumberOfTabletPoints() > 0)
                {
                    saveImage();
                }
                else
                {
                    // Nothing signed: flash the "Please sign" bitmap, then re-arm capture
                    sigPlusNET1.LCDRefresh(0, 0, 0, 240, 64);
                    sigPlusNET1.LCDSendGraphic(0, 2, 4, 20, please);
                    System.Threading.Thread.Sleep(750);
                    sigPlusNET1.ClearTablet();
                    sigPlusNET1.LCDRefresh(2, 0, 0, 240, 64);
                    sigPlusNET1.SetLCDCaptureMode(2); // 2 = persistent ink
                }
            }
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            ClearSignature();
        }

        // PC-side Done button. Unlike the on-pad hotspot, an empty signature is
        // reported with a Windows message box rather than an LCD prompt.
        private void doneButton_Click(object sender, EventArgs e)
        {
            sigPlusNET1.ClearSigWindow(1);

            if (sigPlusNET1.NumberOfTabletPoints() > 0)
            {
                saveImage();
            }
            else
            {
                MessageBox.Show("No signature captured. Please sign on the tablet before clicking Done.",
                        "No Signature Detected",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
            }
        }

        // Discards the current strokes and repaints the signing layout.
        private void ClearSignature()
        {
            sigPlusNET1.ClearSigWindow(1);
            sigPlusNET1.ClearTablet();
            sigPlusNET1.LCDRefresh(1, 16, 16, 175, 44); // Flash the signing box so the user sees the clear took effect
            sigPlusNET1.LCDRefresh(2, 0, 0, 240, 64); // Promote the background buffer back to the foreground
        }

        // Renders the captured strokes to a high-res PNG next to the executable,
        // confirms on the LCD, then exits.
        private void saveImage()
        {
            // Configure the exported image: 2000x700 px canvas, centered with a 10 px
            // margin, thick pen for legibility, format 4 = PNG.
            sigPlusNET1.SetImageXSize(2000);
            sigPlusNET1.SetImageYSize(700);
            sigPlusNET1.SetJustifyY(10);
            sigPlusNET1.SetJustifyX(10);
            sigPlusNET1.SetJustifyMode(5);
            sigPlusNET1.SetImagePenWidth(86);
            sigPlusNET1.SetImageFileFormat(4);
            Image sigImage = sigPlusNET1.GetSigImage();
            string filePath = Path.Combine(Application.StartupPath, "signature.png");
            sigImage.Save(filePath, ImageFormat.Png);
            sigPlusNET1.LCDRefresh(0, 0, 0, 240, 64);
            using Font f = new("Arial", 9.0F, FontStyle.Regular);
            sigPlusNET1.LCDWriteString(0, 2, 35, 25, f, "Signature capture complete.");
            System.Threading.Thread.Sleep(1500);
            Application.Exit();
        }
    }
}
