using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using WIA;
using System.Runtime.InteropServices;
using System.IO;
using PdfSharp.Drawing;
using PdfSharp.Pdf;


namespace Skenavimas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                var deviceManager = new DeviceManager();
                for (int i = 1; i <= deviceManager.DeviceInfos.Count; i++)
                {
                    if (deviceManager.DeviceInfos[i].Type != WiaDeviceType.ScannerDeviceType)
                    {
                        continue;
                    }
                    labelScanner.Text = deviceManager.DeviceInfos[i].Properties["Name"].get_Value().ToString();
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                var deviceManager = new DeviceManager();

                DeviceInfo availableScanner = null;

                for (int i = 1; i <= deviceManager.DeviceInfos.Count; i++)
                {
                    if (deviceManager.DeviceInfos[i].Type != WiaDeviceType.ScannerDeviceType)
                    {
                        continue;
                    }

                    availableScanner = deviceManager.DeviceInfos[i];
                    break;

                }

                var device = availableScanner.Connect(); // Connect to available scanner

                var scanerItem = device.Items[1]; // Select the scanner

                var imgFile = (ImageFile)scanerItem.Transfer(FormatID.wiaFormatJPEG); //Get an image

                string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

                // Create subfolders if they don’t exist
                string imageFolder = Path.Combine(desktopPath, "Nuskenuoti failai", "Nuotrauka");
                string pdfFolder = Path.Combine(desktopPath, "Nuskenuoti failai", "PDF formatas");

                Directory.CreateDirectory(imageFolder);
                Directory.CreateDirectory(pdfFolder);

                string pathforImage = Path.Combine(imageFolder, DateTime.Now.ToString("yyyy-M-dd--HH-mm-ss") + ".jpg");
                string pathForPDF = Path.Combine(pdfFolder, DateTime.Now.ToString("yyyy-M-dd--HH-mm-ss") + ".pdf");

                imgFile.SaveFile(pathforImage);

                pictureBox1.ImageLocation = pathforImage;

                PdfDocument document = new PdfDocument();

                PdfPage page = document.AddPage();

                XGraphics gfx = XGraphics.FromPdfPage(page);

                DrawImage(gfx, pathforImage, 0, 0, (int)page.Width, (int)page.Height);

                document.Save(pathForPDF);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }



        }
        void DrawImage(XGraphics gfx, string imagePath, int x, int y, int width, int height)
        {
            XImage image = XImage.FromFile(imagePath);
            gfx.DrawImage(image, x, y, width, height);

        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            
        }

        private void lbListOfScanners_Click(object sender, EventArgs e)
        {

        }
        
        
    }
}
