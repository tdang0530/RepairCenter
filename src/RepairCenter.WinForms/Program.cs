using RepairCenter.WinForms.Forms;

namespace RepairCenter.WinForms;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
#if DEBUG
        
        if (args.Contains("--frm-main"))
        {
            using var frmMain = new FrmMain();
            Application.Run(frmMain);
            if (!frmMain.DaDangXuat) return;
        }
#endif
        Application.Run(new FrmLogin());
    }
}
