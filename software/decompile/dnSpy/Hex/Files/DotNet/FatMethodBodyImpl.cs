using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003D3 RID: 979
	internal sealed class FatMethodBodyImpl : FatMethodBody
	{
		// Token: 0x17000A24 RID: 2596
		// (get) Token: 0x06002192 RID: 8594 RVA: 0x000882CD File Offset: 0x000864CD
		public override StructField<UInt16FlagsData> Flags_Size { get; }

		// Token: 0x17000A25 RID: 2597
		// (get) Token: 0x06002193 RID: 8595 RVA: 0x000882D5 File Offset: 0x000864D5
		public override StructField<UInt16Data> MaxStack { get; }

		// Token: 0x17000A26 RID: 2598
		// (get) Token: 0x06002194 RID: 8596 RVA: 0x000882DD File Offset: 0x000864DD
		public override StructField<UInt32Data> CodeSize { get; }

		// Token: 0x17000A27 RID: 2599
		// (get) Token: 0x06002195 RID: 8597 RVA: 0x000882E5 File Offset: 0x000864E5
		public override StructField<TokenData> LocalVarSigTok { get; }

		// Token: 0x17000A28 RID: 2600
		// (get) Token: 0x06002196 RID: 8598 RVA: 0x000882ED File Offset: 0x000864ED
		public override StructField<VirtualArrayData<ByteData>> Instructions { get; }

		// Token: 0x17000A29 RID: 2601
		// (get) Token: 0x06002197 RID: 8599 RVA: 0x000882F5 File Offset: 0x000864F5
		public override StructField<VirtualArrayData<ByteData>> Padding { get; }

		// Token: 0x17000A2A RID: 2602
		// (get) Token: 0x06002198 RID: 8600 RVA: 0x000882FD File Offset: 0x000864FD
		public override StructField<ExceptionHandlerTable> EHTable { get; }

		// Token: 0x17000A2B RID: 2603
		// (get) Token: 0x06002199 RID: 8601 RVA: 0x00088305 File Offset: 0x00086505
		protected override BufferField[] Fields { get; }

		// Token: 0x0600219A RID: 8602 RVA: 0x00088310 File Offset: 0x00086510
		public FatMethodBodyImpl(DotNetMethodProvider methodProvider, HexBufferSpan span, ReadOnlyCollection<uint> tokens, HexSpan instructionsSpan, HexSpan ehSpan, bool fatEH) : base(methodProvider, span, tokens)
		{
			HexBuffer buffer = span.Buffer;
			HexPosition pos = span.Start.Position;
			this.Flags_Size = new StructField<UInt16FlagsData>("Flags", new UInt16FlagsData(buffer, pos, FatMethodBodyImpl.fatHeaderFlagsFlagInfos));
			this.MaxStack = new StructField<UInt16Data>("MaxStack", new UInt16Data(buffer, pos + 2));
			this.CodeSize = new StructField<UInt32Data>("CodeSize", new UInt32Data(buffer, pos + 4));
			this.LocalVarSigTok = new StructField<TokenData>("LocalVarSigTok", new TokenData(buffer, pos + 8));
			this.Instructions = new StructField<VirtualArrayData<ByteData>>("Instructions", ArrayData.CreateVirtualByteArray(new HexBufferSpan(span.Buffer, instructionsSpan), "Instructions"));
			if (!ehSpan.IsEmpty)
			{
				ExceptionHandlerTable ehTable;
				if (fatEH)
				{
					ehTable = new FatExceptionHandlerTableImpl(new HexBufferSpan(buffer, ehSpan));
				}
				else
				{
					ehTable = new SmallExceptionHandlerTableImpl(new HexBufferSpan(buffer, ehSpan));
				}
				this.EHTable = new StructField<ExceptionHandlerTable>("EHTable", ehTable);
				HexBufferSpan paddingSpan = HexBufferSpan.FromBounds(this.Instructions.Data.Span.End, this.EHTable.Data.Span.Start);
				this.Padding = new StructField<VirtualArrayData<ByteData>>("Padding", ArrayData.CreateVirtualByteArray(paddingSpan, null));
			}
			List<BufferField> fields = new List<BufferField>(7)
			{
				this.Flags_Size,
				this.MaxStack,
				this.CodeSize,
				this.LocalVarSigTok,
				this.Instructions
			};
			if (this.Padding != null)
			{
				fields.Add(this.Padding);
			}
			if (this.EHTable != null)
			{
				fields.Add(this.EHTable);
			}
			this.Fields = fields.ToArray();
		}

		// Token: 0x04000CED RID: 3309
		private static readonly ReadOnlyCollection<FlagInfo> fatHeaderFlagsFlagInfos = new ReadOnlyCollection<FlagInfo>(new FlagInfo[]
		{
			FlagInfo.CreateEnumName(7UL, "Format"),
			new FlagInfo(7UL, 0UL, "SmallFormat"),
			new FlagInfo(7UL, 2UL, "TinyFormat"),
			new FlagInfo(7UL, 3UL, "FatFormat"),
			new FlagInfo(7UL, 6UL, "TinyFormat1"),
			new FlagInfo(8UL, "MoreSects"),
			new FlagInfo(16UL, "InitLocals"),
			new FlagInfo(64UL, "CompressedIL"),
			FlagInfo.CreateEnumName(61440UL, "Size"),
			new FlagInfo(61440UL, 12288UL, "Size0C")
		});
	}
}
