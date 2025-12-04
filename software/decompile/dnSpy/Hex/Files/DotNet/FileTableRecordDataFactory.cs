using System;
using System.Collections.ObjectModel;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003F4 RID: 1012
	internal sealed class FileTableRecordDataFactory : TableRecordDataFactory
	{
		// Token: 0x06002220 RID: 8736 RVA: 0x0008B690 File Offset: 0x00089890
		public FileTableRecordDataFactory(TablesHeap tablesHeap, MDTable mdTable) : base(tablesHeap, mdTable)
		{
		}

		// Token: 0x06002221 RID: 8737 RVA: 0x0008B69A File Offset: 0x0008989A
		protected override BufferData CreateData(HexPosition position, ColumnInfo column)
		{
			if (column.Index == 0)
			{
				return new UInt32FlagsData(base.Buffer, position, FileTableRecordDataFactory.attrFlagInfos);
			}
			return base.CreateData(position, column);
		}

		// Token: 0x04000D31 RID: 3377
		private static readonly ReadOnlyCollection<FlagInfo> attrFlagInfos = new ReadOnlyCollection<FlagInfo>(new FlagInfo[]
		{
			FlagInfo.CreateEnumName(1UL, "ContainsNoMetaData"),
			new FlagInfo(1UL, 0UL, "ContainsMetaData"),
			new FlagInfo(1UL, 1UL, "ContainsNoMetaData")
		});
	}
}
