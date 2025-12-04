using System;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003D4 RID: 980
	internal sealed class GUIDHeapImpl : GUIDHeap, IDotNetHeap
	{
		// Token: 0x17000A2C RID: 2604
		// (get) Token: 0x0600219C RID: 8604 RVA: 0x000885E9 File Offset: 0x000867E9
		public override DotNetMetadataHeaders Metadata
		{
			get
			{
				return this.metadata;
			}
		}

		// Token: 0x0600219D RID: 8605 RVA: 0x000885F1 File Offset: 0x000867F1
		public GUIDHeapImpl(HexBufferSpan span) : base(span)
		{
		}

		// Token: 0x0600219E RID: 8606 RVA: 0x000885FC File Offset: 0x000867FC
		public override ComplexData GetStructure(HexPosition position)
		{
			if (!base.Span.Contains(position))
			{
				return null;
			}
			uint index = (uint)((position - base.Span.Span.Start).ToUInt64() / 16UL);
			if (!base.IsValidIndex(index + 1U))
			{
				return null;
			}
			return new GuidHeapRecordData(base.Span.Buffer, base.Span.Span.Start + (ulong)index * 16UL, this, index + 1U);
		}

		// Token: 0x0600219F RID: 8607 RVA: 0x00088690 File Offset: 0x00086890
		void IDotNetHeap.SetMetadata(DotNetMetadataHeaders metadata)
		{
			this.metadata = metadata;
		}

		// Token: 0x04000CEE RID: 3310
		private DotNetMetadataHeaders metadata;
	}
}
