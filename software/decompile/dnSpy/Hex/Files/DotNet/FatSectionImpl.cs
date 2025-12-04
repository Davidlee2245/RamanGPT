using System;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003DC RID: 988
	internal sealed class FatSectionImpl : FatSection
	{
		// Token: 0x17000A3B RID: 2619
		// (get) Token: 0x060021BF RID: 8639 RVA: 0x00088CDE File Offset: 0x00086EDE
		public override StructField<ByteFlagsData> Kind { get; }

		// Token: 0x17000A3C RID: 2620
		// (get) Token: 0x060021C0 RID: 8640 RVA: 0x00088CE6 File Offset: 0x00086EE6
		public override StructField<UInt24Data> DataSize { get; }

		// Token: 0x17000A3D RID: 2621
		// (get) Token: 0x060021C1 RID: 8641 RVA: 0x00088CEE File Offset: 0x00086EEE
		protected override BufferField[] Fields { get; }

		// Token: 0x060021C2 RID: 8642 RVA: 0x00088CF8 File Offset: 0x00086EF8
		public FatSectionImpl(HexBuffer buffer, HexPosition pos) : base(new HexBufferSpan(buffer, new HexSpan(pos, 4UL)))
		{
			this.Kind = new StructField<ByteFlagsData>("Kind", new ByteFlagsData(buffer, pos, SmallSectionImpl.methodSectionKindFlagInfos));
			this.DataSize = new StructField<UInt24Data>("DataSize", new UInt24Data(buffer, pos + 1));
			this.Fields = new BufferField[]
			{
				this.Kind,
				this.DataSize
			};
		}
	}
}
