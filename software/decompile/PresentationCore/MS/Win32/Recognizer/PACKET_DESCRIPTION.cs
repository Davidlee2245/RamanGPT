using System;

namespace MS.Win32.Recognizer
{
	// Token: 0x02000051 RID: 81
	internal struct PACKET_DESCRIPTION
	{
		// Token: 0x040000E1 RID: 225
		public uint cbPacketSize;

		// Token: 0x040000E2 RID: 226
		public uint cPacketProperties;

		// Token: 0x040000E3 RID: 227
		public IntPtr pPacketProperties;

		// Token: 0x040000E4 RID: 228
		public uint cButtons;

		// Token: 0x040000E5 RID: 229
		public IntPtr pguidButtons;
	}
}
