using System;

namespace System.Windows.Input
{
	// Token: 0x02000487 RID: 1159
	internal interface IMouseInputProvider : IInputProvider
	{
		// Token: 0x0600309A RID: 12442
		bool SetCursor(Cursor cursor);

		// Token: 0x0600309B RID: 12443
		bool CaptureMouse();

		// Token: 0x0600309C RID: 12444
		void ReleaseMouseCapture();

		// Token: 0x0600309D RID: 12445
		int GetIntermediatePoints(IInputElement relativeTo, Point[] points);
	}
}
