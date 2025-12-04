using System;
using System.Collections.Generic;

namespace dnSpy.Culture
{
	// Token: 0x020006B4 RID: 1716
	internal interface ICultureService
	{
		// Token: 0x17000E24 RID: 3620
		// (get) Token: 0x06003406 RID: 13318
		bool HasExtraLanguages { get; }

		// Token: 0x17000E25 RID: 3621
		// (get) Token: 0x06003407 RID: 13319
		// (set) Token: 0x06003408 RID: 13320
		LanguageInfo Language { get; set; }

		// Token: 0x17000E26 RID: 3622
		// (get) Token: 0x06003409 RID: 13321
		IEnumerable<LanguageInfo> AllLanguages { get; }
	}
}
