using System;
using System.Collections.ObjectModel;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003EC RID: 1004
	internal sealed class PropertyTableRecordDataFactory : TableRecordDataFactory
	{
		// Token: 0x0600220C RID: 8716 RVA: 0x0008AF27 File Offset: 0x00089127
		public PropertyTableRecordDataFactory(TablesHeap tablesHeap, MDTable mdTable) : base(tablesHeap, mdTable)
		{
		}

		// Token: 0x0600220D RID: 8717 RVA: 0x0008AF31 File Offset: 0x00089131
		protected override BufferData CreateData(HexPosition position, ColumnInfo column)
		{
			if (column.Index == 0)
			{
				return new UInt16FlagsData(base.Buffer, position, PropertyTableRecordDataFactory.propertyFlagInfos);
			}
			return base.CreateData(position, column);
		}

		// Token: 0x04000D2C RID: 3372
		private static readonly ReadOnlyCollection<FlagInfo> propertyFlagInfos = new ReadOnlyCollection<FlagInfo>(new FlagInfo[]
		{
			new FlagInfo(512UL, "SpecialName"),
			new FlagInfo(1024UL, "RTSpecialName"),
			new FlagInfo(4096UL, "HasDefault")
		});
	}
}
