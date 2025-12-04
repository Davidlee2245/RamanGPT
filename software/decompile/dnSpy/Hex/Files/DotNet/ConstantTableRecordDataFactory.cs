using System;
using System.Collections.ObjectModel;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003E9 RID: 1001
	internal sealed class ConstantTableRecordDataFactory : TableRecordDataFactory
	{
		// Token: 0x06002203 RID: 8707 RVA: 0x0008A98F File Offset: 0x00088B8F
		public ConstantTableRecordDataFactory(TablesHeap tablesHeap, MDTable mdTable) : base(tablesHeap, mdTable)
		{
		}

		// Token: 0x06002204 RID: 8708 RVA: 0x0008A999 File Offset: 0x00088B99
		protected override BufferData CreateData(HexPosition position, ColumnInfo column)
		{
			if (column.Index == 0)
			{
				return new ByteEnumData(base.Buffer, position, ConstantTableRecordDataFactory.typeEnumInfos);
			}
			return base.CreateData(position, column);
		}

		// Token: 0x04000D29 RID: 3369
		private static readonly ReadOnlyCollection<EnumFieldInfo> typeEnumInfos = new ReadOnlyCollection<EnumFieldInfo>(new EnumFieldInfo[]
		{
			new EnumFieldInfo(0UL, "END"),
			new EnumFieldInfo(1UL, "VOID"),
			new EnumFieldInfo(2UL, "BOOLEAN"),
			new EnumFieldInfo(3UL, "CHAR"),
			new EnumFieldInfo(4UL, "I1"),
			new EnumFieldInfo(5UL, "U1"),
			new EnumFieldInfo(6UL, "I2"),
			new EnumFieldInfo(7UL, "U2"),
			new EnumFieldInfo(8UL, "I4"),
			new EnumFieldInfo(9UL, "U4"),
			new EnumFieldInfo(10UL, "I8"),
			new EnumFieldInfo(11UL, "U8"),
			new EnumFieldInfo(12UL, "R4"),
			new EnumFieldInfo(13UL, "R8"),
			new EnumFieldInfo(14UL, "STRING"),
			new EnumFieldInfo(15UL, "PTR"),
			new EnumFieldInfo(16UL, "BYREF"),
			new EnumFieldInfo(17UL, "VALUETYPE"),
			new EnumFieldInfo(18UL, "CLASS"),
			new EnumFieldInfo(19UL, "VAR"),
			new EnumFieldInfo(20UL, "ARRAY"),
			new EnumFieldInfo(21UL, "GENERICINST"),
			new EnumFieldInfo(22UL, "TYPEDBYREF"),
			new EnumFieldInfo(23UL, "VALUEARRAY"),
			new EnumFieldInfo(24UL, "I"),
			new EnumFieldInfo(25UL, "U"),
			new EnumFieldInfo(26UL, "R"),
			new EnumFieldInfo(27UL, "FNPTR"),
			new EnumFieldInfo(28UL, "OBJECT"),
			new EnumFieldInfo(29UL, "SZARRAY"),
			new EnumFieldInfo(30UL, "MVAR"),
			new EnumFieldInfo(31UL, "CMOD_REQD"),
			new EnumFieldInfo(32UL, "CMOD_OPT"),
			new EnumFieldInfo(33UL, "INTERNAL"),
			new EnumFieldInfo(63UL, "MODULE"),
			new EnumFieldInfo(64UL, "MODIFIER"),
			new EnumFieldInfo(65UL, "SENTINEL"),
			new EnumFieldInfo(69UL, "PINNED")
		});
	}
}
