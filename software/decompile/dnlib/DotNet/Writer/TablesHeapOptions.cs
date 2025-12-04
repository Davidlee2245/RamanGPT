using System;

namespace dnlib.DotNet.Writer
{
	// Token: 0x020001B3 RID: 435
	public sealed class TablesHeapOptions
	{
		// Token: 0x060017BF RID: 6079 RVA: 0x00049F60 File Offset: 0x00048160
		public static TablesHeapOptions CreatePortablePdbV1_0()
		{
			return new TablesHeapOptions
			{
				Reserved1 = new uint?(0U),
				MajorVersion = new byte?((byte)2),
				MinorVersion = new byte?(0),
				UseENC = null,
				ExtraData = null,
				HasDeletedRows = null
			};
		}

		// Token: 0x0400081B RID: 2075
		public uint? Reserved1;

		// Token: 0x0400081C RID: 2076
		public byte? MajorVersion;

		// Token: 0x0400081D RID: 2077
		public byte? MinorVersion;

		// Token: 0x0400081E RID: 2078
		public bool? UseENC;

		// Token: 0x0400081F RID: 2079
		public uint? ExtraData;

		// Token: 0x04000820 RID: 2080
		public bool? HasDeletedRows;
	}
}
