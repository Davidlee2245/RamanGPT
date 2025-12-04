using System;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003F0 RID: 1008
	internal sealed class ENCLogTableRecordDataFactory : TableRecordDataFactory
	{
		// Token: 0x06002217 RID: 8727 RVA: 0x0008B2F3 File Offset: 0x000894F3
		public ENCLogTableRecordDataFactory(TablesHeap tablesHeap, MDTable mdTable) : base(tablesHeap, mdTable)
		{
		}

		// Token: 0x06002218 RID: 8728 RVA: 0x0008B2FD File Offset: 0x000894FD
		protected override BufferData CreateData(HexPosition position, ColumnInfo column)
		{
			if (column.Index == 0)
			{
				return new TokenData(base.Buffer, position);
			}
			return base.CreateData(position, column);
		}
	}
}
