using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using MS.Internal.PresentationCore;

namespace MS.Win32.Compile
{
	// Token: 0x02000087 RID: 135
	[FriendAccessAllowed]
	internal static class UnsafeNativeMethods
	{
		// Token: 0x0600019B RID: 411
		[DllImport("shfolder.dll", BestFitMapping = false, CharSet = CharSet.Auto)]
		public static extern int SHGetFolderPath(IntPtr hwndOwner, int nFolder, IntPtr hToken, int dwFlags, StringBuilder lpszPath);

		// Token: 0x0600019C RID: 412
		[DllImport("urlmon.dll", CharSet = CharSet.Unicode)]
		internal static extern int FindMimeFromData(IBindCtx pBC, string wszUrl, IntPtr Buffer, int cbSize, string wzMimeProposed, int dwMimeFlags, out string wzMimeOut, int dwReserved);
	}
}
