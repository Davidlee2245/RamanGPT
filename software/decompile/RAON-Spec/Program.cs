using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Arction.WinForms.Charting;

namespace RAON_Spec
{
	// Token: 0x02000012 RID: 18
	internal static class Program
	{
		// Token: 0x0600041F RID: 1055 RVA: 0x000809F4 File Offset: 0x0007EBF4
		[STAThread]
		private static void Main()
		{
			LightningChartUltimate.SetDeploymentKey("lgCAAFXtRtCDONUBJABVcGRhdGVhYmxlVGlsbD0yMDE4LTEyLTI4I1JldmlzaW9uPTAD/78BRr/Bz/psbv29xT1tL2WwdQOdEuzc7aoF+cSnTLoYcbOd28DE9VrWfJcU+gJgYNvUVAi+F4kyEFAeYISYX4Ta8sDBmQm8m1wa38D0APcV/YrsltGpaHz09oIkIBl0IzQRe51gAvnAhLeWI7GL/Hyzv8mS//Nszpk6Cd/GcBgQ5eN3Xn/DVWPtUFhjmKDUr0Ep1nxMca7lqxWbrDKWBb6XZx71d/qGyIz1BxI5XFmDoSEWJ22kZ+ow5sgWfeOS0a0Jo4plhjZW1/H8MUgRle7Lh7dfTHBDY66vHYgTXV2Azkbg0r+Cq2mCV/s7uSyZTGL+THDnqFSSXaOfNvhNYHL3l/0tAo0dVMxGZ8+uQN4BaX6ka3v16J5Vs/SJBCjStBhJsV3c4fWpdk5MI7oroYvQUKHpVRDu7C6sVUaI22yJ4AOE/b4qNOKh0zv+9fPBKQbMsn7quVWqJE8u1ucg3/l/DxJF5yHf1urYhhuihasLae3npBdl/xQheAOrrs+n8Z+E");
			if (!Program.IsOnlyProcess())
			{
				Process[] processList = Process.GetProcessesByName("RAON-Spec");
				if (processList != null && processList.Length != 0)
				{
					if (MessageBox.Show("The program is already running. Quit running program?", "RAON-Spec", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.Cancel)
					{
						return;
					}
					for (int i = 0; i < processList.Length; i++)
					{
						processList[i].Kill();
						Thread.Sleep(1000);
					}
				}
			}
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			LoadingForm loadingForm = new LoadingForm();
			loadingForm.Show();
			Application.Run(new MainForm(loadingForm));
		}

		// Token: 0x06000420 RID: 1056
		[DllImport("user32.dll")]
		public static extern bool EnumWindows(Program.EnumWindowsProcDel lpEnumFunc, int lParam);

		// Token: 0x06000421 RID: 1057
		[DllImport("user32.dll")]
		public static extern int GetWindowThreadProcessId(IntPtr hWnd, ref int lpdwProcessId);

		// Token: 0x06000422 RID: 1058
		[DllImport("user32.dll")]
		public static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

		// Token: 0x06000423 RID: 1059 RVA: 0x00080A7C File Offset: 0x0007EC7C
		private static bool EnumWindowsProc(IntPtr hWnd, int lParam)
		{
			int processId = 0;
			Program.GetWindowThreadProcessId(hWnd, ref processId);
			StringBuilder caption = new StringBuilder(1024);
			Program.GetWindowText(hWnd, caption, 1024);
			if (processId == lParam && caption.ToString().IndexOf("RAON-Spec", StringComparison.OrdinalIgnoreCase) != -1)
			{
				Program.m_bIsAlreadyExcuted = true;
			}
			return true;
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x00080ACC File Offset: 0x0007ECCC
		public static bool IsOnlyProcess()
		{
			foreach (Process proc in Process.GetProcessesByName("RAON-Spec"))
			{
				if (proc.Id != Process.GetCurrentProcess().Id)
				{
					Program.EnumWindows(new Program.EnumWindowsProcDel(Program.EnumWindowsProc), proc.Id);
				}
			}
			return !Program.m_bIsAlreadyExcuted;
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x00080B2A File Offset: 0x0007ED2A
		private static void Application_ThreadException(object sender, ThreadExceptionEventArgs e)
		{
			Trace.WriteLine("Application_ThreadException " + e.Exception.Message);
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x00080B46 File Offset: 0x0007ED46
		private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
		{
			Trace.WriteLine("CurrentDomain_UnhandledException " + ((Exception)e.ExceptionObject).Message);
		}

		// Token: 0x04000590 RID: 1424
		private static bool m_bIsAlreadyExcuted;

		// Token: 0x02000078 RID: 120
		// (Invoke) Token: 0x06000633 RID: 1587
		public delegate bool EnumWindowsProcDel(IntPtr hWnd, int lParam);
	}
}
