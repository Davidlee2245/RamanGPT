using System;
using System.Collections.ObjectModel;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003EB RID: 1003
	internal sealed class EventTableRecordDataFactory : TableRecordDataFactory
	{
		// Token: 0x06002209 RID: 8713 RVA: 0x0008AEB9 File Offset: 0x000890B9
		public EventTableRecordDataFactory(TablesHeap tablesHeap, MDTable mdTable) : base(tablesHeap, mdTable)
		{
		}

		// Token: 0x0600220A RID: 8714 RVA: 0x0008AEC3 File Offset: 0x000890C3
		protected override BufferData CreateData(HexPosition position, ColumnInfo column)
		{
			if (column.Index == 0)
			{
				return new UInt16FlagsData(base.Buffer, position, EventTableRecordDataFactory.eventFlagInfos);
			}
			return base.CreateData(position, column);
		}

		// Token: 0x04000D2B RID: 3371
		private static readonly ReadOnlyCollection<FlagInfo> eventFlagInfos = new ReadOnlyCollection<FlagInfo>(new FlagInfo[]
		{
			new FlagInfo(512UL, "SpecialName"),
			new FlagInfo(1024UL, "RTSpecialName")
		});
	}
}
