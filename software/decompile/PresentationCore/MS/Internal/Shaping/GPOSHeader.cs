using System;

namespace MS.Internal.Shaping
{
	// Token: 0x02000159 RID: 345
	internal struct GPOSHeader
	{
		// Token: 0x060011A8 RID: 4520 RVA: 0x000B3695 File Offset: 0x000B1C95
		public ScriptList GetScriptList(FontTable Table)
		{
			return new ScriptList(this.offset + (int)Table.GetOffset(this.offset + 4));
		}

		// Token: 0x060011A9 RID: 4521 RVA: 0x000B36B1 File Offset: 0x000B1CB1
		public FeatureList GetFeatureList(FontTable Table)
		{
			return new FeatureList(this.offset + (int)Table.GetOffset(this.offset + 6));
		}

		// Token: 0x060011AA RID: 4522 RVA: 0x000B36CD File Offset: 0x000B1CCD
		public LookupList GetLookupList(FontTable Table)
		{
			return new LookupList(this.offset + (int)Table.GetOffset(this.offset + 8));
		}

		// Token: 0x060011AB RID: 4523 RVA: 0x000B36E9 File Offset: 0x000B1CE9
		public GPOSHeader(int Offset)
		{
			this.offset = Offset;
		}

		// Token: 0x04000C12 RID: 3090
		private const int offsetScriptList = 4;

		// Token: 0x04000C13 RID: 3091
		private const int offsetFeatureList = 6;

		// Token: 0x04000C14 RID: 3092
		private const int offsetLookupList = 8;

		// Token: 0x04000C15 RID: 3093
		private int offset;
	}
}
