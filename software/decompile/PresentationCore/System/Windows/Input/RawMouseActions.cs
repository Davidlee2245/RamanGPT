using System;

namespace System.Windows.Input
{
	// Token: 0x020004C8 RID: 1224
	[Flags]
	internal enum RawMouseActions
	{
		// Token: 0x040020B1 RID: 8369
		None = 0,
		// Token: 0x040020B2 RID: 8370
		AttributesChanged = 1,
		// Token: 0x040020B3 RID: 8371
		Activate = 2,
		// Token: 0x040020B4 RID: 8372
		Deactivate = 4,
		// Token: 0x040020B5 RID: 8373
		RelativeMove = 8,
		// Token: 0x040020B6 RID: 8374
		AbsoluteMove = 16,
		// Token: 0x040020B7 RID: 8375
		VirtualDesktopMove = 32,
		// Token: 0x040020B8 RID: 8376
		Button1Press = 64,
		// Token: 0x040020B9 RID: 8377
		Button1Release = 128,
		// Token: 0x040020BA RID: 8378
		Button2Press = 256,
		// Token: 0x040020BB RID: 8379
		Button2Release = 512,
		// Token: 0x040020BC RID: 8380
		Button3Press = 1024,
		// Token: 0x040020BD RID: 8381
		Button3Release = 2048,
		// Token: 0x040020BE RID: 8382
		Button4Press = 4096,
		// Token: 0x040020BF RID: 8383
		Button4Release = 8192,
		// Token: 0x040020C0 RID: 8384
		Button5Press = 16384,
		// Token: 0x040020C1 RID: 8385
		Button5Release = 32768,
		// Token: 0x040020C2 RID: 8386
		VerticalWheelRotate = 65536,
		// Token: 0x040020C3 RID: 8387
		HorizontalWheelRotate = 131072,
		// Token: 0x040020C4 RID: 8388
		QueryCursor = 262144,
		// Token: 0x040020C5 RID: 8389
		CancelCapture = 524288
	}
}
