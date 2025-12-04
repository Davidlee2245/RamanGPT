using System;
using System.Collections.Generic;
using dnSpy.Contracts.Themes;

namespace dnSpy.Themes
{
	// Token: 0x02000028 RID: 40
	internal interface IThemeServiceImpl : IThemeService
	{
		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000151 RID: 337
		IEnumerable<ITheme> AllThemes { get; }

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000152 RID: 338
		IEnumerable<ITheme> VisibleThemes { get; }

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000153 RID: 339
		// (set) Token: 0x06000154 RID: 340
		ITheme Theme { get; set; }
	}
}
