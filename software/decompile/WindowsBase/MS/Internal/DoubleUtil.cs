using System;
using System.Runtime.InteropServices;
using System.Windows;
using MS.Internal.WindowsBase;

namespace MS.Internal
{
	// Token: 0x0200002F RID: 47
	[FriendAccessAllowed]
	internal static class DoubleUtil
	{
		// Token: 0x060002E3 RID: 739 RVA: 0x0002E0B4 File Offset: 0x0002C6B4
		public static bool AreClose(double value1, double value2)
		{
			if (value1 == value2)
			{
				return true;
			}
			double num = (Math.Abs(value1) + Math.Abs(value2) + 10.0) * 2.220446049250313E-16;
			double num2 = value1 - value2;
			return -num < num2 && num > num2;
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x0002E0F8 File Offset: 0x0002C6F8
		public static bool LessThan(double value1, double value2)
		{
			return value1 < value2 && !DoubleUtil.AreClose(value1, value2);
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x0002E10A File Offset: 0x0002C70A
		public static bool GreaterThan(double value1, double value2)
		{
			return value1 > value2 && !DoubleUtil.AreClose(value1, value2);
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x0002E11C File Offset: 0x0002C71C
		public static bool LessThanOrClose(double value1, double value2)
		{
			return value1 < value2 || DoubleUtil.AreClose(value1, value2);
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x0002E12B File Offset: 0x0002C72B
		public static bool GreaterThanOrClose(double value1, double value2)
		{
			return value1 > value2 || DoubleUtil.AreClose(value1, value2);
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x0002E13A File Offset: 0x0002C73A
		public static bool IsOne(double value)
		{
			return Math.Abs(value - 1.0) < 2.220446049250313E-15;
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x0002E157 File Offset: 0x0002C757
		public static bool IsZero(double value)
		{
			return Math.Abs(value) < 2.220446049250313E-15;
		}

		// Token: 0x060002EA RID: 746 RVA: 0x0002E16A File Offset: 0x0002C76A
		public static bool AreClose(Point point1, Point point2)
		{
			return DoubleUtil.AreClose(point1.X, point2.X) && DoubleUtil.AreClose(point1.Y, point2.Y);
		}

		// Token: 0x060002EB RID: 747 RVA: 0x0002E196 File Offset: 0x0002C796
		public static bool AreClose(Size size1, Size size2)
		{
			return DoubleUtil.AreClose(size1.Width, size2.Width) && DoubleUtil.AreClose(size1.Height, size2.Height);
		}

		// Token: 0x060002EC RID: 748 RVA: 0x0002E1C2 File Offset: 0x0002C7C2
		public static bool AreClose(Vector vector1, Vector vector2)
		{
			return DoubleUtil.AreClose(vector1.X, vector2.X) && DoubleUtil.AreClose(vector1.Y, vector2.Y);
		}

		// Token: 0x060002ED RID: 749 RVA: 0x0002E1F0 File Offset: 0x0002C7F0
		public static bool AreClose(Rect rect1, Rect rect2)
		{
			if (rect1.IsEmpty)
			{
				return rect2.IsEmpty;
			}
			return !rect2.IsEmpty && DoubleUtil.AreClose(rect1.X, rect2.X) && DoubleUtil.AreClose(rect1.Y, rect2.Y) && DoubleUtil.AreClose(rect1.Height, rect2.Height) && DoubleUtil.AreClose(rect1.Width, rect2.Width);
		}

		// Token: 0x060002EE RID: 750 RVA: 0x0002E26B File Offset: 0x0002C86B
		public static bool IsBetweenZeroAndOne(double val)
		{
			return DoubleUtil.GreaterThanOrClose(val, 0.0) && DoubleUtil.LessThanOrClose(val, 1.0);
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0002E28F File Offset: 0x0002C88F
		public static int DoubleToInt(double val)
		{
			if (0.0 >= val)
			{
				return (int)(val - 0.5);
			}
			return (int)(val + 0.5);
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x0002E2B6 File Offset: 0x0002C8B6
		public static bool RectHasNaN(Rect r)
		{
			return DoubleUtil.IsNaN(r.X) || DoubleUtil.IsNaN(r.Y) || DoubleUtil.IsNaN(r.Height) || DoubleUtil.IsNaN(r.Width);
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x0002E2F4 File Offset: 0x0002C8F4
		public static bool IsNaN(double value)
		{
			DoubleUtil.NanUnion nanUnion = new DoubleUtil.NanUnion
			{
				DoubleValue = value
			};
			ulong num = nanUnion.UintValue & 18442240474082181120UL;
			ulong num2 = nanUnion.UintValue & 4503599627370495UL;
			return (num == 9218868437227405312UL || num == 18442240474082181120UL) && num2 > 0UL;
		}

		// Token: 0x0400081D RID: 2077
		internal const double DBL_EPSILON = 2.220446049250313E-16;

		// Token: 0x0400081E RID: 2078
		internal const float FLT_MIN = 1.1754944E-38f;

		// Token: 0x020002C7 RID: 711
		[StructLayout(LayoutKind.Explicit)]
		private struct NanUnion
		{
			// Token: 0x0400194F RID: 6479
			[FieldOffset(0)]
			internal double DoubleValue;

			// Token: 0x04001950 RID: 6480
			[FieldOffset(0)]
			internal ulong UintValue;
		}
	}
}
