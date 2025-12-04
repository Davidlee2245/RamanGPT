using System;
using System.Collections.ObjectModel;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003E5 RID: 997
	internal sealed class TypeDefTableRecordDataFactory : TableRecordDataFactory
	{
		// Token: 0x060021F7 RID: 8695 RVA: 0x00089F1D File Offset: 0x0008811D
		public TypeDefTableRecordDataFactory(TablesHeap tablesHeap, MDTable mdTable) : base(tablesHeap, mdTable)
		{
		}

		// Token: 0x060021F8 RID: 8696 RVA: 0x00089F27 File Offset: 0x00088127
		protected override BufferData CreateData(HexPosition position, ColumnInfo column)
		{
			if (column.Index == 0)
			{
				return new UInt32FlagsData(base.Buffer, position, TypeDefTableRecordDataFactory.typeAttrFlagInfos);
			}
			return base.CreateData(position, column);
		}

		// Token: 0x04000D24 RID: 3364
		internal static readonly ReadOnlyCollection<FlagInfo> typeAttrFlagInfos = new ReadOnlyCollection<FlagInfo>(new FlagInfo[]
		{
			FlagInfo.CreateEnumName(7UL, "Visibility"),
			new FlagInfo(7UL, 0UL, "NotPublic"),
			new FlagInfo(7UL, 1UL, "Public"),
			new FlagInfo(7UL, 2UL, "NestedPublic"),
			new FlagInfo(7UL, 3UL, "NestedPrivate"),
			new FlagInfo(7UL, 4UL, "NestedFamily"),
			new FlagInfo(7UL, 5UL, "NestedAssembly"),
			new FlagInfo(7UL, 6UL, "NestedFamANDAssem"),
			new FlagInfo(7UL, 7UL, "NestedFamORAssem"),
			FlagInfo.CreateEnumName(24UL, "Layout"),
			new FlagInfo(24UL, 0UL, "AutoLayout"),
			new FlagInfo(24UL, 8UL, "SequentialLayout"),
			new FlagInfo(24UL, 16UL, "ExplicitLayout"),
			FlagInfo.CreateEnumName(32UL, "ClassSemantics"),
			new FlagInfo(32UL, 0UL, "Class"),
			new FlagInfo(32UL, 32UL, "Interface"),
			new FlagInfo(128UL, "Abstract"),
			new FlagInfo(256UL, "Sealed"),
			new FlagInfo(1024UL, "SpecialName"),
			new FlagInfo(2048UL, "RTSpecialName"),
			new FlagInfo(4096UL, "Import"),
			new FlagInfo(8192UL, "Serializable"),
			new FlagInfo(16384UL, "WindowsRuntime"),
			new FlagInfo(262144UL, "HasSecurity"),
			new FlagInfo(1048576UL, "BeforeFieldInit"),
			new FlagInfo(2097152UL, "Forwarder"),
			FlagInfo.CreateEnumName(196608UL, "StringFormat"),
			new FlagInfo(196608UL, 0UL, "AnsiClass"),
			new FlagInfo(196608UL, 65536UL, "UnicodeClass"),
			new FlagInfo(196608UL, 131072UL, "AutoClass"),
			new FlagInfo(196608UL, 196608UL, "CustomFormatClass"),
			FlagInfo.CreateEnumName(12582912UL, "CustomFormatClass"),
			new FlagInfo(12582912UL, 0UL, "CustomFormat0"),
			new FlagInfo(12582912UL, 4194304UL, "CustomFormat1"),
			new FlagInfo(12582912UL, 8388608UL, "CustomFormat2"),
			new FlagInfo(12582912UL, 12582912UL, "CustomFormat3")
		});
	}
}
