using System;
using dnSpy.Contracts.Metadata;

namespace dnSpy.Bookmarks.DotNet
{
	// Token: 0x0200073E RID: 1854
	internal interface IDotNetBookmarkLocation
	{
		// Token: 0x17000F1C RID: 3868
		// (get) Token: 0x060037DC RID: 14300
		ModuleId Module { get; }

		// Token: 0x17000F1D RID: 3869
		// (get) Token: 0x060037DD RID: 14301
		uint Token { get; }

		// Token: 0x17000F1E RID: 3870
		// (get) Token: 0x060037DE RID: 14302
		// (set) Token: 0x060037DF RID: 14303
		DotNetBookmarkLocationFormatter Formatter { get; set; }
	}
}
