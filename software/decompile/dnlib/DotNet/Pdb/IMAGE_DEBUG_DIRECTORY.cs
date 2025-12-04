using System;
using dnlib.PE;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001C8 RID: 456
	public struct IMAGE_DEBUG_DIRECTORY
	{
		// Token: 0x040008B1 RID: 2225
		public uint Characteristics;

		// Token: 0x040008B2 RID: 2226
		public uint TimeDateStamp;

		// Token: 0x040008B3 RID: 2227
		public ushort MajorVersion;

		// Token: 0x040008B4 RID: 2228
		public ushort MinorVersion;

		// Token: 0x040008B5 RID: 2229
		public ImageDebugType Type;

		// Token: 0x040008B6 RID: 2230
		public uint SizeOfData;

		// Token: 0x040008B7 RID: 2231
		public uint AddressOfRawData;

		// Token: 0x040008B8 RID: 2232
		public uint PointerToRawData;
	}
}
