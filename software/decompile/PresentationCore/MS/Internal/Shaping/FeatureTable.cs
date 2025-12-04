using System;

namespace MS.Internal.Shaping
{
	// Token: 0x02000188 RID: 392
	internal struct FeatureTable
	{
		// Token: 0x0600136E RID: 4974 RVA: 0x000BA483 File Offset: 0x000B8A83
		public ushort LookupCount(FontTable Table)
		{
			return Table.GetUShort(this.offset + 2);
		}

		// Token: 0x0600136F RID: 4975 RVA: 0x000BA493 File Offset: 0x000B8A93
		public ushort LookupIndex(FontTable Table, ushort Index)
		{
			return Table.GetUShort(this.offset + 4 + (int)(Index * 2));
		}

		// Token: 0x06001370 RID: 4976 RVA: 0x000BA4A7 File Offset: 0x000B8AA7
		public FeatureTable(int Offset)
		{
			this.offset = Offset;
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06001371 RID: 4977 RVA: 0x000BA4B0 File Offset: 0x000B8AB0
		public bool IsNull
		{
			get
			{
				return this.offset == int.MaxValue;
			}
		}

		// Token: 0x04000D23 RID: 3363
		private const int offsetLookupCount = 2;

		// Token: 0x04000D24 RID: 3364
		private const int offsetLookupIndexArray = 4;

		// Token: 0x04000D25 RID: 3365
		private const int sizeLookupIndex = 2;

		// Token: 0x04000D26 RID: 3366
		private int offset;
	}
}
