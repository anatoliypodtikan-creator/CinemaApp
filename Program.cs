using System;
using System.Windows.Forms;
using CinemaApp.Forms;
using System.Drawing;

namespace CinemaApp
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            DataStore.Seed();
            Application.Run(new FormEnter());
        }
    }
}
