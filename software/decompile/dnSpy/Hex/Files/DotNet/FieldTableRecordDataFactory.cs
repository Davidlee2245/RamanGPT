using System;
using System.Collections.ObjectModel;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003E6 RID: 998
	internal sealed class FieldTableRecordDataFactory : TableRecordDataFactory
	{
		// Token: 0x060021FA RID: 8698 RVA: 0x0008A2CC File Offset: 0x000884CC
		public FieldTableRecordDataFactory(TablesHeap tablesHeap, MDTable mdTable) : base(tablesHeap, mdTable)
		{
		}

		// Token: 0x060021FB RID: 8699 RVA: 0x0008A2D6 File Offset: 0x000884D6
		protected override BufferData CreateData(HexPosition position, ColumnInfo column)
		{
			if (column.Index == 0)
			{
				return new UInt16FlagsData(base.Buffer, position, FieldTableRecordDataFactory.fieldAttrFlagInfos);
			}
			return base.CreateData(position, column);
		}

		// Token: 0x04000D25 RID: 3365
		private static readonly ReadOnlyCollection<FlagInfo> fieldAttrFlagInfos = new ReadOnlyCollection<FlagInfo>(new FlagInfo[]
		{
			FlagInfo.CreateEnumName(7UL, "FieldAccess"),
			new FlagInfo(7UL, 0UL, "PrivateScope"),
			new FlagInfo(7UL, 1UL, "Private"),
			new FlagInfo(7UL, 2UL, "FamANDAssem"),
			new FlagInfo(7UL, 3UL, "Assembly"),
			new FlagInfo(7UL, 4UL, "Family"),
			new FlagInfo(7UL, 5UL, "FamORAssem"),
			new FlagInfo(7UL, 6UL, "Public"),
			new FlagInfo(16UL, "Static"),
			new FlagInfo(32UL, "InitOnly"),
			new FlagInfo(64UL, "Literal"),
			new FlagInfo(128UL, "NotSerialized"),
			new FlagInfo(256UL, "HasFieldRVA"),
			new FlagInfo(512UL, "SpecialName"),
			new FlagInfo(1024UL, "RTSpecialName"),
			new FlagInfo(4096UL, "HasFieldMarshal"),
			new FlagInfo(8192UL, "PinvokeImpl"),
			new FlagInfo(32768UL, "HasDefault")
		});
	}
}
