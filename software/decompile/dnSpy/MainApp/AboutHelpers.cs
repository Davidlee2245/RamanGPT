using System;
using System.Diagnostics;
using dnSpy.Contracts.App;
using dnSpy.Properties;

namespace dnSpy.MainApp
{
	// Token: 0x02000270 RID: 624
	internal static class AboutHelpers
	{
		// Token: 0x06001687 RID: 5767 RVA: 0x0005A3B0 File Offset: 0x000585B0
		public static void OpenWebPage(string url, IMessageBoxService messageBoxService)
		{
			try
			{
				Process.Start(new ProcessStartInfo(url)
				{
					UseShellExecute = true
				});
			}
			catch
			{
				messageBoxService.Show(dnSpy_Resources.CouldNotStartBrowser, MsgBoxButton.OK, null);
			}
		}

		// Token: 0x04000858 RID: 2136
		public const string BASE_URL = "https://github.com/dnSpy/dnSpy/";

		// Token: 0x04000859 RID: 2137
		public const string BUILD_URL = "https://github.com/dnSpy/dnSpy/actions";
	}
}
