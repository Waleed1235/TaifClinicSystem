using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using TaifClinicSystem.Forms;

namespace TaifClinicSystem
{
    internal static class Program
    {
        // Application entry point
        [STAThread]
        static void Main(string[] args)
        {
            ApplicationConfiguration.Initialize();
            var mainForm = new MainForm();

            // Optional --capture <path> flag to save a screenshot for documentation
            if (args.Length == 2 && args[0] == "--capture")
            {
                string outputPath = args[1];
                mainForm.Shown += (s, e) =>
                {
                    var timer = new System.Windows.Forms.Timer { Interval = 800 };
                    timer.Tick += (ts, te) =>
                    {
                        timer.Stop();
                        using var bmp = new Bitmap(mainForm.Width, mainForm.Height);
                        mainForm.DrawToBitmap(bmp, new Rectangle(0, 0, mainForm.Width, mainForm.Height));
                        bmp.Save(outputPath, ImageFormat.Png);
                        mainForm.Close();
                    };
                    timer.Start();
                };
            }

            Application.Run(mainForm);
        }
    }
}
