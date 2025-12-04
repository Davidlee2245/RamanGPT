using System;
using System.Runtime.InteropServices.ComTypes;

namespace MS.Internal.IO.Packaging
{
	// Token: 0x020000BC RID: 188
	internal struct STATPROPSETSTG
	{
		// Token: 0x04000C3E RID: 3134
		private Guid fmtid;

		// Token: 0x04000C3F RID: 3135
		private Guid clsid;

		// Token: 0x04000C40 RID: 3136
		private uint grfFlags;

		// Token: 0x04000C41 RID: 3137
		private FILETIME mtime;

		// Token: 0x04000C42 RID: 3138
		private FILETIME ctime;

		// Token: 0x04000C43 RID: 3139
		private FILETIME atime;

		// Token: 0x04000C44 RID: 3140
		private uint dwOSVersion;
	}
}
