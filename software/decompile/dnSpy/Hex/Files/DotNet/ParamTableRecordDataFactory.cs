using System;
using System.Collections.ObjectModel;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003E8 RID: 1000
	internal sealed class ParamTableRecordDataFactory : TableRecordDataFactory
	{
		// Token: 0x06002200 RID: 8704 RVA: 0x0008A8B5 File Offset: 0x00088AB5
		public ParamTableRecordDataFactory(TablesHeap tablesHeap, MDTable mdTable) : base(tablesHeap, mdTable)
		{
		}

		// Token: 0x06002201 RID: 8705 RVA: 0x0008A8BF File Offset: 0x00088ABF
		protected override BufferData CreateData(HexPosition position, ColumnInfo column)
		{
			if (column.Index == 0)
			{
				return new UInt16FlagsData(base.Buffer, position, ParamTableRecordDataFactory.paramAttrFlagInfos);
			}
			return base.CreateData(position, column);
		}

		// Token: 0x04000D28 RID: 3368
		private static readonly ReadOnlyCollection<FlagInfo> paramAttrFlagInfos = new ReadOnlyCollection<FlagInfo>(new FlagInfo[]
		{
			new FlagInfo(1UL, "In"),
			new FlagInfo(2UL, "Out"),
			new FlagInfo(4UL, "Lcid"),
			new FlagInfo(8UL, "Retval"),
			new FlagInfo(16UL, "Optional"),
			new FlagInfo(4096UL, "HasDefault"),
			new FlagInfo(8192UL, "HasFieldMarshal")
		});
	}
}
