using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Media;
using MS.Internal.PresentationCore;

namespace MS.Internal.Media
{
	// Token: 0x02000126 RID: 294
	internal class ParserStreamGeometryContext : StreamGeometryContext
	{
		// Token: 0x06000F2E RID: 3886 RVA: 0x000ACFFA File Offset: 0x000AB5FA
		internal ParserStreamGeometryContext(BinaryWriter bw)
		{
			this._bw = bw;
		}

		// Token: 0x06000F2F RID: 3887 RVA: 0x000AD010 File Offset: 0x000AB610
		internal void SetFillRule(FillRule fillRule)
		{
			bool @bool = ParserStreamGeometryContext.FillRuleToBool(fillRule);
			byte value = ParserStreamGeometryContext.PackByte(ParserStreamGeometryContext.ParserGeometryContextOpCodes.FillRule, @bool, false);
			this._bw.Write(value);
		}

		// Token: 0x06000F30 RID: 3888 RVA: 0x000AD03A File Offset: 0x000AB63A
		public override void BeginFigure(Point startPoint, bool isFilled, bool isClosed)
		{
			this.FinishFigure();
			this._startPoint = startPoint;
			this._isFilled = isFilled;
			this._isClosed = isClosed;
			this._figureStreamPosition = this.CurrentStreamPosition;
			this.SerializePointAndTwoBools(ParserStreamGeometryContext.ParserGeometryContextOpCodes.BeginFigure, startPoint, isFilled, isClosed);
		}

		// Token: 0x06000F31 RID: 3889 RVA: 0x000AD06D File Offset: 0x000AB66D
		public override void LineTo(Point point, bool isStroked, bool isSmoothJoin)
		{
			this.SerializePointAndTwoBools(ParserStreamGeometryContext.ParserGeometryContextOpCodes.LineTo, point, isStroked, isSmoothJoin);
		}

		// Token: 0x06000F32 RID: 3890 RVA: 0x000AD079 File Offset: 0x000AB679
		public override void QuadraticBezierTo(Point point1, Point point2, bool isStroked, bool isSmoothJoin)
		{
			this.SerializePointAndTwoBools(ParserStreamGeometryContext.ParserGeometryContextOpCodes.QuadraticBezierTo, point1, isStroked, isSmoothJoin);
			XamlSerializationHelper.WriteDouble(this._bw, point2.X);
			XamlSerializationHelper.WriteDouble(this._bw, point2.Y);
		}

		// Token: 0x06000F33 RID: 3891 RVA: 0x000AD0AC File Offset: 0x000AB6AC
		public override void BezierTo(Point point1, Point point2, Point point3, bool isStroked, bool isSmoothJoin)
		{
			this.SerializePointAndTwoBools(ParserStreamGeometryContext.ParserGeometryContextOpCodes.BezierTo, point1, isStroked, isSmoothJoin);
			XamlSerializationHelper.WriteDouble(this._bw, point2.X);
			XamlSerializationHelper.WriteDouble(this._bw, point2.Y);
			XamlSerializationHelper.WriteDouble(this._bw, point3.X);
			XamlSerializationHelper.WriteDouble(this._bw, point3.Y);
		}

		// Token: 0x06000F34 RID: 3892 RVA: 0x000AD10D File Offset: 0x000AB70D
		public override void PolyLineTo(IList<Point> points, bool isStroked, bool isSmoothJoin)
		{
			this.SerializeListOfPointsAndTwoBools(ParserStreamGeometryContext.ParserGeometryContextOpCodes.PolyLineTo, points, isStroked, isSmoothJoin);
		}

		// Token: 0x06000F35 RID: 3893 RVA: 0x000AD119 File Offset: 0x000AB719
		public override void PolyQuadraticBezierTo(IList<Point> points, bool isStroked, bool isSmoothJoin)
		{
			this.SerializeListOfPointsAndTwoBools(ParserStreamGeometryContext.ParserGeometryContextOpCodes.PolyQuadraticBezierTo, points, isStroked, isSmoothJoin);
		}

		// Token: 0x06000F36 RID: 3894 RVA: 0x000AD125 File Offset: 0x000AB725
		public override void PolyBezierTo(IList<Point> points, bool isStroked, bool isSmoothJoin)
		{
			this.SerializeListOfPointsAndTwoBools(ParserStreamGeometryContext.ParserGeometryContextOpCodes.PolyBezierTo, points, isStroked, isSmoothJoin);
		}

		// Token: 0x06000F37 RID: 3895 RVA: 0x000AD134 File Offset: 0x000AB734
		public override void ArcTo(Point point, Size size, double rotationAngle, bool isLargeArc, SweepDirection sweepDirection, bool isStroked, bool isSmoothJoin)
		{
			this.SerializePointAndTwoBools(ParserStreamGeometryContext.ParserGeometryContextOpCodes.ArcTo, point, isStroked, isSmoothJoin);
			byte b = 0;
			if (isLargeArc)
			{
				b = 15;
			}
			if (ParserStreamGeometryContext.SweepToBool(sweepDirection))
			{
				b |= 240;
			}
			this._bw.Write(b);
			XamlSerializationHelper.WriteDouble(this._bw, size.Width);
			XamlSerializationHelper.WriteDouble(this._bw, size.Height);
			XamlSerializationHelper.WriteDouble(this._bw, rotationAngle);
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000F38 RID: 3896 RVA: 0x000AD1A4 File Offset: 0x000AB7A4
		internal bool FigurePending
		{
			get
			{
				return this._figureStreamPosition > -1;
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000F39 RID: 3897 RVA: 0x000AD1AF File Offset: 0x000AB7AF
		internal int CurrentStreamPosition
		{
			get
			{
				return checked((int)this._bw.Seek(0, SeekOrigin.Current));
			}
		}

		// Token: 0x06000F3A RID: 3898 RVA: 0x000AD1C0 File Offset: 0x000AB7C0
		internal void FinishFigure()
		{
			if (this.FigurePending)
			{
				int currentStreamPosition = this.CurrentStreamPosition;
				this._bw.Seek(this._figureStreamPosition, SeekOrigin.Begin);
				this.SerializePointAndTwoBools(ParserStreamGeometryContext.ParserGeometryContextOpCodes.BeginFigure, this._startPoint, this._isFilled, this._isClosed);
				this._bw.Seek(currentStreamPosition, SeekOrigin.Begin);
			}
		}

		// Token: 0x06000F3B RID: 3899 RVA: 0x00087B63 File Offset: 0x00086163
		internal override void DisposeCore()
		{
		}

		// Token: 0x06000F3C RID: 3900 RVA: 0x000AD216 File Offset: 0x000AB816
		internal override void SetClosedState(bool closed)
		{
			this._isClosed = closed;
		}

		// Token: 0x06000F3D RID: 3901 RVA: 0x000AD21F File Offset: 0x000AB81F
		internal void MarkEOF()
		{
			this.FinishFigure();
			this._bw.Write(8);
		}

		// Token: 0x06000F3E RID: 3902 RVA: 0x000AD234 File Offset: 0x000AB834
		internal static void Deserialize(BinaryReader br, StreamGeometryContext sc, StreamGeometry geometry)
		{
			bool flag = false;
			while (!flag)
			{
				byte b = br.ReadByte();
				switch (ParserStreamGeometryContext.UnPackOpCode(b))
				{
				case ParserStreamGeometryContext.ParserGeometryContextOpCodes.BeginFigure:
					ParserStreamGeometryContext.DeserializeBeginFigure(br, b, sc);
					break;
				case ParserStreamGeometryContext.ParserGeometryContextOpCodes.LineTo:
					ParserStreamGeometryContext.DeserializeLineTo(br, b, sc);
					break;
				case ParserStreamGeometryContext.ParserGeometryContextOpCodes.QuadraticBezierTo:
					ParserStreamGeometryContext.DeserializeQuadraticBezierTo(br, b, sc);
					break;
				case ParserStreamGeometryContext.ParserGeometryContextOpCodes.BezierTo:
					ParserStreamGeometryContext.DeserializeBezierTo(br, b, sc);
					break;
				case ParserStreamGeometryContext.ParserGeometryContextOpCodes.PolyLineTo:
					ParserStreamGeometryContext.DeserializePolyLineTo(br, b, sc);
					break;
				case ParserStreamGeometryContext.ParserGeometryContextOpCodes.PolyQuadraticBezierTo:
					ParserStreamGeometryContext.DeserializePolyQuadraticBezierTo(br, b, sc);
					break;
				case ParserStreamGeometryContext.ParserGeometryContextOpCodes.PolyBezierTo:
					ParserStreamGeometryContext.DeserializePolyBezierTo(br, b, sc);
					break;
				case ParserStreamGeometryContext.ParserGeometryContextOpCodes.ArcTo:
					ParserStreamGeometryContext.DeserializeArcTo(br, b, sc);
					break;
				case ParserStreamGeometryContext.ParserGeometryContextOpCodes.Closed:
					flag = true;
					break;
				case ParserStreamGeometryContext.ParserGeometryContextOpCodes.FillRule:
					ParserStreamGeometryContext.DeserializeFillRule(br, b, geometry);
					break;
				}
			}
		}

		// Token: 0x06000F3F RID: 3903 RVA: 0x000AD2E8 File Offset: 0x000AB8E8
		private static void DeserializeFillRule(BinaryReader br, byte firstByte, StreamGeometry geometry)
		{
			bool value;
			bool flag;
			ParserStreamGeometryContext.UnPackBools(firstByte, out value, out flag);
			FillRule fillRule = ParserStreamGeometryContext.BoolToFillRule(value);
			geometry.FillRule = fillRule;
		}

		// Token: 0x06000F40 RID: 3904 RVA: 0x000AD310 File Offset: 0x000AB910
		private static void DeserializeBeginFigure(BinaryReader br, byte firstByte, StreamGeometryContext sc)
		{
			Point startPoint;
			bool isFilled;
			bool isClosed;
			ParserStreamGeometryContext.DeserializePointAndTwoBools(br, firstByte, out startPoint, out isFilled, out isClosed);
			sc.BeginFigure(startPoint, isFilled, isClosed);
		}

		// Token: 0x06000F41 RID: 3905 RVA: 0x000AD334 File Offset: 0x000AB934
		private static void DeserializeLineTo(BinaryReader br, byte firstByte, StreamGeometryContext sc)
		{
			Point point;
			bool isStroked;
			bool isSmoothJoin;
			ParserStreamGeometryContext.DeserializePointAndTwoBools(br, firstByte, out point, out isStroked, out isSmoothJoin);
			sc.LineTo(point, isStroked, isSmoothJoin);
		}

		// Token: 0x06000F42 RID: 3906 RVA: 0x000AD358 File Offset: 0x000AB958
		private static void DeserializeQuadraticBezierTo(BinaryReader br, byte firstByte, StreamGeometryContext sc)
		{
			Point point = default(Point);
			Point point2;
			bool isStroked;
			bool isSmoothJoin;
			ParserStreamGeometryContext.DeserializePointAndTwoBools(br, firstByte, out point2, out isStroked, out isSmoothJoin);
			point.X = XamlSerializationHelper.ReadDouble(br);
			point.Y = XamlSerializationHelper.ReadDouble(br);
			sc.QuadraticBezierTo(point2, point, isStroked, isSmoothJoin);
		}

		// Token: 0x06000F43 RID: 3907 RVA: 0x000AD3A0 File Offset: 0x000AB9A0
		private static void DeserializeBezierTo(BinaryReader br, byte firstByte, StreamGeometryContext sc)
		{
			Point point = default(Point);
			Point point2 = default(Point);
			Point point3;
			bool isStroked;
			bool isSmoothJoin;
			ParserStreamGeometryContext.DeserializePointAndTwoBools(br, firstByte, out point3, out isStroked, out isSmoothJoin);
			point.X = XamlSerializationHelper.ReadDouble(br);
			point.Y = XamlSerializationHelper.ReadDouble(br);
			point2.X = XamlSerializationHelper.ReadDouble(br);
			point2.Y = XamlSerializationHelper.ReadDouble(br);
			sc.BezierTo(point3, point, point2, isStroked, isSmoothJoin);
		}

		// Token: 0x06000F44 RID: 3908 RVA: 0x000AD40C File Offset: 0x000ABA0C
		private static void DeserializePolyLineTo(BinaryReader br, byte firstByte, StreamGeometryContext sc)
		{
			bool isStroked;
			bool isSmoothJoin;
			IList<Point> points = ParserStreamGeometryContext.DeserializeListOfPointsAndTwoBools(br, firstByte, out isStroked, out isSmoothJoin);
			sc.PolyLineTo(points, isStroked, isSmoothJoin);
		}

		// Token: 0x06000F45 RID: 3909 RVA: 0x000AD430 File Offset: 0x000ABA30
		private static void DeserializePolyQuadraticBezierTo(BinaryReader br, byte firstByte, StreamGeometryContext sc)
		{
			bool isStroked;
			bool isSmoothJoin;
			IList<Point> points = ParserStreamGeometryContext.DeserializeListOfPointsAndTwoBools(br, firstByte, out isStroked, out isSmoothJoin);
			sc.PolyQuadraticBezierTo(points, isStroked, isSmoothJoin);
		}

		// Token: 0x06000F46 RID: 3910 RVA: 0x000AD454 File Offset: 0x000ABA54
		private static void DeserializePolyBezierTo(BinaryReader br, byte firstByte, StreamGeometryContext sc)
		{
			bool isStroked;
			bool isSmoothJoin;
			IList<Point> points = ParserStreamGeometryContext.DeserializeListOfPointsAndTwoBools(br, firstByte, out isStroked, out isSmoothJoin);
			sc.PolyBezierTo(points, isStroked, isSmoothJoin);
		}

		// Token: 0x06000F47 RID: 3911 RVA: 0x000AD478 File Offset: 0x000ABA78
		private static void DeserializeArcTo(BinaryReader br, byte firstByte, StreamGeometryContext sc)
		{
			Size size = default(Size);
			Point point;
			bool isStroked;
			bool isSmoothJoin;
			ParserStreamGeometryContext.DeserializePointAndTwoBools(br, firstByte, out point, out isStroked, out isSmoothJoin);
			byte b = br.ReadByte();
			bool isLargeArc = (b & 15) > 0;
			SweepDirection sweepDirection = ParserStreamGeometryContext.BoolToSweep((b & 240) > 0);
			size.Width = XamlSerializationHelper.ReadDouble(br);
			size.Height = XamlSerializationHelper.ReadDouble(br);
			double rotationAngle = XamlSerializationHelper.ReadDouble(br);
			sc.ArcTo(point, size, rotationAngle, isLargeArc, sweepDirection, isStroked, isSmoothJoin);
		}

		// Token: 0x06000F48 RID: 3912 RVA: 0x000AD4EA File Offset: 0x000ABAEA
		private static void UnPackBools(byte packedByte, out bool bool1, out bool bool2)
		{
			bool1 = ((packedByte & 16) > 0);
			bool2 = ((packedByte & 32) > 0);
		}

		// Token: 0x06000F49 RID: 3913 RVA: 0x000AD4FE File Offset: 0x000ABAFE
		private static void UnPackBools(byte packedByte, out bool bool1, out bool bool2, out bool bool3, out bool bool4)
		{
			bool1 = ((packedByte & 16) > 0);
			bool2 = ((packedByte & 32) > 0);
			bool3 = ((packedByte & 64) > 0);
			bool4 = ((packedByte & 128) > 0);
		}

		// Token: 0x06000F4A RID: 3914 RVA: 0x000AD528 File Offset: 0x000ABB28
		private static ParserStreamGeometryContext.ParserGeometryContextOpCodes UnPackOpCode(byte packedByte)
		{
			return (ParserStreamGeometryContext.ParserGeometryContextOpCodes)(packedByte & 15);
		}

		// Token: 0x06000F4B RID: 3915 RVA: 0x000AD530 File Offset: 0x000ABB30
		private static IList<Point> DeserializeListOfPointsAndTwoBools(BinaryReader br, byte firstByte, out bool bool1, out bool bool2)
		{
			ParserStreamGeometryContext.UnPackBools(firstByte, out bool1, out bool2);
			int num = br.ReadInt32();
			IList<Point> list = new List<Point>(num);
			for (int i = 0; i < num; i++)
			{
				Point item = new Point(XamlSerializationHelper.ReadDouble(br), XamlSerializationHelper.ReadDouble(br));
				list.Add(item);
			}
			return list;
		}

		// Token: 0x06000F4C RID: 3916 RVA: 0x000AD57C File Offset: 0x000ABB7C
		private static void DeserializePointAndTwoBools(BinaryReader br, byte firstByte, out Point point, out bool bool1, out bool bool2)
		{
			bool isScaledInt = false;
			bool isScaledInt2 = false;
			ParserStreamGeometryContext.UnPackBools(firstByte, out bool1, out bool2, out isScaledInt, out isScaledInt2);
			point = new Point(ParserStreamGeometryContext.DeserializeDouble(br, isScaledInt), ParserStreamGeometryContext.DeserializeDouble(br, isScaledInt2));
		}

		// Token: 0x06000F4D RID: 3917 RVA: 0x000AD5B3 File Offset: 0x000ABBB3
		private static double DeserializeDouble(BinaryReader br, bool isScaledInt)
		{
			if (isScaledInt)
			{
				return XamlSerializationHelper.ReadScaledInteger(br);
			}
			return XamlSerializationHelper.ReadDouble(br);
		}

		// Token: 0x06000F4E RID: 3918 RVA: 0x000AD5C5 File Offset: 0x000ABBC5
		private static SweepDirection BoolToSweep(bool value)
		{
			if (!value)
			{
				return SweepDirection.Counterclockwise;
			}
			return SweepDirection.Clockwise;
		}

		// Token: 0x06000F4F RID: 3919 RVA: 0x000AD5C5 File Offset: 0x000ABBC5
		private static bool SweepToBool(SweepDirection sweep)
		{
			return sweep != SweepDirection.Counterclockwise;
		}

		// Token: 0x06000F50 RID: 3920 RVA: 0x000AD5C5 File Offset: 0x000ABBC5
		private static FillRule BoolToFillRule(bool value)
		{
			if (!value)
			{
				return FillRule.EvenOdd;
			}
			return FillRule.Nonzero;
		}

		// Token: 0x06000F51 RID: 3921 RVA: 0x000AD5C5 File Offset: 0x000ABBC5
		private static bool FillRuleToBool(FillRule fill)
		{
			return fill != FillRule.EvenOdd;
		}

		// Token: 0x06000F52 RID: 3922 RVA: 0x000AD5D0 File Offset: 0x000ABBD0
		private void SerializePointAndTwoBools(ParserStreamGeometryContext.ParserGeometryContextOpCodes opCode, Point point, bool bool1, bool bool2)
		{
			int scaledIntValue = 0;
			int scaledIntValue2 = 0;
			bool flag = XamlSerializationHelper.CanConvertToInteger(point.X, ref scaledIntValue);
			bool flag2 = XamlSerializationHelper.CanConvertToInteger(point.Y, ref scaledIntValue2);
			this._bw.Write(ParserStreamGeometryContext.PackByte(opCode, bool1, bool2, flag, flag2));
			this.SerializeDouble(point.X, flag, scaledIntValue);
			this.SerializeDouble(point.Y, flag2, scaledIntValue2);
		}

		// Token: 0x06000F53 RID: 3923 RVA: 0x000AD634 File Offset: 0x000ABC34
		private void SerializeListOfPointsAndTwoBools(ParserStreamGeometryContext.ParserGeometryContextOpCodes opCode, IList<Point> points, bool bool1, bool bool2)
		{
			byte value = ParserStreamGeometryContext.PackByte(opCode, bool1, bool2);
			this._bw.Write(value);
			this._bw.Write(points.Count);
			for (int i = 0; i < points.Count; i++)
			{
				XamlSerializationHelper.WriteDouble(this._bw, points[i].X);
				XamlSerializationHelper.WriteDouble(this._bw, points[i].Y);
			}
		}

		// Token: 0x06000F54 RID: 3924 RVA: 0x000AD6AD File Offset: 0x000ABCAD
		private void SerializeDouble(double value, bool isScaledInt, int scaledIntValue)
		{
			if (isScaledInt)
			{
				this._bw.Write(scaledIntValue);
				return;
			}
			XamlSerializationHelper.WriteDouble(this._bw, value);
		}

		// Token: 0x06000F55 RID: 3925 RVA: 0x000AD6CB File Offset: 0x000ABCCB
		private static byte PackByte(ParserStreamGeometryContext.ParserGeometryContextOpCodes opCode, bool bool1, bool bool2)
		{
			return ParserStreamGeometryContext.PackByte(opCode, bool1, bool2, false, false);
		}

		// Token: 0x06000F56 RID: 3926 RVA: 0x000AD6D8 File Offset: 0x000ABCD8
		private static byte PackByte(ParserStreamGeometryContext.ParserGeometryContextOpCodes opCode, bool bool1, bool bool2, bool bool3, bool bool4)
		{
			byte b = (byte)opCode;
			if (b >= 16)
			{
				throw new ArgumentException(SR.Get("UnknownPathOperationType"));
			}
			if (bool1)
			{
				b |= 16;
			}
			if (bool2)
			{
				b |= 32;
			}
			if (bool3)
			{
				b |= 64;
			}
			if (bool4)
			{
				b |= 128;
			}
			return b;
		}

		// Token: 0x04000B31 RID: 2865
		private const byte HighNibble = 240;

		// Token: 0x04000B32 RID: 2866
		private const byte LowNibble = 15;

		// Token: 0x04000B33 RID: 2867
		private const byte SetBool1 = 16;

		// Token: 0x04000B34 RID: 2868
		private const byte SetBool2 = 32;

		// Token: 0x04000B35 RID: 2869
		private const byte SetBool3 = 64;

		// Token: 0x04000B36 RID: 2870
		private const byte SetBool4 = 128;

		// Token: 0x04000B37 RID: 2871
		private BinaryWriter _bw;

		// Token: 0x04000B38 RID: 2872
		private Point _startPoint;

		// Token: 0x04000B39 RID: 2873
		private bool _isClosed;

		// Token: 0x04000B3A RID: 2874
		private bool _isFilled;

		// Token: 0x04000B3B RID: 2875
		private int _figureStreamPosition = -1;

		// Token: 0x020001DE RID: 478
		private enum ParserGeometryContextOpCodes : byte
		{
			// Token: 0x04000E69 RID: 3689
			BeginFigure,
			// Token: 0x04000E6A RID: 3690
			LineTo,
			// Token: 0x04000E6B RID: 3691
			QuadraticBezierTo,
			// Token: 0x04000E6C RID: 3692
			BezierTo,
			// Token: 0x04000E6D RID: 3693
			PolyLineTo,
			// Token: 0x04000E6E RID: 3694
			PolyQuadraticBezierTo,
			// Token: 0x04000E6F RID: 3695
			PolyBezierTo,
			// Token: 0x04000E70 RID: 3696
			ArcTo,
			// Token: 0x04000E71 RID: 3697
			Closed,
			// Token: 0x04000E72 RID: 3698
			FillRule
		}
	}
}
