using System;
using System.Collections.Generic;

namespace dnlib.DotNet.Writer
{
	// Token: 0x02000185 RID: 389
	public readonly struct MetadataHeapsAddedEventArgs
	{
		// Token: 0x170006A9 RID: 1705
		// (get) Token: 0x06001497 RID: 5271 RVA: 0x0003905D File Offset: 0x0003725D
		public Metadata Metadata { get; }

		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x06001498 RID: 5272 RVA: 0x00039065 File Offset: 0x00037265
		public List<IHeap> Heaps { get; }

		// Token: 0x06001499 RID: 5273 RVA: 0x0003906D File Offset: 0x0003726D
		public MetadataHeapsAddedEventArgs(Metadata metadata, List<IHeap> heaps)
		{
			if (metadata == null)
			{
				throw new ArgumentNullException("metadata");
			}
			this.Metadata = metadata;
			if (heaps == null)
			{
				throw new ArgumentNullException("heaps");
			}
			this.Heaps = heaps;
		}
	}
}
