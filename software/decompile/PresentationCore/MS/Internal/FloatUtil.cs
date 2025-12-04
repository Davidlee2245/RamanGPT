using System;

namespace MS.Internal
{
	// Token: 0x020000B1 RID: 177
	internal static class FloatUtil
	{
		// Token: 0x0600020F RID: 527 RVA: 0x00087EE4 File Offset: 0x000864E4
		public static bool AreClose(float a, float b)
		{
			if (a == b)
			{
				return true;
			}
			float num = (Math.Abs(a) + Math.Abs(b) + 10f) * FloatUtil.FLT_EPSILON;
			float num2 = a - b;
			return -num < num2 && num > num2;
		}

		// Token: 0x06000210 RID: 528 RVA: 0x00087F22 File Offset: 0x00086522
		public static bool IsOne(float a)
		{
			return Math.Abs(a - 1f) < 10f * FloatUtil.FLT_EPSILON;
		}

		// Token: 0x06000211 RID: 529 RVA: 0x00087F3E File Offset: 0x0008653E
		public static bool IsZero(float a)
		{
			return Math.Abs(a) < 10f * FloatUtil.FLT_EPSILON;
		}

		// Token: 0x06000212 RID: 530 RVA: 0x00087F54 File Offset: 0x00086554
		public static bool IsCloseToDivideByZero(float numerator, float denominator)
		{
			return Math.Abs(denominator) <= Math.Abs(numerator) * FloatUtil.INVERSE_FLT_MAX_PRECISION;
		}

		// Token: 0x04000437 RID: 1079
		internal static float FLT_EPSILON = 1.1920929E-07f;

		// Token: 0x04000438 RID: 1080
		internal static float FLT_MAX_PRECISION = 16777215f;

		// Token: 0x04000439 RID: 1081
		internal static float INVERSE_FLT_MAX_PRECISION = 1f / FloatUtil.FLT_MAX_PRECISION;
	}
}
