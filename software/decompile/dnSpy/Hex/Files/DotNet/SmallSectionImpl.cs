using System;
using System.Collections.ObjectModel;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003DB RID: 987
	internal sealed class SmallSectionImpl : SmallSection
	{
		// Token: 0x17000A38 RID: 2616
		// (get) Token: 0x060021BA RID: 8634 RVA: 0x00088BA7 File Offset: 0x00086DA7
		public override StructField<ByteFlagsData> Kind { get; }

		// Token: 0x17000A39 RID: 2617
		// (get) Token: 0x060021BB RID: 8635 RVA: 0x00088BAF File Offset: 0x00086DAF
		public override StructField<ByteData> DataSize { get; }

		// Token: 0x17000A3A RID: 2618
		// (get) Token: 0x060021BC RID: 8636 RVA: 0x00088BB7 File Offset: 0x00086DB7
		protected override BufferField[] Fields { get; }

		// Token: 0x060021BD RID: 8637 RVA: 0x00088BC0 File Offset: 0x00086DC0
		public SmallSectionImpl(HexBuffer buffer, HexPosition pos) : base(new HexBufferSpan(buffer, new HexSpan(pos, 2UL)))
		{
			this.Kind = new StructField<ByteFlagsData>("Kind", new ByteFlagsData(buffer, pos, SmallSectionImpl.methodSectionKindFlagInfos));
			this.DataSize = new StructField<ByteData>("DataSize", new ByteData(buffer, pos + 1));
			this.Fields = new BufferField[]
			{
				this.Kind,
				this.DataSize
			};
		}

		// Token: 0x04000D08 RID: 3336
		internal static readonly ReadOnlyCollection<FlagInfo> methodSectionKindFlagInfos = new ReadOnlyCollection<FlagInfo>(new FlagInfo[]
		{
			FlagInfo.CreateEnumName(63UL, "Kind"),
			new FlagInfo(63UL, 0UL, "Reserved"),
			new FlagInfo(63UL, 1UL, "EHTable"),
			new FlagInfo(63UL, 2UL, "OptILTable"),
			new FlagInfo(64UL, "FatFormat"),
			new FlagInfo(128UL, "MoreSects")
		});
	}
}
