using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using WFA_SeoulStay.Properties;

namespace WFA_SeoulStay
{
    internal static class Program
    {
        /// <summary>
        /// Ponto de entrada principal para o aplicativo.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (Settings.Default.IsLogged == true)
            {
                Application.Run(new Form2());
            } else
            {
                Application.Run(new Form1());
            }
        }

        public static DialogResult Alert(this string text)
        {
            return MessageBox.Show(text, "Alerta - SeoulStay", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
