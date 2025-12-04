using System;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003F1 RID: 1009
	internal sealed class ENCMapTableRecordDataFactory : TableRecordDataFactory
	{
		// Token: 0x06002219 RID: 8729 RVA: 0x0008B31C File Offset: 0x0008951C
		public ENCMapTableRecordDataFactory(TablesHeap tablesHeap, MDTable mdTable) : base(tablesHeap, mdTable)
		{
		}

		// Token: 0x0600221A RID: 8730 RVA: 0x0008B326 File Offset: 0x00089526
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
