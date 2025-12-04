using System;
using System.Collections.ObjectModel;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003ED RID: 1005
	internal sealed class MethodSemanticsTableRecordDataFactory : TableRecordDataFactory
	{
		// Token: 0x0600220F RID: 8719 RVA: 0x0008AFBA File Offset: 0x000891BA
		public MethodSemanticsTableRecordDataFactory(TablesHeap tablesHeap, MDTable mdTable) : base(tablesHeap, mdTable)
		{
		}

		// Token: 0x06002210 RID: 8720 RVA: 0x0008AFC4 File Offset: 0x000891C4
		protected override BufferData CreateData(HexPosition position, ColumnInfo column)
		{
			if (column.Index == 0)
			{
				return new UInt16FlagsData(base.Buffer, position, MethodSemanticsTableRecordDataFactory.methodSemanticsFlagInfos);
			}
			return base.CreateData(position, column);
		}

		// Token: 0x04000D2D RID: 3373
		private static readonly ReadOnlyCollection<FlagInfo> methodSemanticsFlagInfos = new ReadOnlyCollection<FlagInfo>(new FlagInfo[]
		{
			new FlagInfo(1UL, "Setter"),
			new FlagInfo(2UL, "Getter"),
			new FlagInfo(4UL, "Other"),
			new FlagInfo(8UL, "AddOn"),
			new FlagInfo(16UL, "RemoveOn"),
			new FlagInfo(32UL, "Fire")
		});
	}
}
