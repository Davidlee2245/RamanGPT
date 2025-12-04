using System;
using System.Collections.ObjectModel;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003F7 RID: 1015
	internal sealed class GenericParamTableRecordDataFactory : TableRecordDataFactory
	{
		// Token: 0x06002228 RID: 8744 RVA: 0x0008B7D2 File Offset: 0x000899D2
		public GenericParamTableRecordDataFactory(TablesHeap tablesHeap, MDTable mdTable) : base(tablesHeap, mdTable)
		{
		}

		// Token: 0x06002229 RID: 8745 RVA: 0x0008B7DC File Offset: 0x000899DC
		protected override BufferData CreateData(HexPosition position, ColumnInfo column)
		{
			if (column.Index == 1)
			{
				return new UInt16FlagsData(base.Buffer, position, GenericParamTableRecordDataFactory.attrFlagInfos);
			}
			return base.CreateData(position, column);
		}

		// Token: 0x04000D33 RID: 3379
		private static readonly ReadOnlyCollection<FlagInfo> attrFlagInfos = new ReadOnlyCollection<FlagInfo>(new FlagInfo[]
		{
			FlagInfo.CreateEnumName(3UL, "Variance"),
			new FlagInfo(3UL, 0UL, "NonVariant"),
			new FlagInfo(3UL, 1UL, "Covariant"),
			new FlagInfo(3UL, 2UL, "Contravariant"),
			new FlagInfo(4UL, "ReferenceTypeConstraint"),
			new FlagInfo(8UL, "NotNullableValueTypeConstraint"),
			new FlagInfo(16UL, "DefaultConstructorConstraint")
		});
	}
}
