using System;

namespace MS.Internal.Shaping
{
	// Token: 0x0200017A RID: 378
	internal struct FeatureList
	{
		// Token: 0x060012F2 RID: 4850 RVA: 0x000B823C File Offset: 0x000B683C
		public ushort FeatureCount(FontTable Table)
		{
			return Table.GetUShort(this.offset);
		}

		// Token: 0x060012F3 RID: 4851 RVA: 0x000B824A File Offset: 0x000B684A
		public uint FeatureTag(FontTable Table, ushort Index)
		{
			return Table.GetUInt(this.offset + 2 + (int)(Index * 6));
		}

		// Token: 0x060012F4 RID: 4852 RVA: 0x000B825E File Offset: 0x000B685E
		public FeatureTable FeatureTable(FontTable Table, ushort Index)
		{
			return new FeatureTable(this.offset + (int)Table.GetUShort(this.offset + 2 + (int)(Index * 6) + 4));
		}

		// Token: 0x060012F5 RID: 4853 RVA: 0x000B8280 File Offset: 0x000B6880
		public FeatureList(int Offset)
		{
			this.offset = Offset;
		}

		// Token: 0x04000CC8 RID: 3272
		private const int offsetFeatureCount = 0;

		// Token: 0x04000CC9 RID: 3273
		private const int offsetFeatureRecordArray = 2;

		// Token: 0x04000CCA RID: 3274
		private const int sizeFeatureRecord = 6;

		// Token: 0x04000CCB RID: 3275
		private const int offsetFeatureRecordTag = 0;

		// Token: 0x04000CCC RID: 3276
		private const int offsetFeatureRecordOffset = 4;

		// Token: 0x04000CCD RID: 3277
		private int offset;
	}
}
