using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.Drawing.Text;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using SimpleLogger;
using Spire.Pdf;
using Spire.Pdf.Graphics;
using Spire.Pdf.Print;

namespace AutomatedPrinting
{
    public partial class Form1 : Form
    {
        private string folder;
        // private string currentFileName;
        private int PrintBlankMode;
        private static string PrinterMain;
        private static string PrinterTif = "Microsoft Office Document Image Writer";
        private static string TrayFiles;
        private static string TrayBlank;
        private static bool PrintBlankObj;
        private static bool PrintPdfObj;
        private static bool PrintImageObj;
        private bool printCancelled;
        private Image printImg;
        private static string OpenFolder;
        private static string ExcelPersonalFileLocation;
        private static string MacroName;
        private int pages;
        private static bool fPrintBlank = true;
        private Dictionary<string, PaperSource> trays = new Dictionary<string, PaperSource>();
        public Form1()
        {
            InitializeComponent();

            ExcelPersonalFileLocation = ConfigurationManager.AppSettings["ExcelPersonalFileLocation"];
            MacroName = ConfigurationManager.AppSettings["MacroName"];
            OpenFolder = ConfigurationManager.AppSettings ["OpenFolder"];
            if (!string.IsNullOrEmpty(Properties.Settings.Default.PrinterMain))
            {
                PrinterMain = Properties.Settings.Default.PrinterMain;
            }

            if (!string.IsNullOrEmpty(Properties.Settings.Default.TrayFiles))
            {
                TrayFiles = Properties.Settings.Default.TrayFiles;
            }
            if (!string.IsNullOrEmpty(Properties.Settings.Default.TrayBlank))
            {
                TrayBlank = Properties.Settings.Default.TrayBlank;
            }

            if (!string.IsNullOrEmpty ( Properties.Settings.Default.Folder )) {
                txtDir.Text = Properties.Settings.Default.Folder;
                folder = Properties.Settings.Default.Folder;
            }
            if (!string.IsNullOrEmpty(Properties.Settings.Default.Archive))
            {
                txtArchive.Text = Properties.Settings.Default.Archive;
            }

            chkSub.Checked = Properties.Settings.Default.SubDir;
            chkArchive.Checked = Properties.Settings.Default.CreateArchive;
            cboPrintName.SelectedIndex = Properties.Settings.Default.PrintName ? 0 : 1;
            cboBlank.SelectedIndex = Properties.Settings.Default.PrintBlank;

            //chkSub.CheckedChanged += (o, args) =>
            //{
            //    Properties.Settings.Default.SubDir = chkSub.Checked;
            //    Properties.Settings.Default.Save ();
            //};
            //cbo
            try
            {
                var printers = GetAllPrinterList();
                cboPrinter.Items.AddRange(printers.ToArray());
                int counterMain = 0;
                int counter = 0;
                foreach (var printer in PrinterSettings.InstalledPrinters)
                {
                    if (printer.ToString() == PrinterMain)
                        counterMain = counter;

                    counter++;
                }
                cboPrinter.SelectedIndex = counterMain;
            }
            catch(Exception ex)
            {
                Properties.Settings.Default.PrinterMain = null;
                Properties.Settings.Default.Save();
                SimpleLog.Log(ex);
                MessageBox.Show("נכשל בעדכון המדפסות ");
            }
            
        }

        

        private void DoPrintBlank(string fileName)
        {
            try
            {
                SimpleLog.Log("Print Blank :  ");
                PrintBlankObj = true;
                //currentFileName = fileName;
                PdfDocument doc = WriteToDoc(fileName);
                doc.PrintSettings.PrinterName = cboPrinter.SelectedItem.ToString();
                doc.PrintSettings.EndPrint += PrintSettings_EndPrint1;
                doc.PrintSettings.PaperSettings += delegate (object sender1, PdfPaperSettingsEventArgs e)
                {
                    SimpleLog.Log("Print Blank     ---   using tray : " + trays[cboSep.SelectedItem.ToString()]);
                    e.CurrentPaperSource = trays[cboSep.SelectedItem.ToString()];
                };
                doc.Print();
                Thread.Sleep(500);
            }
            catch (Exception ex)
            {
                PrintBlankObj = false;
                SimpleLog.Log(ex);
            }
            //using (PrintDocument printDoc = new PrintDocument())
            //{
            //    currentFileName = fileName;
                
            //    if (!printDoc.PrinterSettings.IsValid)
            //    {
            //        MessageBox.Show(@"Printer settings are invalid");
            //        return;
            //    }
                
            //    //printDoc.PrinterSettings.PrinterName = PrinterTray;
            //    //printDoc.PrintPage += PrintPage;
            //    //printDoc.EndPrint += PrintFileEndded;
            //    //printDoc.PrintController = new StandardPrintController();
            //    //printDoc.Print();
            //}

        }
        private PdfDocument WriteToDoc(string fileName)
        {
            PdfDocument doc = new PdfDocument();
            doc.LoadFromFile(@"empty.pdf");
            if (cboPrintName.SelectedIndex == 0)
            {
                var page = doc.Pages[0];
                //PdfFont font = new PdfFont(PdfFprivateFontCollectionontFamily.Helvetica, 18f;
                PrivateFontCollection privateFontCollection = new PrivateFontCollection();
                privateFontCollection.AddFontFile(Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), @"Alef-Regular.ttf"));
                PdfTrueTypeFont font = new PdfTrueTypeFont(new Font(privateFontCollection.Families[0], 30f, FontStyle.Bold), true);

                PdfSolidBrush brush = new PdfSolidBrush(Color.Blue);
                PdfStringFormat centerAlignment = new PdfStringFormat(PdfTextAlignment.Center, PdfVerticalAlignment.Middle) { RightToLeft = true };
                page.Canvas.DrawString(fileName, font, brush, page.Canvas.ClientSize.Width / 2, page.Canvas.ClientSize.Height / 2, centerAlignment);

            }
            return doc;
        }
       

        private void PrintSettings_EndPrint1(object sender, PrintEventArgs e)
        {
            PrintBlankObj = false;
        }

        private void PrintBlank(string fileName)
        {
            if (fPrintBlank)
            {
                DoPrintBlank(fileName);
            }
            else
            {
                PrintBlankObj = false;
            }
        }
        //private void PrintFileEndded(object sender, PrintEventArgs e)
        //{
        //    PrintBlankObj = false;
        //}

        //private void PrintPage(object sender, PrintPageEventArgs e)
        //{
            
        //    //if (cboPrintName.SelectedIndex == 0)
        //    //{
        //    //    var printFont = new Font ( "Arial", 30 );
        //    //    var sf = new StringFormat
        //    //    {
        //    //        Alignment = StringAlignment.Center,
        //    //        LineAlignment = StringAlignment.Center
        //    //    };
        //    //    e.Graphics.DrawString ( currentFileName, printFont,  Brushes.Black, e.PageBounds, sf);
        //    //}
           
        //}
       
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
            if (string.IsNullOrEmpty(folder))
            {
                MessageBox.Show(@"תקיית קבצים להדפסה לא נבחרה");
                return;
            }
            bStart.Enabled = false;
            SimpleLog.SetLogFile(".\\Log", "Log_");


            try
            {
                txtDetails.Text = string.Empty;
                progressBar1.Value = 0;

                if (PrintBlankMode == 2 || PrintBlankMode == 3)
                {
                    startDirs();
                    return;
                }

                int counter = 0;
                var search = chkSub.Checked ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
                string[] files = Directory.GetFiles(folder, "*.*", search);
                int filesLen = files.Length;
                Array.Sort(files, StringComparer.InvariantCulture);
                lblPR.Text = @"0 / " + filesLen;
                int index = 0;
                foreach (string fileName in files)
                {
                    if (index == 0 && PrintBlankMode > 0)
                    {
                        SimpleLog.Info("Print Blank.. - " + fileName);
                        txtDetails.Text += @"printing blank : " + fileName + Environment.NewLine;
                        txtDetails.SelectionStart = txtDetails.Text.Length;
                        txtDetails.ScrollToCaret();
                        Application.DoEvents();
                        PrintBlank(Path.GetFileNameWithoutExtension(fileName));
                        index++;
                    }

                    txtDetails.Text += @"printing file : " + fileName + Environment.NewLine;
                    counter++;
                    progressBar1.Value = (counter / filesLen) * 100;
                    lblPR.Text = counter + @" / " + filesLen;
                    txtDetails.SelectionStart = txtDetails.Text.Length;
                    txtDetails.ScrollToCaret();
                    Application.DoEvents();
                    printFile(fileName);
                }
                archive(files);
                MessageBox.Show("הפעולה הסתיימה בהצלחה");
                bStart.Enabled = true;
            }
            catch (Exception ex)
            {
                SimpleLog.Log(ex);
                MessageBox.Show("הפעולה נכשלה");
            }
        }
        private void startDirs()
        {
            try
            {
                var search = chkSub.Checked ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
                string[] files = Directory.GetFiles(folder, "*.*", search);
                int filesLen = files.Length;

                lblPR.Text = @"0 / " + filesLen;
                int counter = 0;
                string[] dirs = Directory.GetDirectories(folder);
                foreach (var dir in dirs)
                {
                    SimpleLog.Info("Print Blank.. - " + new DirectoryInfo(dir).Name);
                    txtDetails.Text += @"printing blank : " + new DirectoryInfo(dir).Name + Environment.NewLine;
                    txtDetails.SelectionStart = txtDetails.Text.Length;
                    txtDetails.ScrollToCaret();
                    Application.DoEvents();
                    PrintBlank(new DirectoryInfo(dir).Name);
                    SimpleLog.Info("After PrintBlank..");
                    while (PrintBlankObj)
                    {
                        Thread.Sleep(500);
                    }

                    string[] curfiles = Directory.GetFiles(dir, "*.*", search);
                    Array.Sort(curfiles, StringComparer.InvariantCulture);
                    foreach (string fileName in curfiles)
                    {
                        txtDetails.Text += @"printing file : " + fileName + Environment.NewLine;
                        counter++;
                        progressBar1.Value = filesLen == 0 ? 0 : (counter / filesLen) * 100;
                        lblPR.Text = counter + @" / " + filesLen;
                        txtDetails.SelectionStart = txtDetails.Text.Length;
                        txtDetails.ScrollToCaret();
                        Application.DoEvents();
                        printFile(fileName);
                    }
                    archive(curfiles);
                }
                MessageBox.Show("הפעולה הסתיימה בהצלחה");
            }
            catch (Exception ex)
            {
                SimpleLog.Log(ex);
                MessageBox.Show("הפעולה נכשלה");
            }
        }
        private void archive(string[] files)
        {
            if (chkArchive.Checked)
            {

                var dt = DateTime.Now.ToString("dd.MM.yy.HH.mm");
                txtDetails.Text += @"Moving all file into archive folder - " + dt + Environment.NewLine;
                Application.DoEvents();
                var path = Path.Combine(string.IsNullOrEmpty(txtArchive.Text) ? folder : txtArchive.Text, dt);
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                foreach (string fileName in files)
                {
                    var newPath = Path.GetFileName(fileName);
                    if (!string.IsNullOrEmpty(newPath))
                    {
                        txtDetails.Text += @"Moving file - " + fileName + Environment.NewLine;
                        Application.DoEvents();
                        try
                        {
                            File.Move(fileName, Path.Combine(path, newPath));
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

        private void printFile(string fileName)
        {
            try
            {
                printCancelled = false;
                PrintDocumentFile(fileName);
                if (printCancelled)
                    throw new OperationCanceledException("Printing cancelled");
            }
            catch (Exception ex)
            {
                SimpleLog.Error("Print failed: " + fileName);
                SimpleLog.Log(ex);
                try
                {
                    File.AppendAllText(Path.Combine(SimpleLog.LogDir, "NOT-PRINTED.log"),
                        Path.GetFullPath(fileName) + Environment.NewLine);
                }
                catch (Exception logError)
                {
                    SimpleLog.Log(logError);
                    txtDetails.AppendText("Could not write NOT-PRINTED.log: " + fileName + Environment.NewLine);
                }
            }
        }

        private void PrintDocumentFile(string fileName)
        {
            var ext = Path.GetExtension(fileName).TrimStart('.').ToLowerInvariant();

            if (ext == "pdf")
            {

                try
                {
                    SimpleLog.Info("Starting process..");
                    if (PrintBlankMode == 1 || PrintBlankMode == 3)
                    {
                        SimpleLog.Info("Print Blank..");
                        PrintBlank(Path.GetFileNameWithoutExtension(fileName));
                        SimpleLog.Info("After PrintBlank..");
                        while (PrintBlankObj)
                        {
                            Thread.Sleep(500);
                        }
                    }
                    
                    SimpleLog.Info("Print PDF..");
                    if (!PrintPdf(fileName))
                        throw new InvalidOperationException("Print PDF failed");
                    Thread.Sleep(1000);
                    SimpleLog.Info("After PrintPdf..");
                    while (PrintPdfObj)
                    {
                        Thread.Sleep(500);
                    }
                    SimpleLog.Info("Ending process..");

                }
                finally
                {
                    Thread.Sleep(1000);
                }

            }
            else if (ext == "jpeg" || ext == "jpg")
            {
                try
                {
                    if (PrintBlankMode == 1 ||  PrintBlankMode == 3)
                    {
                        PrintBlank(Path.GetFileNameWithoutExtension(fileName));
                        while (PrintBlankObj)
                        {
                            Thread.Sleep(500);
                        }
                        Thread.Sleep(1000);
                    }
                    PrintImage(fileName, false);
                    while (PrintImageObj)
                    {
                        Thread.Sleep(500);
                    }

                }
                finally
                {
                    Thread.Sleep(1000);
                }

            }
            else if(ext == "tif" || ext == "tiff")
            {
                try
                {
                    if (PrintBlankMode == 1 || PrintBlankMode == 3)
                    {
                        PrintBlank(Path.GetFileNameWithoutExtension(fileName));
                        while (PrintBlankObj)
                        {
                            Thread.Sleep(500);
                        }
                        Thread.Sleep(1000);
                    }
                    PrintImage(fileName, true);
                    while (PrintImageObj)
                    {
                        Thread.Sleep(500);
                    }

                }
                finally
                {
                    Thread.Sleep(1000);
                }
            }
            else if (ext == "xls" || ext == "xlsx" || ext == "csv" || ext == "xlsm")
            {
                Microsoft.Office.Interop.Excel.Application xlApp = null;
                Microsoft.Office.Interop.Excel.Workbooks xlWorkbook = null;
                Microsoft.Office.Interop.Excel.Workbook xlWorksheet = null;
                try
                {

                    xlApp = new Microsoft.Office.Interop.Excel.Application();

                    //ExcelObj.SaveISO8601Dates = true;
                    xlApp.Visible = true;
                    xlWorkbook = xlApp.Workbooks;
                    xlWorksheet = xlWorkbook.Open(fileName);
                    var path = $"'{ExcelPersonalFileLocation}'!{MacroName}";
                    xlApp.Run(path);
                    xlWorksheet.Save();
                    SimpleLog.Info("Run Excel macro Succeeded");
                }
                finally
                {

                    GC.Collect();
                    GC.WaitForPendingFinalizers();

                    if (xlWorksheet != null)
                    {
                        Marshal.ReleaseComObject(xlWorksheet);
                    }
                    //close and release
                    if (xlWorkbook != null)
                    {
                        Marshal.ReleaseComObject(xlWorkbook);
                    }

                    if (xlApp != null)
                    {
                        //quit and release

                        Marshal.ReleaseComObject(xlApp);
                    }
                }
            }
            else if (ext == "doc" || ext == "docx")
            {
                try
                {
                    if (PrintBlankMode == 1 || PrintBlankMode == 3)
                    {
                        PrintBlank(Path.GetFileNameWithoutExtension(fileName));
                        while (PrintBlankObj)
                        {
                            Thread.Sleep(500);
                        }
                        Thread.Sleep(1000);
                    }
                    PrintWord(fileName);
                }
                finally
                {
                    Thread.Sleep(1000);
                }

            }
            else
            {
                try
                {
                    if (PrintBlankMode == 1 || PrintBlankMode == 3)
                    {
                        PrintBlank(Path.GetFileNameWithoutExtension(fileName));
                        Thread.Sleep(1000);
                       
                        Thread.Sleep(1000);

                        while (PrintBlankObj)
                        {
                            Thread.Sleep(500);
                        }
                    }
                    PrintFile(fileName);
                }
                finally
                {
                    Thread.Sleep(1000);
                }


            }
        }

        private void PrintWord(string fileName)
        {
            SimpleLog.Info ( "Printing Word Started.." );
            object fn = fileName;
            object copies = "1";
            object ppages = "";
            object range = Microsoft.Office.Interop.Word.WdPrintOutRange.wdPrintAllDocument;
            object items = Microsoft.Office.Interop.Word.WdPrintOutItem.wdPrintDocumentContent;
            object pageType = Microsoft.Office.Interop.Word.WdPrintOutPages.wdPrintAllPages;
            object oTrue = true;
            object oFalse = false;
            object oNull = null;
            var oWordApp = new Microsoft.Office.Interop.Word.Application ();
            var oWordDoc = oWordApp.Documents.Add ( ref fn, ref oFalse, ref oFalse, ref oFalse );
            oWordDoc.Activate ();
            
            SimpleLog.Info ( "Word document created.." );
            Thread.Sleep ( 1000 );
            object missing = Type.Missing;
            oWordDoc.PrintOut ( ref oFalse, ref oFalse, ref range, ref missing, ref missing, ref missing,
                ref items, ref copies, ref ppages, ref pageType, ref oFalse, ref oTrue,
                ref missing, ref oFalse, ref missing, ref missing, ref missing, ref missing );

            Thread.Sleep ( 1000 );
            SimpleLog.Info ( "Word document printed.." );
            oWordDoc.Close ( ref oFalse, ref oNull, ref oNull );
            oWordDoc = null;
            oWordApp.Quit ( ref oFalse, ref oNull, ref oNull );
            if(oWordApp != null)
            {
                Marshal.ReleaseComObject(oWordApp);
            }
            
            oWordApp = null;
            SimpleLog.Info ( "Word closed.." );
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
                if (shellProcess.WaitForExit(10000) && shellProcess.ExitCode != 0)
                    throw new InvalidOperationException("Print process exited with code " + shellProcess.ExitCode);

                shellProcess.Close();
            }
        }

        private void PrintImage(string fileName, bool isTif)
        {
            printImg = Image.FromFile(fileName);
            var h = printImg.Height;
            var w = printImg.Width;
            pages = 0;
            using (PrintDocument printDoc = new PrintDocument())
            {
                printDoc.PrinterSettings.PrinterName = isTif ? PrinterTif : PrinterMain;
                if (!printDoc.PrinterSettings.IsValid)
                    throw new InvalidPrinterException(printDoc.PrinterSettings);

                PrintImageObj = true;
                printDoc.PrintPage += TiffPrintPage;
                printDoc.DefaultPageSettings.Landscape = w > h;
                printDoc.EndPrint += PrintTiffFileEndded;
                printDoc.PrintController = new StandardPrintController();
                printDoc.Print();
            }
        }

        private void PrintTiffFileEndded(object sender, PrintEventArgs e)
        {
            printCancelled = e.Cancel;
            PrintImageObj = false;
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
                PrintPdfObj = true;
                SimpleLog.Log("Print Pdf :  " + filename);
                PdfDocument doc = new PdfDocument();
                doc.LoadFromFile(filename);

                doc.PrintSettings.EndPrint += PrintSettings_EndPrint;
                doc.PrintSettings.PrinterName = cboPrinter.SelectedItem.ToString();
                //doc.PrintSettings.PaperSize = new PaperSize().
                doc.PrintSettings.PaperSettings += delegate (object sender, PdfPaperSettingsEventArgs e)
                {
                    SimpleLog.Log("Print Pdf :  " + filename + "  ---   using tray : " + trays[cboFiles.SelectedItem.ToString()]);
                    e.CurrentPaperSource = trays[cboFiles.SelectedItem.ToString()];
                };
                doc.Print();
                return true;
            }
            catch (Exception ex)
            {
                SimpleLog.Log(ex);
                PrintPdfObj = false;
                txtDetails.Text = @"Error : " + ex.Message;
                return false;
            }
            //try
            //{
            //    SimpleLog.Info ( "Enter PrintPdf.." );
            //    PrintPdfObj = true;
            //    // Create the printer settings for our printer
            //    var printerSettings = new PrinterSettings
            //    {
            //        PrinterName = PrinterMain,
            //        Copies = 1
            //    };
            //    SimpleLog.Info ( "After Set Settings.." );
            //    // Create our page settings for the paper size selected
            //    var pageSettings = new PageSettings(printerSettings)
            //    {
            //        Margins = new Margins ( 0, 0, 0, 0 )
            //    };
            //    SimpleLog.Info ( "After Set Margins.." );
            //    foreach (PaperSize paperSize in printerSettings.PaperSizes) {
            //        if (paperSize.PaperName == "A4") {
            //            pageSettings.PaperSize = paperSize;
            //            break;
            //        }
            //        SimpleLog.Info ( "After Set PaperSize.." );
            //    }

            //    // Now print the PDF document
            //    using (var document = PdfDocument.Load ( filename )) {
            //        using (var printDocument = document.CreatePrintDocument (PdfPrintMode.ShrinkToMargin)) {
            //            SimpleLog.Info ( "Set Print Object.." );
            //            printDocument.PrinterSettings = printerSettings;
            //            printDocument.DefaultPageSettings = pageSettings;
            //            printDocument.PrintController = new StandardPrintController ();
            //            printDocument.EndPrint += (sender, args) =>
            //            {
            //                SimpleLog.Info ( "Print Ended.." );
            //                PrintPdfObj = false;
            //            };
            //            printDocument.Print ();
            //            SimpleLog.Info ( "After Print Method.." );
            //        }
            //    }
            //    return true;
            //}
            //catch(Exception ex)
            //{
            //    SimpleLog.Log(ex);
            //    txtDetails.Text = @"Error : " + ex.Message;
            //    return false;
            //}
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

        //private void cboMain_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    //PrinterMain = cboMain.SelectedItem.ToString();
        //    //Properties.Settings.Default.PrinterMain = PrinterMain;
        //    //Properties.Settings.Default.Save();
        //}

        //private void cboTrays_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    //PrinterTray = cboTrays.SelectedItem.ToString();
        //    //Properties.Settings.Default.PrinterTrays = PrinterTray;
        //    //Properties.Settings.Default.Save();
        //}
        private void PrintSettings_EndPrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            printCancelled = e.Cancel;
            SimpleLog.Info("Print Ended..");
            PrintPdfObj = false;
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

        private void cboBlank_SelectedIndexChanged ( object sender, EventArgs e )
        {
            var index = cboBlank.SelectedIndex;
            PrintBlankMode = index;
            //fPrintBlank = index;
            Properties.Settings.Default.PrintBlank = index;
            Properties.Settings.Default.Save ();
        }
        private List<string> GetAllPrinterList()
        {
            var _prntrs = new List<string>();
            //ManagementScope objScope = new ManagementScope(ManagementPath.DefaultPath); //For the local Access
            //objScope.Connect();

            //SelectQuery selectQuery = new SelectQuery();
            //selectQuery.QueryString = "Select * from win32_Printer";
            //ManagementObjectSearcher MOS = new ManagementObjectSearcher(objScope, selectQuery);
            //ManagementObjectCollection MOC = MOS.Get();
            //foreach (ManagementObject mo in MOC)
            //{
            //    _prntrs.Add(mo["Name"].ToString());
            //}
            foreach (string printer in PrinterSettings.InstalledPrinters)
            {
                _prntrs.Add(printer);
            }
            return _prntrs;
        }

        private void cboPrinter_SelectedIndexChanged(object sender, EventArgs e)
        {
            var printerName = cboPrinter.SelectedItem.ToString();
            var counterBlank = -1;
            var counterFiles = -1;
            PrintDocument printDoc = new PrintDocument();
            printDoc.PrinterSettings.PrinterName = printerName;
            if (printDoc.PrinterSettings.IsValid)
            {
                Properties.Settings.Default.PrinterMain = printerName;
                Properties.Settings.Default.Save();
                PaperSource pkSource;
                trays.Clear();
                for (int i = 0; i < printDoc.PrinterSettings.PaperSources.Count; i++)
                {
                    pkSource = printDoc.PrinterSettings.PaperSources[i];
                    if (!cboFiles.Items.Contains(pkSource.SourceName))
                    {
                        cboFiles.Items.Add(pkSource.SourceName);
                    }
                    if (!cboSep.Items.Contains(pkSource.SourceName))
                    {
                        cboSep.Items.Add(pkSource.SourceName);
                    }
                    if (!trays.ContainsKey(pkSource.SourceName))
                    {
                        trays.Add(pkSource.SourceName, pkSource);
                    }
                    
                    if (!string.IsNullOrEmpty(Properties.Settings.Default.TrayBlank) && pkSource.SourceName == Properties.Settings.Default.TrayBlank)
                    {
                        counterBlank = i;
                    }
                    if (!string.IsNullOrEmpty(Properties.Settings.Default.TrayFiles) && pkSource.SourceName == Properties.Settings.Default.TrayFiles)
                    {
                        counterFiles = i;
                    }
                }
            }
            else
            {
                MessageBox.Show("Printer is not valid");
            }
            if(counterBlank > -1)
            {
                cboSep.SelectedIndex = counterBlank;
            }
            if (counterFiles > -1)
            {
                cboFiles.SelectedIndex = counterFiles;
            }
        }

        private void cboSep_SelectedIndexChanged(object sender, EventArgs e)
        {
            var tray = cboSep.SelectedItem.ToString();
            Properties.Settings.Default.TrayBlank = tray;
            Properties.Settings.Default.Save();
        }

        private void cboFiles_SelectedIndexChanged(object sender, EventArgs e)
        {
            var tray = cboFiles.SelectedItem.ToString();
            Properties.Settings.Default.TrayFiles = tray;
            Properties.Settings.Default.Save();
        }

        private void bArchiveBrowse_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                dialog.Description = @"בחר תקייה של הארכיון.";
                dialog.ShowNewFolderButton = false;
                dialog.RootFolder = Environment.SpecialFolder.MyComputer;
                dialog.SelectedPath = string.IsNullOrEmpty(OpenFolder) ? folder : OpenFolder;
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    folder = dialog.SelectedPath;
                    txtArchive.Text = folder;
                    Properties.Settings.Default.Archive = folder;
                    Properties.Settings.Default.Save();
                }
            }
        }
       
    }
}
