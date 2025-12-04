using System;

namespace System.Windows.Input
{
	// Token: 0x020004BC RID: 1212
	[Flags]
	internal enum RawKeyboardActions
	{
		// Token: 0x0400206A RID: 8298
		None = 0,
		// Token: 0x0400206B RID: 8299
		AttributesChanged = 1,
		// Token: 0x0400206C RID: 8300
		Activate = 2,
		// Token: 0x0400206D RID: 8301
		Deactivate = 4,
		// Token: 0x0400206E RID: 8302
		KeyDown = 8,
		// Token: 0x0400206F RID: 8303
		KeyUp = 16
	}
}
