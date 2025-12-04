using System;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003BE RID: 958
	internal sealed class DotNetEmbeddedResourceImpl : DotNetEmbeddedResource
	{
		// Token: 0x170009D2 RID: 2514
		// (get) Token: 0x060020E0 RID: 8416 RVA: 0x00082823 File Offset: 0x00080A23
		public override StructField<UInt32Data> Size { get; }

		// Token: 0x170009D3 RID: 2515
		// (get) Token: 0x060020E1 RID: 8417 RVA: 0x0008282B File Offset: 0x00080A2B
		public override StructField<VirtualArrayData<ByteData>> Content { get; }

		// Token: 0x170009D4 RID: 2516
		// (get) Token: 0x060020E2 RID: 8418 RVA: 0x00082833 File Offset: 0x00080A33
		protected override BufferField[] Fields { get; }

		// Token: 0x060020E3 RID: 8419 RVA: 0x0008283C File Offset: 0x00080A3C
		public DotNetEmbeddedResourceImpl(DotNetResourceProvider resourceProvider, HexBufferSpan span, uint token) : base(resourceProvider, span, token)
		{
			if (span.Length < 4)
			{
				throw new ArgumentOutOfRangeException("span");
			}
			this.Size = new StructField<UInt32Data>("Size", new UInt32Data(span.Buffer, span.Start.Position));
			this.Content = new StructField<VirtualArrayData<ByteData>>("Content", ArrayData.CreateVirtualByteArray(HexBufferSpan.FromBounds(span.Start + 4, span.End), null));
			this.Fields = new BufferField[]
			{
				this.Size,
				this.Content
			};
		}
	}
}
