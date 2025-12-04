using System;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003F5 RID: 1013
	internal sealed class ExportedTypeTableRecordDataFactory : TableRecordDataFactory
	{
		// Token: 0x06002223 RID: 8739 RVA: 0x0008B71A File Offset: 0x0008991A
		public ExportedTypeTableRecordDataFactory(TablesHeap tablesHeap, MDTable mdTable) : base(tablesHeap, mdTable)
		{
		}

		// Token: 0x06002224 RID: 8740 RVA: 0x0008B724 File Offset: 0x00089924
		protected override BufferData CreateData(HexPosition position, ColumnInfo column)
		{
			if (column.Index == 0)
			{
				return new UInt32FlagsData(base.Buffer, position, TypeDefTableRecordDataFactory.typeAttrFlagInfos);
			}
			return base.CreateData(position, column);
		}
	}
}
