using System;
using System.Collections.ObjectModel;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003FB RID: 1019
	internal sealed class TinyMethodBodyImpl : TinyMethodBody
	{
		// Token: 0x17000A67 RID: 2663
		// (get) Token: 0x0600224D RID: 8781 RVA: 0x0008C9C8 File Offset: 0x0008ABC8
		public override StructField<ByteFlagsData> Flags_CodeSize { get; }

		// Token: 0x17000A68 RID: 2664
		// (get) Token: 0x0600224E RID: 8782 RVA: 0x0008C9D0 File Offset: 0x0008ABD0
		public override StructField<VirtualArrayData<ByteData>> Instructions { get; }

		// Token: 0x17000A69 RID: 2665
		// (get) Token: 0x0600224F RID: 8783 RVA: 0x0008C9D8 File Offset: 0x0008ABD8
		protected override BufferField[] Fields { get; }

		// Token: 0x06002250 RID: 8784 RVA: 0x0008C9E0 File Offset: 0x0008ABE0
		public TinyMethodBodyImpl(DotNetMethodProvider methodProvider, HexBufferSpan span, ReadOnlyCollection<uint> tokens) : base(methodProvider, span, tokens)
		{
			HexBuffer buffer = span.Buffer;
			HexPosition pos = span.Start.Position;
			this.Flags_CodeSize = new StructField<ByteFlagsData>("Flags_CodeSize", new ByteFlagsData(buffer, pos, TinyMethodBodyImpl.flagsCodeSizeFlagInfos));
			this.Instructions = new StructField<VirtualArrayData<ByteData>>("Instructions", ArrayData.CreateVirtualByteArray(HexBufferSpan.FromBounds(span.Start + 1, span.End), "Instructions"));
			this.Fields = new BufferField[]
			{
				this.Flags_CodeSize,
				this.Instructions
			};
		}

		// Token: 0x04000D51 RID: 3409
		internal const string InstructionsFieldName = "Instructions";

		// Token: 0x04000D55 RID: 3413
		private static readonly ReadOnlyCollection<FlagInfo> flagsCodeSizeFlagInfos = new ReadOnlyCollection<FlagInfo>(new FlagInfo[]
		{
			FlagInfo.CreateEnumName(3UL, "Format"),
			new FlagInfo(3UL, 2UL, "TinyFormat")
		});
	}
}
