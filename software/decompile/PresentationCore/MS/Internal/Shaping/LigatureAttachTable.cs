using System;

namespace MS.Internal.Shaping
{
	// Token: 0x0200019B RID: 411
	internal struct LigatureAttachTable
	{
		// Token: 0x060013B5 RID: 5045 RVA: 0x000BB634 File Offset: 0x000B9C34
		public AnchorTable LigatureAnchor(FontTable Table, ushort Component, ushort MarkClass)
		{
			int @ushort = (int)Table.GetUShort(this.offset + 2 + ((int)Component * this.classCount + (int)MarkClass) * 2);
			if (@ushort == 0)
			{
				return new AnchorTable(Table, 0);
			}
			return new AnchorTable(Table, this.offset + @ushort);
		}

		// Token: 0x060013B6 RID: 5046 RVA: 0x000BB676 File Offset: 0x000B9C76
		public LigatureAttachTable(int Offset, ushort ClassCount)
		{
			this.offset = Offset;
			this.classCount = (int)ClassCount;
		}

		// Token: 0x04000D7C RID: 3452
		private const int offsetAnchorArray = 2;

		// Token: 0x04000D7D RID: 3453
		private const int sizeAnchorOffset = 2;

		// Token: 0x04000D7E RID: 3454
		private int offset;

		// Token: 0x04000D7F RID: 3455
		private int classCount;
	}
}
