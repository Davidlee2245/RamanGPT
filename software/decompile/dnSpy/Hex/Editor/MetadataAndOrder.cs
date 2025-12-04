using System;

namespace dnSpy.Hex.Editor
{
	// Token: 0x0200045E RID: 1118
	internal readonly struct MetadataAndOrder<TMetadata>
	{
		// Token: 0x17000AD7 RID: 2775
		// (get) Token: 0x06002567 RID: 9575 RVA: 0x0009DCA6 File Offset: 0x0009BEA6
		public TMetadata Metadata { get; }

		// Token: 0x17000AD8 RID: 2776
		// (get) Token: 0x06002568 RID: 9576 RVA: 0x0009DCAE File Offset: 0x0009BEAE
		public int Order { get; }

		// Token: 0x06002569 RID: 9577 RVA: 0x0009DCB6 File Offset: 0x0009BEB6
		public MetadataAndOrder(TMetadata metadata, int order)
		{
			this.Metadata = metadata;
			this.Order = order;
		}
	}
}
