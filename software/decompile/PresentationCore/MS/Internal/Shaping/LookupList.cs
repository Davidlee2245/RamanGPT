using System;

namespace MS.Internal.Shaping
{
	// Token: 0x02000157 RID: 343
	internal struct LookupList
	{
		// Token: 0x060011A1 RID: 4513 RVA: 0x000B3600 File Offset: 0x000B1C00
		public ushort LookupCount(FontTable Table)
		{
			return Table.GetUShort(this.offset);
		}

		// Token: 0x060011A2 RID: 4514 RVA: 0x000B360E File Offset: 0x000B1C0E
		public LookupTable Lookup(FontTable Table, ushort Index)
		{
			return new LookupTable(Table, this.offset + (int)Table.GetUShort(this.offset + 2 + (int)(Index * 2)));
		}

		// Token: 0x060011A3 RID: 4515 RVA: 0x000B362F File Offset: 0x000B1C2F
		public LookupList(int Offset)
		{
			this.offset = Offset;
		}

		// Token: 0x04000C0A RID: 3082
		private const int offsetLookupCount = 0;

		// Token: 0x04000C0B RID: 3083
		private const int LookupOffsetArray = 2;

		// Token: 0x04000C0C RID: 3084
		private const int sizeLookupOffset = 2;

		// Token: 0x04000C0D RID: 3085
		private int offset;
	}
}
