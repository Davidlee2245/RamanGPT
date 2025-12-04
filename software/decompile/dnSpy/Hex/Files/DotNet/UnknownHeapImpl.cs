using System;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003FC RID: 1020
	internal sealed class UnknownHeapImpl : UnknownHeap, IDotNetHeap
	{
		// Token: 0x17000A6A RID: 2666
		// (get) Token: 0x06002252 RID: 8786 RVA: 0x0008CABA File Offset: 0x0008ACBA
		public override DotNetMetadataHeaders Metadata
		{
			get
			{
				return this.metadata;
			}
		}

		// Token: 0x06002253 RID: 8787 RVA: 0x0008CAC2 File Offset: 0x0008ACC2
		public UnknownHeapImpl(HexBufferSpan span) : base(span)
		{
		}

		// Token: 0x06002254 RID: 8788 RVA: 0x0008CACB File Offset: 0x0008ACCB
		void IDotNetHeap.SetMetadata(DotNetMetadataHeaders metadata)
		{
			this.metadata = metadata;
		}

		// Token: 0x04000D56 RID: 3414
		private DotNetMetadataHeaders metadata;
	}
}
