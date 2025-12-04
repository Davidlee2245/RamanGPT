using System;

namespace MS.Internal.Shaping
{
	// Token: 0x02000198 RID: 408
	internal struct MarkArray
	{
		// Token: 0x060013AE RID: 5038 RVA: 0x000BB54C File Offset: 0x000B9B4C
		public ushort Class(FontTable Table, ushort Index)
		{
			return Table.GetUShort(this.offset + 2 + (int)(Index * 4));
		}

		// Token: 0x060013AF RID: 5039 RVA: 0x000BB560 File Offset: 0x000B9B60
		public AnchorTable MarkAnchor(FontTable Table, ushort Index)
		{
			int @ushort = (int)Table.GetUShort(this.offset + 2 + (int)(Index * 4) + 2);
			if (@ushort == 0)
			{
				return new AnchorTable(Table, 0);
			}
			return new AnchorTable(Table, this.offset + @ushort);
		}

		// Token: 0x060013B0 RID: 5040 RVA: 0x000BB59B File Offset: 0x000B9B9B
		public MarkArray(int Offset)
		{
			this.offset = Offset;
		}

		// Token: 0x04000D70 RID: 3440
		private const int offsetClassArray = 2;

		// Token: 0x04000D71 RID: 3441
		private const int sizeClassRecord = 4;

		// Token: 0x04000D72 RID: 3442
		private const int offsetClassRecordClass = 0;

		// Token: 0x04000D73 RID: 3443
		private const int offsetClassRecordAnchor = 2;

		// Token: 0x04000D74 RID: 3444
		private int offset;
	}
}
