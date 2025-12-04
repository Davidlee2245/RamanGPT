using System;
using System.Collections.ObjectModel;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003F6 RID: 1014
	internal sealed class ManifestResourceTableRecordDataFactory : TableRecordDataFactory
	{
		// Token: 0x06002225 RID: 8741 RVA: 0x0008B748 File Offset: 0x00089948
		public ManifestResourceTableRecordDataFactory(TablesHeap tablesHeap, MDTable mdTable) : base(tablesHeap, mdTable)
		{
		}

		// Token: 0x06002226 RID: 8742 RVA: 0x0008B752 File Offset: 0x00089952
		protected override BufferData CreateData(HexPosition position, ColumnInfo column)
		{
			if (column.Index == 1)
			{
				return new UInt32FlagsData(base.Buffer, position, ManifestResourceTableRecordDataFactory.attrFlagInfos);
			}
			return base.CreateData(position, column);
		}

		// Token: 0x04000D32 RID: 3378
		private static readonly ReadOnlyCollection<FlagInfo> attrFlagInfos = new ReadOnlyCollection<FlagInfo>(new FlagInfo[]
		{
			FlagInfo.CreateEnumName(7UL, "Visibility"),
			new FlagInfo(7UL, 1UL, "Public"),
			new FlagInfo(7UL, 2UL, "Private")
		});
	}
}
