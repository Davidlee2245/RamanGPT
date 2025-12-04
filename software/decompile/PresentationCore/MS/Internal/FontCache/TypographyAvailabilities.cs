using System;

namespace MS.Internal.FontCache
{
	// Token: 0x020002DC RID: 732
	[Flags]
	internal enum TypographyAvailabilities
	{
		// Token: 0x04001502 RID: 5378
		None = 0,
		// Token: 0x04001503 RID: 5379
		Available = 1,
		// Token: 0x04001504 RID: 5380
		IdeoTypographyAvailable = 2,
		// Token: 0x04001505 RID: 5381
		FastTextTypographyAvailable = 4,
		// Token: 0x04001506 RID: 5382
		FastTextMajorLanguageLocalizedFormAvailable = 8,
		// Token: 0x04001507 RID: 5383
		FastTextExtraLanguageLocalizedFormAvailable = 16
	}
}
