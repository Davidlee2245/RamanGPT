using System;
using System.Diagnostics;
using System.IO;
using System.Runtime;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using dnlib;
using dnSpy.Contracts.ETW;
using dnSpy.Properties;

namespace dnSpy.MainApp
{
	// Token: 0x020002B9 RID: 697
	public static class StartUpClass
	{
		// Token: 0x0600181E RID: 6174 RVA: 0x000602AC File Offset: 0x0005E4AC
		[STAThread]
		public static void Main()
		{
			DnSpyEventSource.Log.StartupStart();
			Stopwatch sw = Stopwatch.StartNew();
			try
			{
				string folder = BGJitUtils.GetFolder();
				Directory.CreateDirectory(folder);
				ProfileOptimization.SetProfileRoot(folder);
				ProfileOptimization.StartProfile("startup.profile");
			}
			catch
			{
			}
			if (!Settings.IsThreadSafe)
			{
				StartUpClass.ErrorNotThreadSafe();
			}
			bool readSettings = (Keyboard.Modifiers & ModifierKeys.Shift) == ModifierKeys.None;
			if (!readSettings)
			{
				readSettings = StartUpClass.AskReadSettings();
			}
			new App(readSettings, sw).Run();
		}

		// Token: 0x0600181F RID: 6175 RVA: 0x00060328 File Offset: 0x0005E528
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static void ErrorNotThreadSafe()
		{
			MessageBox.Show("dnlib wasn't compiled with THREAD_SAFE defined.");
			Environment.Exit(1);
		}

		// Token: 0x06001820 RID: 6176 RVA: 0x0006033B File Offset: 0x0005E53B
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static bool AskReadSettings()
		{
			return MessageBox.Show(dnSpy_Resources.AskReadSettings, "dnSpy", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.Yes, MessageBoxOptions.DefaultDesktopOnly) != MessageBoxResult.No;
		}
	}
}
