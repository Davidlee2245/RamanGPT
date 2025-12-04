using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace MS.Internal.PresentationCore
{
	// Token: 0x02000390 RID: 912
	internal static class AnimatedTypeHelpers
	{
		// Token: 0x0600252C RID: 9516 RVA: 0x00107966 File Offset: 0x00105F66
		internal static byte InterpolateByte(byte from, byte to, double progress)
		{
			return (byte)((int)from + (int)(((double)(to - from) + 0.5) * progress));
		}

		// Token: 0x0600252D RID: 9517 RVA: 0x0010797C File Offset: 0x00105F7C
		internal static Color InterpolateColor(Color from, Color to, double progress)
		{
			return from + (to - from) * (float)progress;
		}

		// Token: 0x0600252E RID: 9518 RVA: 0x00107992 File Offset: 0x00105F92
		internal static decimal InterpolateDecimal(decimal from, decimal to, double progress)
		{
			return from + (to - from) * (decimal)progress;
		}

		// Token: 0x0600252F RID: 9519 RVA: 0x001079AC File Offset: 0x00105FAC
		internal static double InterpolateDouble(double from, double to, double progress)
		{
			return from + (to - from) * progress;
		}

		// Token: 0x06002530 RID: 9520 RVA: 0x001079B8 File Offset: 0x00105FB8
		internal static short InterpolateInt16(short from, short to, double progress)
		{
			if (progress == 0.0)
			{
				return from;
			}
			if (progress == 1.0)
			{
				return to;
			}
			double num = (double)(to - from);
			num *= progress;
			num += ((num > 0.0) ? 0.5 : -0.5);
			return from + (short)num;
		}

		// Token: 0x06002531 RID: 9521 RVA: 0x00107A14 File Offset: 0x00106014
		internal static int InterpolateInt32(int from, int to, double progress)
		{
			if (progress == 0.0)
			{
				return from;
			}
			if (progress == 1.0)
			{
				return to;
			}
			double num = (double)(to - from);
			num *= progress;
			num += ((num > 0.0) ? 0.5 : -0.5);
			return from + (int)num;
		}

		// Token: 0x06002532 RID: 9522 RVA: 0x00107A70 File Offset: 0x00106070
		internal static long InterpolateInt64(long from, long to, double progress)
		{
			if (progress == 0.0)
			{
				return from;
			}
			if (progress == 1.0)
			{
				return to;
			}
			double num = (double)(to - from);
			num *= progress;
			num += ((num > 0.0) ? 0.5 : -0.5);
			return from + (long)num;
		}

		// Token: 0x06002533 RID: 9523 RVA: 0x00107AC9 File Offset: 0x001060C9
		internal static Point InterpolatePoint(Point from, Point to, double progress)
		{
			return from + (to - from) * progress;
		}

		// Token: 0x06002534 RID: 9524 RVA: 0x00107ADE File Offset: 0x001060DE
		internal static Point3D InterpolatePoint3D(Point3D from, Point3D to, double progress)
		{
			return from + (to - from) * progress;
		}

		// Token: 0x06002535 RID: 9525 RVA: 0x00107AF3 File Offset: 0x001060F3
		internal static Quaternion InterpolateQuaternion(Quaternion from, Quaternion to, double progress, bool useShortestPath)
		{
			return Quaternion.Slerp(from, to, progress, useShortestPath);
		}

		// Token: 0x06002536 RID: 9526 RVA: 0x00107B00 File Offset: 0x00106100
		internal static Rect InterpolateRect(Rect from, Rect to, double progress)
		{
			return new Rect
			{
				Location = new Point(from.Location.X + (to.Location.X - from.Location.X) * progress, from.Location.Y + (to.Location.Y - from.Location.Y) * progress),
				Size = new Size(from.Size.Width + (to.Size.Width - from.Size.Width) * progress, from.Size.Height + (to.Size.Height - from.Size.Height) * progress)
			};
		}

		// Token: 0x06002537 RID: 9527 RVA: 0x00107BF2 File Offset: 0x001061F2
		internal static Rotation3D InterpolateRotation3D(Rotation3D from, Rotation3D to, double progress)
		{
			return new QuaternionRotation3D(AnimatedTypeHelpers.InterpolateQuaternion(from.InternalQuaternion, to.InternalQuaternion, progress, true));
		}

		// Token: 0x06002538 RID: 9528 RVA: 0x00107C0C File Offset: 0x0010620C
		internal static float InterpolateSingle(float from, float to, double progress)
		{
			return from + (float)((double)(to - from) * progress);
		}

		// Token: 0x06002539 RID: 9529 RVA: 0x00107C17 File Offset: 0x00106217
		internal static Size InterpolateSize(Size from, Size to, double progress)
		{
			return (Size)AnimatedTypeHelpers.InterpolateVector((Vector)from, (Vector)to, progress);
		}

		// Token: 0x0600253A RID: 9530 RVA: 0x00107C30 File Offset: 0x00106230
		internal static Vector InterpolateVector(Vector from, Vector to, double progress)
		{
			return from + (to - from) * progress;
		}

		// Token: 0x0600253B RID: 9531 RVA: 0x00107C45 File Offset: 0x00106245
		internal static Vector3D InterpolateVector3D(Vector3D from, Vector3D to, double progress)
		{
			return from + (to - from) * progress;
		}

		// Token: 0x0600253C RID: 9532 RVA: 0x00107C5A File Offset: 0x0010625A
		internal static byte AddByte(byte value1, byte value2)
		{
			return value1 + value2;
		}

		// Token: 0x0600253D RID: 9533 RVA: 0x000A6BB6 File Offset: 0x000A51B6
		internal static Color AddColor(Color value1, Color value2)
		{
			return value1 + value2;
		}

		// Token: 0x0600253E RID: 9534 RVA: 0x00107C60 File Offset: 0x00106260
		internal static decimal AddDecimal(decimal value1, decimal value2)
		{
			return value1 + value2;
		}

		// Token: 0x0600253F RID: 9535 RVA: 0x00107C69 File Offset: 0x00106269
		internal static double AddDouble(double value1, double value2)
		{
			return value1 + value2;
		}

		// Token: 0x06002540 RID: 9536 RVA: 0x00107C6E File Offset: 0x0010626E
		internal static short AddInt16(short value1, short value2)
		{
			return value1 + value2;
		}

		// Token: 0x06002541 RID: 9537 RVA: 0x00107C69 File Offset: 0x00106269
		internal static int AddInt32(int value1, int value2)
		{
			return value1 + value2;
		}

		// Token: 0x06002542 RID: 9538 RVA: 0x00107C69 File Offset: 0x00106269
		internal static long AddInt64(long value1, long value2)
		{
			return value1 + value2;
		}

		// Token: 0x06002543 RID: 9539 RVA: 0x00107C74 File Offset: 0x00106274
		internal static Point AddPoint(Point value1, Point value2)
		{
			return new Point(value1.X + value2.X, value1.Y + value2.Y);
		}

		// Token: 0x06002544 RID: 9540 RVA: 0x00107C99 File Offset: 0x00106299
		internal static Point3D AddPoint3D(Point3D value1, Point3D value2)
		{
			return new Point3D(value1.X + value2.X, value1.Y + value2.Y, value1.Z + value2.Z);
		}

		// Token: 0x06002545 RID: 9541 RVA: 0x00107CCD File Offset: 0x001062CD
		internal static Quaternion AddQuaternion(Quaternion value1, Quaternion value2)
		{
			return value1 * value2;
		}

		// Token: 0x06002546 RID: 9542 RVA: 0x00107C69 File Offset: 0x00106269
		internal static float AddSingle(float value1, float value2)
		{
			return value1 + value2;
		}

		// Token: 0x06002547 RID: 9543 RVA: 0x00107CD6 File Offset: 0x001062D6
		internal static Size AddSize(Size value1, Size value2)
		{
			return new Size(value1.Width + value2.Width, value1.Height + value2.Height);
		}

		// Token: 0x06002548 RID: 9544 RVA: 0x00107CFB File Offset: 0x001062FB
		internal static Vector AddVector(Vector value1, Vector value2)
		{
			return value1 + value2;
		}

		// Token: 0x06002549 RID: 9545 RVA: 0x00107D04 File Offset: 0x00106304
		internal static Vector3D AddVector3D(Vector3D value1, Vector3D value2)
		{
			return value1 + value2;
		}

		// Token: 0x0600254A RID: 9546 RVA: 0x00107D0D File Offset: 0x0010630D
		internal static Rect AddRect(Rect value1, Rect value2)
		{
			return new Rect(AnimatedTypeHelpers.AddPoint(value1.Location, value2.Location), AnimatedTypeHelpers.AddSize(value1.Size, value2.Size));
		}

		// Token: 0x0600254B RID: 9547 RVA: 0x00107D3A File Offset: 0x0010633A
		internal static Rotation3D AddRotation3D(Rotation3D value1, Rotation3D value2)
		{
			if (value1 == null)
			{
				value1 = Rotation3D.Identity;
			}
			if (value2 == null)
			{
				value2 = Rotation3D.Identity;
			}
			return new QuaternionRotation3D(AnimatedTypeHelpers.AddQuaternion(value1.InternalQuaternion, value2.InternalQuaternion));
		}

		// Token: 0x0600254C RID: 9548 RVA: 0x00107D66 File Offset: 0x00106366
		internal static byte SubtractByte(byte value1, byte value2)
		{
			return value1 - value2;
		}

		// Token: 0x0600254D RID: 9549 RVA: 0x000A6F33 File Offset: 0x000A5533
		internal static Color SubtractColor(Color value1, Color value2)
		{
			return value1 - value2;
		}

		// Token: 0x0600254E RID: 9550 RVA: 0x00107D6C File Offset: 0x0010636C
		internal static decimal SubtractDecimal(decimal value1, decimal value2)
		{
			return value1 - value2;
		}

		// Token: 0x0600254F RID: 9551 RVA: 0x00107D75 File Offset: 0x00106375
		internal static double SubtractDouble(double value1, double value2)
		{
			return value1 - value2;
		}

		// Token: 0x06002550 RID: 9552 RVA: 0x00107D7A File Offset: 0x0010637A
		internal static short SubtractInt16(short value1, short value2)
		{
			return value1 - value2;
		}

		// Token: 0x06002551 RID: 9553 RVA: 0x00107D75 File Offset: 0x00106375
		internal static int SubtractInt32(int value1, int value2)
		{
			return value1 - value2;
		}

		// Token: 0x06002552 RID: 9554 RVA: 0x00107D75 File Offset: 0x00106375
		internal static long SubtractInt64(long value1, long value2)
		{
			return value1 - value2;
		}

		// Token: 0x06002553 RID: 9555 RVA: 0x00107D80 File Offset: 0x00106380
		internal static Point SubtractPoint(Point value1, Point value2)
		{
			return new Point(value1.X - value2.X, value1.Y - value2.Y);
		}

		// Token: 0x06002554 RID: 9556 RVA: 0x00107DA5 File Offset: 0x001063A5
		internal static Point3D SubtractPoint3D(Point3D value1, Point3D value2)
		{
			return new Point3D(value1.X - value2.X, value1.Y - value2.Y, value1.Z - value2.Z);
		}

		// Token: 0x06002555 RID: 9557 RVA: 0x00107DD9 File Offset: 0x001063D9
		internal static Quaternion SubtractQuaternion(Quaternion value1, Quaternion value2)
		{
			value2.Invert();
			return value1 * value2;
		}

		// Token: 0x06002556 RID: 9558 RVA: 0x00107D75 File Offset: 0x00106375
		internal static float SubtractSingle(float value1, float value2)
		{
			return value1 - value2;
		}

		// Token: 0x06002557 RID: 9559 RVA: 0x00107DE9 File Offset: 0x001063E9
		internal static Size SubtractSize(Size value1, Size value2)
		{
			return new Size(value1.Width - value2.Width, value1.Height - value2.Height);
		}

		// Token: 0x06002558 RID: 9560 RVA: 0x00107E0E File Offset: 0x0010640E
		internal static Vector SubtractVector(Vector value1, Vector value2)
		{
			return value1 - value2;
		}

		// Token: 0x06002559 RID: 9561 RVA: 0x00107E17 File Offset: 0x00106417
		internal static Vector3D SubtractVector3D(Vector3D value1, Vector3D value2)
		{
			return value1 - value2;
		}

		// Token: 0x0600255A RID: 9562 RVA: 0x00107E20 File Offset: 0x00106420
		internal static Rect SubtractRect(Rect value1, Rect value2)
		{
			return new Rect(AnimatedTypeHelpers.SubtractPoint(value1.Location, value2.Location), AnimatedTypeHelpers.SubtractSize(value1.Size, value2.Size));
		}

		// Token: 0x0600255B RID: 9563 RVA: 0x00107E4D File Offset: 0x0010644D
		internal static Rotation3D SubtractRotation3D(Rotation3D value1, Rotation3D value2)
		{
			return new QuaternionRotation3D(AnimatedTypeHelpers.SubtractQuaternion(value1.InternalQuaternion, value2.InternalQuaternion));
		}

		// Token: 0x0600255C RID: 9564 RVA: 0x00107E65 File Offset: 0x00106465
		internal static double GetSegmentLengthBoolean(bool from, bool to)
		{
			if (from != to)
			{
				return 1.0;
			}
			return 0.0;
		}

		// Token: 0x0600255D RID: 9565 RVA: 0x00107E7E File Offset: 0x0010647E
		internal static double GetSegmentLengthByte(byte from, byte to)
		{
			return (double)Math.Abs((int)(to - from));
		}

		// Token: 0x0600255E RID: 9566 RVA: 0x00107E65 File Offset: 0x00106465
		internal static double GetSegmentLengthChar(char from, char to)
		{
			if (from != to)
			{
				return 1.0;
			}
			return 0.0;
		}

		// Token: 0x0600255F RID: 9567 RVA: 0x00107E8C File Offset: 0x0010648C
		internal static double GetSegmentLengthColor(Color from, Color to)
		{
			return (double)(Math.Abs(to.ScA - from.ScA) + Math.Abs(to.ScR - from.ScR) + Math.Abs(to.ScG - from.ScG) + Math.Abs(to.ScB - from.ScB));
		}

		// Token: 0x06002560 RID: 9568 RVA: 0x00107EED File Offset: 0x001064ED
		internal static double GetSegmentLengthDecimal(decimal from, decimal to)
		{
			return (double)Math.Abs(to - from);
		}

		// Token: 0x06002561 RID: 9569 RVA: 0x00107F01 File Offset: 0x00106501
		internal static double GetSegmentLengthDouble(double from, double to)
		{
			return Math.Abs(to - from);
		}

		// Token: 0x06002562 RID: 9570 RVA: 0x00107E7E File Offset: 0x0010647E
		internal static double GetSegmentLengthInt16(short from, short to)
		{
			return (double)Math.Abs((int)(to - from));
		}

		// Token: 0x06002563 RID: 9571 RVA: 0x00107E7E File Offset: 0x0010647E
		internal static double GetSegmentLengthInt32(int from, int to)
		{
			return (double)Math.Abs(to - from);
		}

		// Token: 0x06002564 RID: 9572 RVA: 0x00107F0B File Offset: 0x0010650B
		internal static double GetSegmentLengthInt64(long from, long to)
		{
			return (double)Math.Abs(to - from);
		}

		// Token: 0x06002565 RID: 9573 RVA: 0x00107F16 File Offset: 0x00106516
		internal static double GetSegmentLengthMatrix(Matrix from, Matrix to)
		{
			if (from != to)
			{
				return 1.0;
			}
			return 0.0;
		}

		// Token: 0x06002566 RID: 9574 RVA: 0x00107F34 File Offset: 0x00106534
		internal static double GetSegmentLengthObject(object from, object to)
		{
			return 1.0;
		}

		// Token: 0x06002567 RID: 9575 RVA: 0x00107F40 File Offset: 0x00106540
		internal static double GetSegmentLengthPoint(Point from, Point to)
		{
			return Math.Abs((to - from).Length);
		}

		// Token: 0x06002568 RID: 9576 RVA: 0x00107F64 File Offset: 0x00106564
		internal static double GetSegmentLengthPoint3D(Point3D from, Point3D to)
		{
			return Math.Abs((to - from).Length);
		}

		// Token: 0x06002569 RID: 9577 RVA: 0x00107F88 File Offset: 0x00106588
		internal static double GetSegmentLengthQuaternion(Quaternion from, Quaternion to)
		{
			from.Invert();
			return (to * from).Angle;
		}

		// Token: 0x0600256A RID: 9578 RVA: 0x00107FAC File Offset: 0x001065AC
		internal static double GetSegmentLengthRect(Rect from, Rect to)
		{
			double segmentLengthPoint = AnimatedTypeHelpers.GetSegmentLengthPoint(from.Location, to.Location);
			double segmentLengthSize = AnimatedTypeHelpers.GetSegmentLengthSize(from.Size, to.Size);
			return Math.Sqrt(segmentLengthPoint * segmentLengthPoint + segmentLengthSize * segmentLengthSize);
		}

		// Token: 0x0600256B RID: 9579 RVA: 0x00107FEB File Offset: 0x001065EB
		internal static double GetSegmentLengthRotation3D(Rotation3D from, Rotation3D to)
		{
			return AnimatedTypeHelpers.GetSegmentLengthQuaternion(from.InternalQuaternion, to.InternalQuaternion);
		}

		// Token: 0x0600256C RID: 9580 RVA: 0x00107FFE File Offset: 0x001065FE
		internal static double GetSegmentLengthSingle(float from, float to)
		{
			return (double)Math.Abs(to - from);
		}

		// Token: 0x0600256D RID: 9581 RVA: 0x0010800C File Offset: 0x0010660C
		internal static double GetSegmentLengthSize(Size from, Size to)
		{
			return Math.Abs(((Vector)to - (Vector)from).Length);
		}

		// Token: 0x0600256E RID: 9582 RVA: 0x00108037 File Offset: 0x00106637
		internal static double GetSegmentLengthString(string from, string to)
		{
			if (from != to)
			{
				return 1.0;
			}
			return 0.0;
		}

		// Token: 0x0600256F RID: 9583 RVA: 0x00108058 File Offset: 0x00106658
		internal static double GetSegmentLengthVector(Vector from, Vector to)
		{
			return Math.Abs((to - from).Length);
		}

		// Token: 0x06002570 RID: 9584 RVA: 0x0010807C File Offset: 0x0010667C
		internal static double GetSegmentLengthVector3D(Vector3D from, Vector3D to)
		{
			return Math.Abs((to - from).Length);
		}

		// Token: 0x06002571 RID: 9585 RVA: 0x0010809D File Offset: 0x0010669D
		internal static byte ScaleByte(byte value, double factor)
		{
			return (byte)((double)value * factor);
		}

		// Token: 0x06002572 RID: 9586 RVA: 0x001080A4 File Offset: 0x001066A4
		internal static Color ScaleColor(Color value, double factor)
		{
			return value * (float)factor;
		}

		// Token: 0x06002573 RID: 9587 RVA: 0x001080AE File Offset: 0x001066AE
		internal static decimal ScaleDecimal(decimal value, double factor)
		{
			return value * (decimal)factor;
		}

		// Token: 0x06002574 RID: 9588 RVA: 0x001080BC File Offset: 0x001066BC
		internal static double ScaleDouble(double value, double factor)
		{
			return value * factor;
		}

		// Token: 0x06002575 RID: 9589 RVA: 0x001080C1 File Offset: 0x001066C1
		internal static short ScaleInt16(short value, double factor)
		{
			return (short)((double)value * factor);
		}

		// Token: 0x06002576 RID: 9590 RVA: 0x001080C8 File Offset: 0x001066C8
		internal static int ScaleInt32(int value, double factor)
		{
			return (int)((double)value * factor);
		}

		// Token: 0x06002577 RID: 9591 RVA: 0x001080CF File Offset: 0x001066CF
		internal static long ScaleInt64(long value, double factor)
		{
			return (long)((double)value * factor);
		}

		// Token: 0x06002578 RID: 9592 RVA: 0x001080D6 File Offset: 0x001066D6
		internal static Point ScalePoint(Point value, double factor)
		{
			return new Point(value.X * factor, value.Y * factor);
		}

		// Token: 0x06002579 RID: 9593 RVA: 0x001080EF File Offset: 0x001066EF
		internal static Point3D ScalePoint3D(Point3D value, double factor)
		{
			return new Point3D(value.X * factor, value.Y * factor, value.Z * factor);
		}

		// Token: 0x0600257A RID: 9594 RVA: 0x00108111 File Offset: 0x00106711
		internal static Quaternion ScaleQuaternion(Quaternion value, double factor)
		{
			return new Quaternion(value.Axis, value.Angle * factor);
		}

		// Token: 0x0600257B RID: 9595 RVA: 0x00108128 File Offset: 0x00106728
		internal static Rect ScaleRect(Rect value, double factor)
		{
			return new Rect
			{
				Location = new Point(value.Location.X * factor, value.Location.Y * factor),
				Size = new Size(value.Size.Width * factor, value.Size.Height * factor)
			};
		}

		// Token: 0x0600257C RID: 9596 RVA: 0x0010819A File Offset: 0x0010679A
		internal static Rotation3D ScaleRotation3D(Rotation3D value, double factor)
		{
			return new QuaternionRotation3D(AnimatedTypeHelpers.ScaleQuaternion(value.InternalQuaternion, factor));
		}

		// Token: 0x0600257D RID: 9597 RVA: 0x001081AD File Offset: 0x001067AD
		internal static float ScaleSingle(float value, double factor)
		{
			return (float)((double)value * factor);
		}

		// Token: 0x0600257E RID: 9598 RVA: 0x001081B4 File Offset: 0x001067B4
		internal static Size ScaleSize(Size value, double factor)
		{
			return (Size)((Vector)value * factor);
		}

		// Token: 0x0600257F RID: 9599 RVA: 0x001081C7 File Offset: 0x001067C7
		internal static Vector ScaleVector(Vector value, double factor)
		{
			return value * factor;
		}

		// Token: 0x06002580 RID: 9600 RVA: 0x001081D0 File Offset: 0x001067D0
		internal static Vector3D ScaleVector3D(Vector3D value, double factor)
		{
			return value * factor;
		}

		// Token: 0x06002581 RID: 9601 RVA: 0x00087B3A File Offset: 0x0008613A
		internal static bool IsValidAnimationValueBoolean(bool value)
		{
			return true;
		}

		// Token: 0x06002582 RID: 9602 RVA: 0x00087B3A File Offset: 0x0008613A
		internal static bool IsValidAnimationValueByte(byte value)
		{
			return true;
		}

		// Token: 0x06002583 RID: 9603 RVA: 0x00087B3A File Offset: 0x0008613A
		internal static bool IsValidAnimationValueChar(char value)
		{
			return true;
		}

		// Token: 0x06002584 RID: 9604 RVA: 0x00087B3A File Offset: 0x0008613A
		internal static bool IsValidAnimationValueColor(Color value)
		{
			return true;
		}

		// Token: 0x06002585 RID: 9605 RVA: 0x00087B3A File Offset: 0x0008613A
		internal static bool IsValidAnimationValueDecimal(decimal value)
		{
			return true;
		}

		// Token: 0x06002586 RID: 9606 RVA: 0x001081D9 File Offset: 0x001067D9
		internal static bool IsValidAnimationValueDouble(double value)
		{
			return !AnimatedTypeHelpers.IsInvalidDouble(value);
		}

		// Token: 0x06002587 RID: 9607 RVA: 0x00087B3A File Offset: 0x0008613A
		internal static bool IsValidAnimationValueInt16(short value)
		{
			return true;
		}

		// Token: 0x06002588 RID: 9608 RVA: 0x00087B3A File Offset: 0x0008613A
		internal static bool IsValidAnimationValueInt32(int value)
		{
			return true;
		}

		// Token: 0x06002589 RID: 9609 RVA: 0x00087B3A File Offset: 0x0008613A
		internal static bool IsValidAnimationValueInt64(long value)
		{
			return true;
		}

		// Token: 0x0600258A RID: 9610 RVA: 0x00087B3A File Offset: 0x0008613A
		internal static bool IsValidAnimationValueMatrix(Matrix value)
		{
			return true;
		}

		// Token: 0x0600258B RID: 9611 RVA: 0x001081E6 File Offset: 0x001067E6
		internal static bool IsValidAnimationValuePoint(Point value)
		{
			return !AnimatedTypeHelpers.IsInvalidDouble(value.X) && !AnimatedTypeHelpers.IsInvalidDouble(value.Y);
		}

		// Token: 0x0600258C RID: 9612 RVA: 0x00108207 File Offset: 0x00106807
		internal static bool IsValidAnimationValuePoint3D(Point3D value)
		{
			return !AnimatedTypeHelpers.IsInvalidDouble(value.X) && !AnimatedTypeHelpers.IsInvalidDouble(value.Y) && !AnimatedTypeHelpers.IsInvalidDouble(value.Z);
		}

		// Token: 0x0600258D RID: 9613 RVA: 0x00108236 File Offset: 0x00106836
		internal static bool IsValidAnimationValueQuaternion(Quaternion value)
		{
			return !AnimatedTypeHelpers.IsInvalidDouble(value.X) && !AnimatedTypeHelpers.IsInvalidDouble(value.Y) && !AnimatedTypeHelpers.IsInvalidDouble(value.Z) && !AnimatedTypeHelpers.IsInvalidDouble(value.W);
		}

		// Token: 0x0600258E RID: 9614 RVA: 0x00108274 File Offset: 0x00106874
		internal static bool IsValidAnimationValueRect(Rect value)
		{
			return !AnimatedTypeHelpers.IsInvalidDouble(value.Location.X) && !AnimatedTypeHelpers.IsInvalidDouble(value.Location.Y) && !AnimatedTypeHelpers.IsInvalidDouble(value.Size.Width) && !AnimatedTypeHelpers.IsInvalidDouble(value.Size.Height) && !value.IsEmpty;
		}

		// Token: 0x0600258F RID: 9615 RVA: 0x001082E5 File Offset: 0x001068E5
		internal static bool IsValidAnimationValueRotation3D(Rotation3D value)
		{
			return AnimatedTypeHelpers.IsValidAnimationValueQuaternion(value.InternalQuaternion);
		}

		// Token: 0x06002590 RID: 9616 RVA: 0x001082F2 File Offset: 0x001068F2
		internal static bool IsValidAnimationValueSingle(float value)
		{
			return !AnimatedTypeHelpers.IsInvalidDouble((double)value);
		}

		// Token: 0x06002591 RID: 9617 RVA: 0x00108300 File Offset: 0x00106900
		internal static bool IsValidAnimationValueSize(Size value)
		{
			return !AnimatedTypeHelpers.IsInvalidDouble(value.Width) && !AnimatedTypeHelpers.IsInvalidDouble(value.Height);
		}

		// Token: 0x06002592 RID: 9618 RVA: 0x00087B3A File Offset: 0x0008613A
		internal static bool IsValidAnimationValueString(string value)
		{
			return true;
		}

		// Token: 0x06002593 RID: 9619 RVA: 0x00108321 File Offset: 0x00106921
		internal static bool IsValidAnimationValueVector(Vector value)
		{
			return !AnimatedTypeHelpers.IsInvalidDouble(value.X) && !AnimatedTypeHelpers.IsInvalidDouble(value.Y);
		}

		// Token: 0x06002594 RID: 9620 RVA: 0x00108342 File Offset: 0x00106942
		internal static bool IsValidAnimationValueVector3D(Vector3D value)
		{
			return !AnimatedTypeHelpers.IsInvalidDouble(value.X) && !AnimatedTypeHelpers.IsInvalidDouble(value.Y) && !AnimatedTypeHelpers.IsInvalidDouble(value.Z);
		}

		// Token: 0x06002595 RID: 9621 RVA: 0x000864F4 File Offset: 0x00084AF4
		internal static byte GetZeroValueByte(byte baseValue)
		{
			return 0;
		}

		// Token: 0x06002596 RID: 9622 RVA: 0x00108371 File Offset: 0x00106971
		internal static Color GetZeroValueColor(Color baseValue)
		{
			return Color.FromScRgb(0f, 0f, 0f, 0f);
		}

		// Token: 0x06002597 RID: 9623 RVA: 0x0010838C File Offset: 0x0010698C
		internal static decimal GetZeroValueDecimal(decimal baseValue)
		{
			return 0m;
		}

		// Token: 0x06002598 RID: 9624 RVA: 0x000D95FB File Offset: 0x000D7BFB
		internal static double GetZeroValueDouble(double baseValue)
		{
			return 0.0;
		}

		// Token: 0x06002599 RID: 9625 RVA: 0x000864F4 File Offset: 0x00084AF4
		internal static short GetZeroValueInt16(short baseValue)
		{
			return 0;
		}

		// Token: 0x0600259A RID: 9626 RVA: 0x000864F4 File Offset: 0x00084AF4
		internal static int GetZeroValueInt32(int baseValue)
		{
			return 0;
		}

		// Token: 0x0600259B RID: 9627 RVA: 0x00108393 File Offset: 0x00106993
		internal static long GetZeroValueInt64(long baseValue)
		{
			return 0L;
		}

		// Token: 0x0600259C RID: 9628 RVA: 0x00108398 File Offset: 0x00106998
		internal static Point GetZeroValuePoint(Point baseValue)
		{
			return default(Point);
		}

		// Token: 0x0600259D RID: 9629 RVA: 0x001083B0 File Offset: 0x001069B0
		internal static Point3D GetZeroValuePoint3D(Point3D baseValue)
		{
			return default(Point3D);
		}

		// Token: 0x0600259E RID: 9630 RVA: 0x001083C6 File Offset: 0x001069C6
		internal static Quaternion GetZeroValueQuaternion(Quaternion baseValue)
		{
			return Quaternion.Identity;
		}

		// Token: 0x0600259F RID: 9631 RVA: 0x001083CD File Offset: 0x001069CD
		internal static float GetZeroValueSingle(float baseValue)
		{
			return 0f;
		}

		// Token: 0x060025A0 RID: 9632 RVA: 0x001083D4 File Offset: 0x001069D4
		internal static Size GetZeroValueSize(Size baseValue)
		{
			return default(Size);
		}

		// Token: 0x060025A1 RID: 9633 RVA: 0x001083EC File Offset: 0x001069EC
		internal static Vector GetZeroValueVector(Vector baseValue)
		{
			return default(Vector);
		}

		// Token: 0x060025A2 RID: 9634 RVA: 0x00108404 File Offset: 0x00106A04
		internal static Vector3D GetZeroValueVector3D(Vector3D baseValue)
		{
			return default(Vector3D);
		}

		// Token: 0x060025A3 RID: 9635 RVA: 0x0010841C File Offset: 0x00106A1C
		internal static Rect GetZeroValueRect(Rect baseValue)
		{
			return new Rect(default(Point), default(Vector));
		}

		// Token: 0x060025A4 RID: 9636 RVA: 0x00108440 File Offset: 0x00106A40
		internal static Rotation3D GetZeroValueRotation3D(Rotation3D baseValue)
		{
			return Rotation3D.Identity;
		}

		// Token: 0x060025A5 RID: 9637 RVA: 0x00108447 File Offset: 0x00106A47
		private static bool IsInvalidDouble(double value)
		{
			return double.IsInfinity(value) || DoubleUtil.IsNaN(value);
		}
	}
}
