using System;

namespace System.Windows.Input
{
	// Token: 0x02000475 RID: 1141
	internal static class AngleUtil
	{
		// Token: 0x06003011 RID: 12305 RVA: 0x0012C5FC File Offset: 0x0012ABFC
		public static double DegreesToRadians(double degrees)
		{
			return degrees * 3.141592653589793 / 180.0;
		}

		// Token: 0x06003012 RID: 12306 RVA: 0x0012C613 File Offset: 0x0012AC13
		public static double RadiansToDegrees(double radians)
		{
			return radians * 180.0 / 3.141592653589793;
		}
	}
}
