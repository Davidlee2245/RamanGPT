using System;
using System.Collections.ObjectModel;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003D7 RID: 983
	internal sealed class InvalidMethodBodyImpl : InvalidMethodBody
	{
		// Token: 0x17000A2E RID: 2606
		// (get) Token: 0x060021A4 RID: 8612 RVA: 0x000886B3 File Offset: 0x000868B3
		public override StructField<VirtualArrayData<ByteData>> Instructions { get; }

		// Token: 0x17000A2F RID: 2607
		// (get) Token: 0x060021A5 RID: 8613 RVA: 0x000886BB File Offset: 0x000868BB
		protected override BufferField[] Fields { get; }

		// Token: 0x060021A6 RID: 8614 RVA: 0x000886C4 File Offset: 0x000868C4
		public InvalidMethodBodyImpl(DotNetMethodProvider methodProvider, HexBufferSpan span, ReadOnlyCollection<uint> tokens) : base(methodProvider, span, tokens)
		{
			HexBuffer buffer = span.Buffer;
			HexPosition position = span.Start.Position;
			this.Instructions = new StructField<VirtualArrayData<ByteData>>("Instructions", ArrayData.CreateVirtualByteArray(HexBufferSpan.FromBounds(span.Start, span.End), "Instructions"));
			this.Fields = new BufferField[]
			{
				this.Instructions
			};
		}
	}
}
