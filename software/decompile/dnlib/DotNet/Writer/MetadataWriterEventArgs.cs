using System;

namespace dnlib.DotNet.Writer
{
	// Token: 0x02000189 RID: 393
	public readonly struct MetadataWriterEventArgs
	{
		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x060014AD RID: 5293 RVA: 0x00039499 File Offset: 0x00037699
		public Metadata Metadata { get; }

		// Token: 0x170006B1 RID: 1713
		// (get) Token: 0x060014AE RID: 5294 RVA: 0x000394A1 File Offset: 0x000376A1
		public MetadataEvent Event { get; }

		// Token: 0x060014AF RID: 5295 RVA: 0x000394A9 File Offset: 0x000376A9
		public MetadataWriterEventArgs(Metadata metadata, MetadataEvent @event)
		{
			if (metadata == null)
			{
				throw new ArgumentNullException("metadata");
			}
			this.Metadata = metadata;
			this.Event = @event;
		}
	}
}
