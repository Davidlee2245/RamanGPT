using System;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;
using dnSpy.Contracts.Hex.Files.PE;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003EF RID: 1007
	internal sealed class FieldRVATableRecordDataFactory : TableRecordDataFactory
	{
		// Token: 0x06002215 RID: 8725 RVA: 0x0008B2CA File Offset: 0x000894CA
		public FieldRVATableRecordDataFactory(TablesHeap tablesHeap, MDTable mdTable) : base(tablesHeap, mdTable)
		{
		}

		// Token: 0x06002216 RID: 8726 RVA: 0x0008B2D4 File Offset: 0x000894D4
		protected override BufferData CreateData(HexPosition position, ColumnInfo column)
		{
			if (column.Index == 0)
			{
				return new RvaData(base.Buffer, position);
			}
			return base.CreateData(position, column);
		}
	}
}
