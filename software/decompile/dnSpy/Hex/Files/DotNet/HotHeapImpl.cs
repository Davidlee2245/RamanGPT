using System;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003D5 RID: 981
	internal sealed class HotHeapImpl : HotHeap, IDotNetHeap
	{
		// Token: 0x17000A2D RID: 2605
		// (get) Token: 0x060021A0 RID: 8608 RVA: 0x00088699 File Offset: 0x00086899
		public override DotNetMetadataHeaders Metadata
		{
			get
			{
				return this.metadata;
			}
		}

		// Token: 0x060021A1 RID: 8609 RVA: 0x000886A1 File Offset: 0x000868A1
		public HotHeapImpl(HexBufferSpan span) : base(span)
		{
		}

		// Token: 0x060021A2 RID: 8610 RVA: 0x000886AA File Offset: 0x000868AA
		void IDotNetHeap.SetMetadata(DotNetMetadataHeaders metadata)
		{
			this.metadata = metadata;
		}

		// Token: 0x04000CEF RID: 3311
		private DotNetMetadataHeaders metadata;
	}
}
