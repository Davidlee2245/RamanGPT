using System;

namespace dnlib.DotNet.Writer
{
	// Token: 0x02000198 RID: 408
	public readonly struct ContentId
	{
		// Token: 0x06001629 RID: 5673 RVA: 0x0004108D File Offset: 0x0003F28D
		public ContentId(Guid guid, uint timestamp)
		{
			this.Guid = guid;
			this.Timestamp = timestamp;
		}

		// Token: 0x04000727 RID: 1831
		public readonly Guid Guid;

		// Token: 0x04000728 RID: 1832
		public readonly uint Timestamp;
	}
}
