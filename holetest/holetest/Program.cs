using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace holetest
{
    internal static class Program
    {
        /// <summary>
        /// 程序入口。WinForms 须 STA 线程；主逻辑在 Form1 + MeasurementSystemController。
        /// 编译平台：x86（ACS/基恩士 DLL 要求）。
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
