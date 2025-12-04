using System;

namespace System.Windows.Ink
{
	// Token: 0x02000360 RID: 864
	[Flags]
	internal enum DrawingFlags
	{
		// Token: 0x0400174B RID: 5963
		Polyline = 0,
		// Token: 0x0400174C RID: 5964
		FitToCurve = 1,
		// Token: 0x0400174D RID: 5965
		SubtractiveTransparency = 2,
		// Token: 0x0400174E RID: 5966
		IgnorePressure = 4,
		// Token: 0x0400174F RID: 5967
		AntiAliased = 16,
		// Token: 0x04001750 RID: 5968
		IgnoreRotation = 32,
		// Token: 0x04001751 RID: 5969
		IgnoreAngle = 64
	}
}
