using System;
using System.IO;

namespace dnSpy.MainApp
{
	// Token: 0x02000283 RID: 643
	internal static class BGJitUtils
	{
		// Token: 0x06001725 RID: 5925 RVA: 0x0005CF94 File Offset: 0x0005B194
		public static string GetFolder()
		{
			return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "dnSpy", "Startup" + (IntPtr.Size * 8).ToString(), "net");
		}
	}
}
