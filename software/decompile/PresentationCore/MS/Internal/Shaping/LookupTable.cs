using System;

namespace MS.Internal.Shaping
{
	// Token: 0x0200015B RID: 347
	internal struct LookupTable
	{
		// Token: 0x060011B5 RID: 4533 RVA: 0x000B4690 File Offset: 0x000B2C90
		public ushort LookupType()
		{
			return this.lookupType;
		}

		// Token: 0x060011B6 RID: 4534 RVA: 0x000B4698 File Offset: 0x000B2C98
		public ushort LookupFlags()
		{
			return this.lookupFlags;
		}

		// Token: 0x060011B7 RID: 4535 RVA: 0x000B46A0 File Offset: 0x000B2CA0
		public ushort SubTableCount()
		{
			return this.subtableCount;
		}

		// Token: 0x060011B8 RID: 4536 RVA: 0x000B46A8 File Offset: 0x000B2CA8
		public int SubtableOffset(FontTable Table, ushort Index)
		{
			return this.offset + (int)Table.GetOffset(this.offset + 6 + (int)(Index * 2));
		}

		// Token: 0x060011B9 RID: 4537 RVA: 0x000B46C4 File Offset: 0x000B2CC4
		public LookupTable(FontTable table, int Offset)
		{
			this.offset = Offset;
			this.lookupType = table.GetUShort(this.offset);
			this.lookupFlags = table.GetUShort(this.offset + 2);
			this.subtableCount = table.GetUShort(this.offset + 4);
		}

		// Token: 0x04000C1E RID: 3102
		private const int offsetLookupType = 0;

		// Token: 0x04000C1F RID: 3103
		private const int offsetLookupFlags = 2;

		// Token: 0x04000C20 RID: 3104
		private const int offsetSubtableCount = 4;

		// Token: 0x04000C21 RID: 3105
		private const int offsetSubtableArray = 6;

		// Token: 0x04000C22 RID: 3106
		private const int sizeSubtableOffset = 2;

		// Token: 0x04000C23 RID: 3107
		private int offset;

		// Token: 0x04000C24 RID: 3108
		private ushort lookupType;

		// Token: 0x04000C25 RID: 3109
		private ushort lookupFlags;

		// Token: 0x04000C26 RID: 3110
		private ushort subtableCount;
	}
}
