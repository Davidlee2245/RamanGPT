using System;
using dnlib.DotNet.MD;

namespace dnlib.DotNet.Writer
{
	// Token: 0x0200018D RID: 397
	public sealed class MetadataHeaderOptions
	{
		// Token: 0x06001596 RID: 5526 RVA: 0x0003ED94 File Offset: 0x0003CF94
		public static MetadataHeaderOptions CreatePortablePdbV1_0()
		{
			return new MetadataHeaderOptions
			{
				Signature = new uint?(1112167234U),
				MajorVersion = new ushort?((ushort)1),
				MinorVersion = new ushort?((ushort)1),
				Reserved1 = new uint?(0U),
				VersionString = "PDB v1.0",
				StorageFlags = new StorageFlags?(dnlib.DotNet.MD.StorageFlags.Normal),
				Reserved2 = new byte?(0)
			};
		}

		// Token: 0x040006DE RID: 1758
		public const string DEFAULT_VERSION_STRING = "v2.0.50727";

		// Token: 0x040006DF RID: 1759
		public const uint DEFAULT_SIGNATURE = 1112167234U;

		// Token: 0x040006E0 RID: 1760
		public uint? Signature;

		// Token: 0x040006E1 RID: 1761
		public ushort? MajorVersion;

		// Token: 0x040006E2 RID: 1762
		public ushort? MinorVersion;

		// Token: 0x040006E3 RID: 1763
		public uint? Reserved1;

		// Token: 0x040006E4 RID: 1764
		public string VersionString;

		// Token: 0x040006E5 RID: 1765
		public StorageFlags? StorageFlags;

		// Token: 0x040006E6 RID: 1766
		public byte? Reserved2;
	}
}
