using System;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003F3 RID: 1011
	internal sealed class AssemblyRefTableRecordDataFactory : TableRecordDataFactory
	{
		// Token: 0x0600221E RID: 8734 RVA: 0x0008B661 File Offset: 0x00089861
		public AssemblyRefTableRecordDataFactory(TablesHeap tablesHeap, MDTable mdTable) : base(tablesHeap, mdTable)
		{
		}

		// Token: 0x0600221F RID: 8735 RVA: 0x0008B66B File Offset: 0x0008986B
		protected override BufferData CreateData(HexPosition position, ColumnInfo column)
		{
			if (column.Index == 4)
			{
				return new UInt32FlagsData(base.Buffer, position, AssemblyTableRecordDataFactory.attrFlagInfos);
			}
			return base.CreateData(position, column);
		}
	}
}
