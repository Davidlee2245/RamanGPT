using System;

namespace System.Windows.Input
{
	// Token: 0x02000503 RID: 1283
	[Flags]
	internal enum RawStylusActions
	{
		// Token: 0x04002218 RID: 8728
		None = 0,
		// Token: 0x04002219 RID: 8729
		Activate = 1,
		// Token: 0x0400221A RID: 8730
		Deactivate = 2,
		// Token: 0x0400221B RID: 8731
		Down = 4,
		// Token: 0x0400221C RID: 8732
		Up = 8,
		// Token: 0x0400221D RID: 8733
		Move = 16,
		// Token: 0x0400221E RID: 8734
		InAirMove = 32,
		// Token: 0x0400221F RID: 8735
		InRange = 64,
		// Token: 0x04002220 RID: 8736
		OutOfRange = 128,
		// Token: 0x04002221 RID: 8737
		SystemGesture = 256
	}
}
