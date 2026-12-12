using System;
using System.Windows.Forms;
using TaifClinicSystem.Forms;

namespace TaifClinicSystem
{
    internal static class Program
    {
        // Application entry point
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }
}
