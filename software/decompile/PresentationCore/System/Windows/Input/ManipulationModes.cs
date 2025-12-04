using System;

namespace System.Windows.Input
{
	// Token: 0x020004BF RID: 1215
	[Flags]
	public enum ManipulationModes
	{
		// Token: 0x0400207E RID: 8318
		None = 0,
		// Token: 0x0400207F RID: 8319
		TranslateX = 1,
		// Token: 0x04002080 RID: 8320
		TranslateY = 2,
		// Token: 0x04002081 RID: 8321
		Translate = 3,
		// Token: 0x04002082 RID: 8322
		Rotate = 4,
		// Token: 0x04002083 RID: 8323
		Scale = 8,
		// Token: 0x04002084 RID: 8324
		All = 15
	}
}
