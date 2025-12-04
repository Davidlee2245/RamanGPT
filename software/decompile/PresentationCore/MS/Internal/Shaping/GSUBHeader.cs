using System;

namespace MS.Internal.Shaping
{
	// Token: 0x02000158 RID: 344
	internal struct GSUBHeader
	{
		// Token: 0x060011A4 RID: 4516 RVA: 0x000B3638 File Offset: 0x000B1C38
		public ScriptList GetScriptList(FontTable Table)
		{
			return new ScriptList(this.offset + (int)Table.GetOffset(this.offset + 4));
		}

		// Token: 0x060011A5 RID: 4517 RVA: 0x000B3654 File Offset: 0x000B1C54
		public FeatureList GetFeatureList(FontTable Table)
		{
			return new FeatureList(this.offset + (int)Table.GetOffset(this.offset + 6));
		}

		// Token: 0x060011A6 RID: 4518 RVA: 0x000B3670 File Offset: 0x000B1C70
		public LookupList GetLookupList(FontTable Table)
		{
			return new LookupList(this.offset + (int)Table.GetOffset(this.offset + 8));
		}

		// Token: 0x060011A7 RID: 4519 RVA: 0x000B368C File Offset: 0x000B1C8C
		public GSUBHeader(int Offset)
		{
			this.offset = Offset;
		}

		// Token: 0x04000C0E RID: 3086
		private const int offsetScriptList = 4;

		// Token: 0x04000C0F RID: 3087
		private const int offsetFeatureList = 6;

		// Token: 0x04000C10 RID: 3088
		private const int offsetLookupList = 8;

		// Token: 0x04000C11 RID: 3089
		private int offset;
	}
}
