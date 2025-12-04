using System;

namespace System
{
	// Token: 0x0200001C RID: 28
	[Flags]
	internal enum UnescapeMode
	{
		// Token: 0x040000B8 RID: 184
		CopyOnly = 0,
		// Token: 0x040000B9 RID: 185
		Escape = 1,
		// Token: 0x040000BA RID: 186
		Unescape = 2,
		// Token: 0x040000BB RID: 187
		EscapeUnescape = 3,
		// Token: 0x040000BC RID: 188
		V1ToStringFlag = 4,
		// Token: 0x040000BD RID: 189
		UnescapeAll = 8,
		// Token: 0x040000BE RID: 190
		UnescapeAllOrThrow = 24
	}
}
