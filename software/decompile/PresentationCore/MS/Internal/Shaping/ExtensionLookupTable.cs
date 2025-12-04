using System;

namespace MS.Internal.Shaping
{
	// Token: 0x0200017D RID: 381
	internal struct ExtensionLookupTable
	{
		// Token: 0x0600130E RID: 4878 RVA: 0x000B8DA3 File Offset: 0x000B73A3
		internal ushort LookupType(FontTable Table)
		{
			return Table.GetUShort(this.offset + 2);
		}

		// Token: 0x0600130F RID: 4879 RVA: 0x000B8DB3 File Offset: 0x000B73B3
		internal int LookupSubtableOffset(FontTable Table)
		{
			return this.offset + (int)Table.GetUInt(this.offset + 4);
		}

		// Token: 0x06001310 RID: 4880 RVA: 0x000B8DCA File Offset: 0x000B73CA
		public ExtensionLookupTable(int Offset)
		{
			this.offset = Offset;
		}

		// Token: 0x04000CD2 RID: 3282
		private const int offsetFormat = 0;

		// Token: 0x04000CD3 RID: 3283
		private const int offsetLookupType = 2;

		// Token: 0x04000CD4 RID: 3284
		private const int offsetExtensionOffset = 4;

		// Token: 0x04000CD5 RID: 3285
		private int offset;
	}
}
