using System;

namespace System.Xml.Schema
{
	// Token: 0x020003CE RID: 974
	[Flags]
	internal enum XsdDateTimeFlags
	{
		// Token: 0x040015EE RID: 5614
		DateTime = 1,
		// Token: 0x040015EF RID: 5615
		Time = 2,
		// Token: 0x040015F0 RID: 5616
		Date = 4,
		// Token: 0x040015F1 RID: 5617
		GYearMonth = 8,
		// Token: 0x040015F2 RID: 5618
		GYear = 16,
		// Token: 0x040015F3 RID: 5619
		GMonthDay = 32,
		// Token: 0x040015F4 RID: 5620
		GDay = 64,
		// Token: 0x040015F5 RID: 5621
		GMonth = 128,
		// Token: 0x040015F6 RID: 5622
		XdrDateTimeNoTz = 256,
		// Token: 0x040015F7 RID: 5623
		XdrDateTime = 512,
		// Token: 0x040015F8 RID: 5624
		XdrTimeNoTz = 1024,
		// Token: 0x040015F9 RID: 5625
		AllXsd = 255
	}
}
