using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace MS.Internal.Interop
{
	// Token: 0x02000088 RID: 136
	[BestFitMapping(false)]
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	internal class WIN32_FIND_DATAW
	{
		// Token: 0x040009C4 RID: 2500
		public FileAttributes dwFileAttributes;

		// Token: 0x040009C5 RID: 2501
		public FILETIME ftCreationTime;

		// Token: 0x040009C6 RID: 2502
		public FILETIME ftLastAccessTime;

		// Token: 0x040009C7 RID: 2503
		public FILETIME ftLastWriteTime;

		// Token: 0x040009C8 RID: 2504
		public int nFileSizeHigh;

		// Token: 0x040009C9 RID: 2505
		public int nFileSizeLow;

		// Token: 0x040009CA RID: 2506
		public int dwReserved0;

		// Token: 0x040009CB RID: 2507
		public int dwReserved1;

		// Token: 0x040009CC RID: 2508
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
		public string cFileName;

		// Token: 0x040009CD RID: 2509
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 14)]
		public string cAlternateFileName;
	}
}
