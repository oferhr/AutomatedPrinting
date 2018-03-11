using System;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using PdfiumViewer;
using SimpleLogger;

namespace AutomatedPrinting
{
    public partial class Form1 : Form
    {
        private string folder;
        private string currentFileName;
        private readonly string pdfLocation;
        private static string PrinterMain;
        private static string PrinterTray;
        private static bool PrintBlankObj;
        private static bool PrintPdfObj;
        private static bool PrintTiffObj;
        private Image printImg;
        private static string OpenFolder;
        private int pages;
        public Form1()
        {
            InitializeComponent();


            pdfLocation = ConfigurationManager.AppSettings["pdfLocation"];
            OpenFolder = ConfigurationManager.AppSettings ["OpenFolder"];
            if (!String.IsNullOrEmpty(Properties.Settings.Default.PrinterMain))
            {
                PrinterMain = Properties.Settings.Default.PrinterMain;
            }

            if (!String.IsNullOrEmpty(Properties.Settings.Default.PrinterTrays))
            {
                PrinterTray = Properties.Settings.Default.PrinterTrays;
            }

            if (!String.IsNullOrEmpty ( Properties.Settings.Default.Folder )) {
                txtDir.Text = Properties.Settings.Default.Folder;
                folder = Properties.Settings.Default.Folder;
            }

            chkSub.Checked = Properties.Settings.Default.SubDir;
            chkArchive.Checked = Properties.Settings.Default.CreateArchive;
            cboPrintName.SelectedIndex = Properties.Settings.Default.PrintName ? 0 : 1;

            //chkSub.CheckedChanged += (o, args) =>
            //{
            //    Properties.Settings.Default.SubDir = chkSub.Checked;
            //    Properties.Settings.Default.Save ();
            //};
            //cbo

            int counterMain = 0;
            int counterTray = 0;
            int counter = 0;
            foreach (var printer in PrinterSettings.InstalledPrinters)
            {
                if (printer.ToString() == PrinterMain)
                    counterMain = counter;
                if (printer.ToString() == PrinterTray)
                    counterTray = counter;
                cboTrays.Items.Add(printer);
                cboMain.Items.Add(printer);
                counter++;
            }
            cboTrays.SelectedIndex = counterTray;
            cboMain.SelectedIndex = counterMain;
        }

        

        private void PrintBlank(string fileName)
        {
            using (PrintDocument printDoc = new PrintDocument())
            {
                currentFileName = fileName;
                PrintBlankObj = true;
                if (!printDoc.PrinterSettings.IsValid)
                {
                    MessageBox.Show(@"Printer settings are invalid");
                    return;
                }
                
                printDoc.PrinterSettings.PrinterName = PrinterTray;
                printDoc.PrintPage += PrintPage;
                printDoc.EndPrint += PrintFileEndded;
                printDoc.PrintController = new StandardPrintController();
                printDoc.Print();
            }

        }

        private void PrintFileEndded(object sender, PrintEventArgs e)
        {
            PrintBlankObj = false;
        }

        private void PrintPage(object sender, PrintPageEventArgs e)
        {
            if (cboPrintName.SelectedIndex == 0)
            {
                var printFont = new Font ( "Arial", 30 );
                var sf = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };
                e.Graphics.DrawString ( currentFileName, printFont,  Brushes.Black, e.PageBounds, sf);
            }
           
        }
       
        private void btnDir_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                dialog.Description = @"בחר תקייה של הקבצים להדפסה.";
                dialog.ShowNewFolderButton = false;
                dialog.RootFolder = Environment.SpecialFolder.MyComputer;
                dialog.SelectedPath = string.IsNullOrEmpty(OpenFolder) ? folder : OpenFolder;
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    folder = dialog.SelectedPath;
                    txtDir.Text = folder;
                    Properties.Settings.Default.Folder = folder;
                    Properties.Settings.Default.Save ();
                }
            }
        }

        private void bCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void bStart_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(folder))
            {
                MessageBox.Show(@"תקיית קבצים להדפסה לא נבחרה");
                return;
            }

            SimpleLog.SetLogFile ( ".\\Log", "Log_" );


            txtDetails.Text = String.Empty;
            progressBar1.Value = 0;

            int counter = 0;
            var search = chkSub.Checked ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
            string [] files = Directory.GetFiles(folder, "*.*", search );
            int filesLen = files.Length;

            lblPR.Text = @"0 / " + filesLen;
            foreach (string fileName in files)
            {
                txtDetails.Text += @"printing file : " + fileName + Environment.NewLine;
                counter++;
                progressBar1.Value = (counter/filesLen)*100;
                lblPR.Text = counter + @" / " + filesLen;
                txtDetails.SelectionStart = txtDetails.Text.Length;
                txtDetails.ScrollToCaret();
                Application.DoEvents();

                if (fileName.ToLower ().Contains ( ".pdf" )) {

                    try
                    {
                        SimpleLog.Info("Starting process..");
                        SimpleLog.Info ( "Print Blank.." );
                        PrintBlank ( Path.GetFileName ( fileName ) );
                        SimpleLog.Info ( "After PrintBlank.." );
                        while (PrintBlankObj) {
                            Thread.Sleep ( 500 );
                        }
                        SimpleLog.Info ( "Print PDF.." );
                        PrintPdf ( fileName );
                        Thread.Sleep ( 1000 );
                        SimpleLog.Info ( "After PrintPdf.." );
                        while (PrintPdfObj) {
                            Thread.Sleep ( 500 );
                        }
                        SimpleLog.Info ( "Ending process.." );
                        Thread.Sleep ( 1000 );
                    }
                    catch (Exception ex)
                    {
                        SimpleLog.Log(ex);
                    }
                    
                }
                else if (fileName.ToLower ().Contains ( ".tif" )) {
                    PrintBlank ( Path.GetFileName ( fileName ) );
                    while (PrintBlankObj) {
                        Thread.Sleep ( 500 );
                    }
                    Thread.Sleep ( 1000 );
                    PrintTiff ( fileName );
                    while (PrintTiffObj) {
                        Thread.Sleep ( 500 );
                    }
                    
                    
                   
                    Thread.Sleep ( 1000 );
                }
                else {
                    PrintBlank ( Path.GetFileName ( fileName ) );
                    Thread.Sleep ( 1000 );
                    PrintFile ( fileName );
                    Thread.Sleep ( 1000 );
                    
                    while (PrintBlankObj) {
                        Thread.Sleep ( 500 );
                    }
                    Thread.Sleep ( 1000 );
                }
            }
            if (chkArchive.Checked)
            {
                
                var dt = DateTime.Now.ToString ( "dd.MM.yy.HH.mm" );
                txtDetails.Text += @"Moving all file into archive folder - " + dt + Environment.NewLine;
                Application.DoEvents ();
                var path = Path.Combine(folder, dt);
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory ( path );
                }

                foreach (string fileName in files)
                {
                    var newPath = Path.GetFileName(fileName);
                    if (!string.IsNullOrEmpty(newPath))
                    {
                        txtDetails.Text += @"Moving file - " + fileName + Environment.NewLine;
                        Application.DoEvents ();
                        try
                        {
                            File.Move ( fileName, Path.Combine ( path, newPath ) );
                        }
                        catch (Exception exception)
                        {
                            txtDetails.Text += Environment.NewLine;
                            txtDetails.Text += @"ERROR Moving file - " + fileName + "----" + exception.Message + Environment.NewLine;
                            txtDetails.Text += Environment.NewLine;
                        }
                        
                    }
                    
                }
            }
        }

        

        private void PrintFile(string fileName)
        {
            using (Process shellProcess = new Process())
            {
                shellProcess.StartInfo.FileName = fileName;
                shellProcess.StartInfo.CreateNoWindow = true;
                shellProcess.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
                shellProcess.StartInfo.Verb = "print";
                shellProcess.Start();
                if (shellProcess.HasExited == false)
                {
                    shellProcess.WaitForExit(10000);
                }

                shellProcess.EnableRaisingEvents = true;

                shellProcess.Close();
            }
        }

        private void PrintTiff(string fileName)
        {
            printImg = Image.FromFile(fileName);
            pages = 0;
            using (PrintDocument printDoc = new PrintDocument())
            {
                PrintTiffObj = true;
                if (!printDoc.PrinterSettings.IsValid)
                {
                    MessageBox.Show(@"Printer settings are invalid");
                    return;
                }
                printDoc.PrinterSettings.PrinterName = PrinterMain;
                printDoc.PrintPage += TiffPrintPage;
                printDoc.EndPrint += PrintTiffFileEndded;
                printDoc.PrintController = new StandardPrintController();
                printDoc.Print();
            }
        }

        private void PrintTiffFileEndded(object sender, PrintEventArgs e)
        {
            PrintTiffObj = false;
        }

        private void TiffPrintPage(object sender, PrintPageEventArgs e)
        {
            printImg.SelectActiveFrame(FrameDimension.Page, pages);
            pages++;
            e.Graphics.DrawImage(printImg, 0, 0);
            if (pages < printImg.GetFrameCount(FrameDimension.Page))
            {
                e.HasMorePages = true;
            }
        }

        //private void PrintPdf1(string fileName)
        //{
        //    try
        //    {
        //        using (Process proc = new Process())
        //        {
        //            proc.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
        //            proc.StartInfo.Verb = "print";

        //            //Define location of adobe reader/command line
        //            //switches to launch adobe in "print" mode
        //            proc.StartInfo.FileName = pdfLocation;
        //            //proc.StartInfo.Arguments = String.Format(@"/p /h {0}", fileName);
        //            proc.StartInfo.Arguments = $@" /h /t ""{fileName}""  ""{PrinterMain}""";
        //            proc.StartInfo.UseShellExecute = false;
        //            proc.StartInfo.CreateNoWindow = true;
        //            proc.EnableRaisingEvents = true;
        //            proc.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
        //            proc.Start();
                    
                   
        //            if (proc.HasExited == false)
        //            {
        //                proc.WaitForExit(60000);
        //            }

                    

        //            proc.Close();
        //        }
        //        KillAdobe("AcroRd32");
        //    }
        //    catch(Exception ex)
        //    {
        //        txtDetails.Text = @"Error : " + ex.Message;
        //    }
        //}
        public bool PrintPdf (string filename)
        {
            try
            {
                SimpleLog.Info ( "Enter PrintPdf.." );
                PrintPdfObj = true;
                // Create the printer settings for our printer
                var printerSettings = new PrinterSettings
                {
                    PrinterName = PrinterMain,
                    Copies = 1
                };
                SimpleLog.Info ( "After Set Settings.." );
                // Create our page settings for the paper size selected
                var pageSettings = new PageSettings(printerSettings)
                {
                    Margins = new Margins ( 0, 0, 0, 0 )
                };
                SimpleLog.Info ( "After Set Margins.." );
                foreach (PaperSize paperSize in printerSettings.PaperSizes) {
                    if (paperSize.PaperName == "A4") {
                        pageSettings.PaperSize = paperSize;
                        break;
                    }
                    SimpleLog.Info ( "After Set PaperSize.." );
                }

                // Now print the PDF document
                using (var document = PdfDocument.Load ( filename )) {
                    using (var printDocument = document.CreatePrintDocument (PdfPrintMode.ShrinkToMargin)) {
                        SimpleLog.Info ( "Set Print Object.." );
                        printDocument.PrinterSettings = printerSettings;
                        printDocument.DefaultPageSettings = pageSettings;
                        printDocument.PrintController = new StandardPrintController ();
                        printDocument.EndPrint += (sender, args) =>
                        {
                            SimpleLog.Info ( "Print Ended.." );
                            PrintPdfObj = false;
                        };
                        printDocument.Print ();
                        SimpleLog.Info ( "After Print Method.." );
                    }
                }
                return true;
            }
            catch(Exception ex)
            {
                SimpleLog.Log(ex);
                txtDetails.Text = @"Error : " + ex.Message;
                return false;
            }
        }
        //For whatever reason, sometimes adobe likes to be a stage 5 clinger.
        //So here we kill it with fire.
        //private static void KillAdobe(string name)
        //{
        //    foreach (Process clsProcess in Process.GetProcesses().Where(
        //                 clsProcess => clsProcess.ProcessName.StartsWith(name)))
        //    {
        //        clsProcess.Kill();
        //        return;
        //    }
        //}

        private void cboMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            PrinterMain = cboMain.SelectedItem.ToString();
            Properties.Settings.Default.PrinterMain = PrinterMain;
            Properties.Settings.Default.Save();
        }

        private void cboTrays_SelectedIndexChanged(object sender, EventArgs e)
        {
            PrinterTray = cboTrays.SelectedItem.ToString();
            Properties.Settings.Default.PrinterTrays = PrinterTray;
            Properties.Settings.Default.Save();
        }

        private void chkSub_CheckedChanged ( object sender, EventArgs e )
        {
            Properties.Settings.Default.SubDir = chkSub.Checked;
            Properties.Settings.Default.Save ();
        }

        private void cboPrintName_SelectedIndexChanged ( object sender, EventArgs e )
        {
            Properties.Settings.Default.PrintName = cboPrintName.SelectedIndex == 0;
            Properties.Settings.Default.Save ();
        }

        private void chkArchive_CheckedChanged ( object sender, EventArgs e )
        {
            Properties.Settings.Default.CreateArchive = chkArchive.Checked;
            Properties.Settings.Default.Save ();
        }
    }
}
