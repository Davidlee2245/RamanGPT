using System;
using System.Collections.ObjectModel;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003F8 RID: 1016
	internal sealed class LocalVariableTableRecordDataFactory : TableRecordDataFactory
	{
		// Token: 0x0600222B RID: 8747 RVA: 0x0008B8AD File Offset: 0x00089AAD
		public LocalVariableTableRecordDataFactory(TablesHeap tablesHeap, MDTable mdTable) : base(tablesHeap, mdTable)
		{
		}

		// Token: 0x0600222C RID: 8748 RVA: 0x0008B8B7 File Offset: 0x00089AB7
		protected override BufferData CreateData(HexPosition position, ColumnInfo column)
		{
			if (column.Index == 0)
			{
				return new UInt16FlagsData(base.Buffer, position, LocalVariableTableRecordDataFactory.attrFlagInfos);
			}
			return base.CreateData(position, column);
		}

		// Token: 0x04000D34 RID: 3380
		private static readonly ReadOnlyCollection<FlagInfo> attrFlagInfos = new ReadOnlyCollection<FlagInfo>(new FlagInfo[]
		{
			new FlagInfo(1UL, "DebuggerHidden")
		});
	}
}
