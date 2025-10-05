using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LatihanLKS2
{
    internal class Helper
    {
        public static void msw(string message)
        {
            MessageBox.Show(message);
        }

        public static void msi(string message)
        {
            MessageBox.Show(message); 
        }

        public static int Id;
        public static string Password;
        public static string Name;
    }
}
