using System;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200012D RID: 301
	internal readonly struct MetadataAndOrder<TMetadata>
	{
		// Token: 0x17000285 RID: 645
		// (get) Token: 0x060009B5 RID: 2485 RVA: 0x0002C87B File Offset: 0x0002AA7B
		public TMetadata Metadata { get; }

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x060009B6 RID: 2486 RVA: 0x0002C883 File Offset: 0x0002AA83
		public int Order { get; }

		// Token: 0x060009B7 RID: 2487 RVA: 0x0002C88B File Offset: 0x0002AA8B
		public MetadataAndOrder(TMetadata metadata, int order)
		{
			this.Metadata = metadata;
			this.Order = order;
		}
	}
}
