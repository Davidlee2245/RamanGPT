using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003F9 RID: 1017
	internal sealed class TablesHeaderDataImpl : TablesHeaderData
	{
		// Token: 0x17000A52 RID: 2642
		// (get) Token: 0x0600222E RID: 8750 RVA: 0x0008B900 File Offset: 0x00089B00
		public override StructField<UInt32Data> Reserved { get; }

		// Token: 0x17000A53 RID: 2643
		// (get) Token: 0x0600222F RID: 8751 RVA: 0x0008B908 File Offset: 0x00089B08
		public override StructField<ByteData> MajorVersion { get; }

		// Token: 0x17000A54 RID: 2644
		// (get) Token: 0x06002230 RID: 8752 RVA: 0x0008B910 File Offset: 0x00089B10
		public override StructField<ByteData> MinorVersion { get; }

		// Token: 0x17000A55 RID: 2645
		// (get) Token: 0x06002231 RID: 8753 RVA: 0x0008B918 File Offset: 0x00089B18
		public override StructField<ByteFlagsData> Flags { get; }

		// Token: 0x17000A56 RID: 2646
		// (get) Token: 0x06002232 RID: 8754 RVA: 0x0008B920 File Offset: 0x00089B20
		public override StructField<ByteData> Log2Rid { get; }

		// Token: 0x17000A57 RID: 2647
		// (get) Token: 0x06002233 RID: 8755 RVA: 0x0008B928 File Offset: 0x00089B28
		public override StructField<UInt64FlagsData> ValidMask { get; }

		// Token: 0x17000A58 RID: 2648
		// (get) Token: 0x06002234 RID: 8756 RVA: 0x0008B930 File Offset: 0x00089B30
		public override StructField<UInt64FlagsData> SortedMask { get; }

		// Token: 0x17000A59 RID: 2649
		// (get) Token: 0x06002235 RID: 8757 RVA: 0x0008B938 File Offset: 0x00089B38
		public override StructField<UInt32Data> ExtraData { get; }

		// Token: 0x17000A5A RID: 2650
		// (get) Token: 0x06002236 RID: 8758 RVA: 0x0008B940 File Offset: 0x00089B40
		public override StructField<ArrayData<UInt32Data>> Rows { get; }

		// Token: 0x17000A5B RID: 2651
		// (get) Token: 0x06002237 RID: 8759 RVA: 0x0008B948 File Offset: 0x00089B48
		protected override BufferField[] Fields { get; }

		// Token: 0x06002238 RID: 8760 RVA: 0x0008B950 File Offset: 0x00089B50
		public TablesHeaderDataImpl(HexBufferSpan span, bool hasExtraData, int rowsFieldCount) : base(span)
		{
			HexBuffer buffer = span.Buffer;
			HexPosition pos = span.Start.Position;
			this.Reserved = new StructField<UInt32Data>("m_ulReserved", new UInt32Data(buffer, pos));
			this.MajorVersion = new StructField<ByteData>("m_major", new ByteData(buffer, pos + 4));
			this.MinorVersion = new StructField<ByteData>("m_minor", new ByteData(buffer, pos + 5));
			this.Flags = new StructField<ByteFlagsData>("m_heaps", new ByteFlagsData(buffer, pos + 6, TablesHeaderDataImpl.heapsFlagInfos));
			this.Log2Rid = new StructField<ByteData>("m_rid", new ByteData(buffer, pos + 7));
			this.ValidMask = new StructField<UInt64FlagsData>("m_maskvalid", new UInt64FlagsData(buffer, pos + 8, TablesHeaderDataImpl.tableFlagInfos));
			this.SortedMask = new StructField<UInt64FlagsData>("m_sorted", new UInt64FlagsData(buffer, pos + 16, TablesHeaderDataImpl.tableFlagInfos));
			pos += 24;
			this.Rows = new StructField<ArrayData<UInt32Data>>("m_rows", ArrayData.CreateUInt32Array(buffer, pos, rowsFieldCount, null));
			if (hasExtraData)
			{
				this.ExtraData = new StructField<UInt32Data>("m_ulExtra", new UInt32Data(buffer, pos));
				pos += 4;
			}
			List<BufferField> fields = new List<BufferField>(9)
			{
				this.Reserved,
				this.MajorVersion,
				this.MinorVersion,
				this.Flags,
				this.Log2Rid,
				this.ValidMask,
				this.SortedMask
			};
			fields.Add(this.Rows);
			if (hasExtraData)
			{
				fields.Add(this.ExtraData);
			}
			this.Fields = fields.ToArray();
		}

		// Token: 0x04000D3F RID: 3391
		private static readonly ReadOnlyCollection<FlagInfo> heapsFlagInfos = new ReadOnlyCollection<FlagInfo>(new FlagInfo[]
		{
			new FlagInfo(1UL, "HEAP_STRING_4"),
			new FlagInfo(2UL, "HEAP_GUID_4"),
			new FlagInfo(4UL, "HEAP_BLOB_4"),
			new FlagInfo(8UL, "PADDING_BIT"),
			new FlagInfo(16UL, "RESERVED"),
			new FlagInfo(32UL, "DELTA_ONLY"),
			new FlagInfo(64UL, "EXTRA_DATA"),
			new FlagInfo(128UL, "HAS_DELETE")
		});

		// Token: 0x04000D40 RID: 3392
		internal static readonly ReadOnlyCollection<FlagInfo> tableFlagInfos = new ReadOnlyCollection<FlagInfo>(new FlagInfo[]
		{
			new FlagInfo(1UL, "Module"),
			new FlagInfo(2UL, "TypeRef"),
			new FlagInfo(4UL, "TypeDef"),
			new FlagInfo(8UL, "FieldPtr"),
			new FlagInfo(16UL, "Field"),
			new FlagInfo(32UL, "MethodPtr"),
			new FlagInfo(64UL, "Method"),
			new FlagInfo(128UL, "ParamPtr"),
			new FlagInfo(256UL, "Param"),
			new FlagInfo(512UL, "InterfaceImpl"),
			new FlagInfo(1024UL, "MemberRef"),
			new FlagInfo(2048UL, "Constant"),
			new FlagInfo(4096UL, "CustomAttribute"),
			new FlagInfo(8192UL, "FieldMarshal"),
			new FlagInfo(16384UL, "DeclSecurity"),
			new FlagInfo(32768UL, "ClassLayout"),
			new FlagInfo(65536UL, "FieldLayout"),
			new FlagInfo(131072UL, "StandAloneSig"),
			new FlagInfo(262144UL, "EventMap"),
			new FlagInfo(524288UL, "EventPtr"),
			new FlagInfo(1048576UL, "Event"),
			new FlagInfo(2097152UL, "PropertyMap"),
			new FlagInfo(4194304UL, "PropertyPtr"),
			new FlagInfo(8388608UL, "Property"),
			new FlagInfo(16777216UL, "MethodSemantics"),
			new FlagInfo(33554432UL, "MethodImpl"),
			new FlagInfo(67108864UL, "ModuleRef"),
			new FlagInfo(134217728UL, "TypeSpec"),
			new FlagInfo(268435456UL, "ImplMap"),
			new FlagInfo(536870912UL, "FieldRVA"),
			new FlagInfo(1073741824UL, "ENCLog"),
			new FlagInfo((ulong)int.MinValue, "ENCMap"),
			new FlagInfo(4294967296UL, "Assembly"),
			new FlagInfo(8589934592UL, "AssemblyProcessor"),
			new FlagInfo(17179869184UL, "AssemblyOS"),
			new FlagInfo(34359738368UL, "AssemblyRef"),
			new FlagInfo(68719476736UL, "AssemblyRefProcessor"),
			new FlagInfo(137438953472UL, "AssemblyRefOS"),
			new FlagInfo(274877906944UL, "File"),
			new FlagInfo(549755813888UL, "ExportedType"),
			new FlagInfo(1099511627776UL, "ManifestResource"),
			new FlagInfo(2199023255552UL, "NestedClass"),
			new FlagInfo(4398046511104UL, "GenericParam"),
			new FlagInfo(8796093022208UL, "MethodSpec"),
			new FlagInfo(17592186044416UL, "GenericParamConstraint"),
			new FlagInfo(35184372088832UL, "Reserved2D"),
			new FlagInfo(70368744177664UL, "Reserved2E"),
			new FlagInfo(140737488355328UL, "Reserved2F"),
			new FlagInfo(281474976710656UL, "Document"),
			new FlagInfo(562949953421312UL, "MethodDebugInformation"),
			new FlagInfo(1125899906842624UL, "LocalScope"),
			new FlagInfo(2251799813685248UL, "LocalVariable"),
			new FlagInfo(4503599627370496UL, "LocalConstant"),
			new FlagInfo(9007199254740992UL, "ImportScope"),
			new FlagInfo(18014398509481984UL, "StateMachineMethod"),
			new FlagInfo(36028797018963968UL, "CustomDebugInformation"),
			new FlagInfo(72057594037927936UL, "Reserved38"),
			new FlagInfo(144115188075855872UL, "Reserved39"),
			new FlagInfo(288230376151711744UL, "Reserved3A"),
			new FlagInfo(576460752303423488UL, "Reserved3B"),
			new FlagInfo(1152921504606846976UL, "Reserved3C"),
			new FlagInfo(2305843009213693952UL, "Reserved3D"),
			new FlagInfo(4611686018427387904UL, "Reserved3E"),
			new FlagInfo(9223372036854775808UL, "Reserved3F")
		});
	}
}
