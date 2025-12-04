using System;

namespace MS.Internal.Shaping
{
	// Token: 0x02000190 RID: 400
	internal enum OpenTypeLayoutResult
	{
		// Token: 0x04000D46 RID: 3398
		Success,
		// Token: 0x04000D47 RID: 3399
		InvalidParameter,
		// Token: 0x04000D48 RID: 3400
		TableNotFound,
		// Token: 0x04000D49 RID: 3401
		ScriptNotFound,
		// Token: 0x04000D4A RID: 3402
		LangSysNotFound,
		// Token: 0x04000D4B RID: 3403
		BadFontTable,
		// Token: 0x04000D4C RID: 3404
		UnderConstruction
	}
}
