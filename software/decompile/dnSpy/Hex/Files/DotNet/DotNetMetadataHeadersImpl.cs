using System;
using System.Collections.ObjectModel;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003C5 RID: 965
	internal sealed class DotNetMetadataHeadersImpl : DotNetMetadataHeaders
	{
		// Token: 0x170009EE RID: 2542
		// (get) Token: 0x06002125 RID: 8485 RVA: 0x000845E0 File Offset: 0x000827E0
		public override DotNetMetadataHeaderData MetadataHeader { get; }

		// Token: 0x170009EF RID: 2543
		// (get) Token: 0x06002126 RID: 8486 RVA: 0x000845E8 File Offset: 0x000827E8
		public override TablesHeap TablesStream { get; }

		// Token: 0x170009F0 RID: 2544
		// (get) Token: 0x06002127 RID: 8487 RVA: 0x000845F0 File Offset: 0x000827F0
		public override StringsHeap StringsStream { get; }

		// Token: 0x170009F1 RID: 2545
		// (get) Token: 0x06002128 RID: 8488 RVA: 0x000845F8 File Offset: 0x000827F8
		public override USHeap USStream { get; }

		// Token: 0x170009F2 RID: 2546
		// (get) Token: 0x06002129 RID: 8489 RVA: 0x00084600 File Offset: 0x00082800
		public override GUIDHeap GUIDStream { get; }

		// Token: 0x170009F3 RID: 2547
		// (get) Token: 0x0600212A RID: 8490 RVA: 0x00084608 File Offset: 0x00082808
		public override BlobHeap BlobStream { get; }

		// Token: 0x170009F4 RID: 2548
		// (get) Token: 0x0600212B RID: 8491 RVA: 0x00084610 File Offset: 0x00082810
		public override PdbHeap PdbStream { get; }

		// Token: 0x170009F5 RID: 2549
		// (get) Token: 0x0600212C RID: 8492 RVA: 0x00084618 File Offset: 0x00082818
		public override ReadOnlyCollection<DotNetHeap> Streams { get; }

		// Token: 0x0600212D RID: 8493 RVA: 0x00084620 File Offset: 0x00082820
		public DotNetMetadataHeadersImpl(HexSpan metadataSpan, DotNetMetadataHeaderData metadataHeader, DotNetHeap[] streams) : base(metadataSpan)
		{
			if (metadataHeader == null)
			{
				throw new ArgumentNullException("metadataHeader");
			}
			this.MetadataHeader = metadataHeader;
			this.Streams = new ReadOnlyCollection<DotNetHeap>(streams);
			this.TablesStream = this.FindStream<TablesHeap>(streams);
			this.StringsStream = this.FindStream<StringsHeap>(streams);
			this.USStream = this.FindStream<USHeap>(streams);
			this.GUIDStream = this.FindStream<GUIDHeap>(streams);
			this.BlobStream = this.FindStream<BlobHeap>(streams);
			this.PdbStream = this.FindStream<PdbHeap>(streams);
			for (int i = 0; i < streams.Length; i++)
			{
				((IDotNetHeap)streams[i]).SetMetadata(this);
			}
		}

		// Token: 0x0600212E RID: 8494 RVA: 0x000846C4 File Offset: 0x000828C4
		private T FindStream<T>(DotNetHeap[] streams) where T : DotNetHeap
		{
			for (int i = 0; i < streams.Length; i++)
			{
				T t = streams[i] as T;
				if (t != null)
				{
					return t;
				}
			}
			return default(T);
		}

		// Token: 0x0600212F RID: 8495 RVA: 0x00084704 File Offset: 0x00082904
		public override ComplexData GetStructure(HexPosition position)
		{
			if (!base.MetadataSpan.Contains(position))
			{
				return null;
			}
			if (this.MetadataHeader.Span.Span.Contains(position))
			{
				return this.MetadataHeader;
			}
			foreach (DotNetHeap stream in this.Streams)
			{
				if (stream.Span.Span.Contains(position))
				{
					return stream.GetStructure(position);
				}
			}
			return null;
		}
	}
}
