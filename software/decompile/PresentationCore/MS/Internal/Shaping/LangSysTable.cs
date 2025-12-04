using System;

namespace MS.Internal.Shaping
{
	// Token: 0x02000179 RID: 377
	internal struct LangSysTable
	{
		// Token: 0x060012EC RID: 4844 RVA: 0x000B817C File Offset: 0x000B677C
		public FeatureTable FindFeature(FontTable Table, FeatureList Features, uint FeatureTag)
		{
			ushort num = this.FeatureCount(Table);
			for (ushort num2 = 0; num2 < num; num2 += 1)
			{
				ushort featureIndex = this.GetFeatureIndex(Table, num2);
				if (Features.FeatureTag(Table, featureIndex) == FeatureTag)
				{
					return Features.FeatureTable(Table, featureIndex);
				}
			}
			return new FeatureTable(int.MaxValue);
		}

		// Token: 0x060012ED RID: 4845 RVA: 0x000B81C8 File Offset: 0x000B67C8
		public FeatureTable RequiredFeature(FontTable Table, FeatureList Features)
		{
			ushort @ushort = Table.GetUShort(this.offset + 2);
			if (@ushort != 65535)
			{
				return Features.FeatureTable(Table, @ushort);
			}
			return new FeatureTable(int.MaxValue);
		}

		// Token: 0x060012EE RID: 4846 RVA: 0x000B8200 File Offset: 0x000B6800
		public ushort FeatureCount(FontTable Table)
		{
			return Table.GetUShort(this.offset + 4);
		}

		// Token: 0x060012EF RID: 4847 RVA: 0x000B8210 File Offset: 0x000B6810
		public ushort GetFeatureIndex(FontTable Table, ushort Index)
		{
			return Table.GetUShort(this.offset + 6 + (int)(Index * 2));
		}

		// Token: 0x060012F0 RID: 4848 RVA: 0x000B8224 File Offset: 0x000B6824
		public LangSysTable(int Offset)
		{
			this.offset = Offset;
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x060012F1 RID: 4849 RVA: 0x000B822D File Offset: 0x000B682D
		public bool IsNull
		{
			get
			{
				return this.offset == int.MaxValue;
			}
		}

		// Token: 0x04000CC3 RID: 3267
		private const int offsetRequiredFeature = 2;

		// Token: 0x04000CC4 RID: 3268
		private const int offsetFeatureCount = 4;

		// Token: 0x04000CC5 RID: 3269
		private const int offsetFeatureIndexArray = 6;

		// Token: 0x04000CC6 RID: 3270
		private const int sizeFeatureIndex = 2;

		// Token: 0x04000CC7 RID: 3271
		private int offset;
	}
}
