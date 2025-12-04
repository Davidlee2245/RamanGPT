using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;
using MS.Internal;
using MS.Internal.KnownBoxes;

namespace System.Windows.Media
{
	// Token: 0x020005CD RID: 1485
	public sealed class ArcSegment : PathSegment
	{
		// Token: 0x06003B50 RID: 15184 RVA: 0x00152C1B File Offset: 0x0015121B
		public ArcSegment()
		{
		}

		// Token: 0x06003B51 RID: 15185 RVA: 0x00152C23 File Offset: 0x00151223
		public ArcSegment(Point point, Size size, double rotationAngle, bool isLargeArc, SweepDirection sweepDirection, bool isStroked)
		{
			this.Size = size;
			this.RotationAngle = rotationAngle;
			this.IsLargeArc = isLargeArc;
			this.SweepDirection = sweepDirection;
			this.Point = point;
			base.IsStroked = isStroked;
		}

		// Token: 0x06003B52 RID: 15186 RVA: 0x00152C58 File Offset: 0x00151258
		internal unsafe override void AddToFigure(Matrix matrix, PathFigure figure, ref Point current)
		{
			Point point = this.Point;
			if (matrix.IsIdentity)
			{
				figure.Segments.Add(this);
				return;
			}
			Point* ptr = stackalloc Point[checked(unchecked((UIntPtr)12) * (UIntPtr)sizeof(Point))];
			Size size = this.Size;
			double rotationAngle = this.RotationAngle;
			MilMatrix3x2D milMatrix3x2D = CompositionResourceManager.MatrixToMilMatrix3x2D(ref matrix);
			int num;
			MilCoreApi.MilUtility_ArcToBezier(current, size, rotationAngle, this.IsLargeArc, this.SweepDirection, point, &milMatrix3x2D, ptr, out num);
			Invariant.Assert(num <= 4);
			num = Math.Min(num, 4);
			bool isStroked = base.IsStroked;
			bool isSmoothJoin = base.IsSmoothJoin;
			if (num > 0)
			{
				for (int i = 0; i < num; i++)
				{
					figure.Segments.Add(new BezierSegment(ptr[3 * i], ptr[3 * i + 1], ptr[3 * i + 2], isStroked, i < num - 1 || isSmoothJoin));
				}
			}
			else if (num == 0)
			{
				figure.Segments.Add(new LineSegment(*ptr, isStroked, isSmoothJoin));
			}
			current = point;
		}

		// Token: 0x06003B53 RID: 15187 RVA: 0x00152D7F File Offset: 0x0015137F
		internal override void SerializeData(StreamGeometryContext ctx)
		{
			ctx.ArcTo(this.Point, this.Size, this.RotationAngle, this.IsLargeArc, this.SweepDirection, base.IsStroked, base.IsSmoothJoin);
		}

		// Token: 0x06003B54 RID: 15188 RVA: 0x00087B3A File Offset: 0x0008613A
		internal override bool IsCurved()
		{
			return true;
		}

		// Token: 0x06003B55 RID: 15189 RVA: 0x00152DB4 File Offset: 0x001513B4
		internal override string ConvertToString(string format, IFormatProvider provider)
		{
			char numericListSeparator = TokenizerHelper.GetNumericListSeparator(provider);
			return string.Format(provider, string.Concat(new string[]
			{
				"A{1:",
				format,
				"}{0}{2:",
				format,
				"}{0}{3}{0}{4}{0}{5:",
				format,
				"}"
			}), new object[]
			{
				numericListSeparator,
				this.Size,
				this.RotationAngle,
				this.IsLargeArc ? "1" : "0",
				(this.SweepDirection == SweepDirection.Clockwise) ? "1" : "0",
				this.Point
			});
		}

		// Token: 0x17000D0E RID: 3342
		// (get) Token: 0x06003B56 RID: 15190 RVA: 0x00152E6D File Offset: 0x0015146D
		internal override int EffectiveValuesInitialSize
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x06003B57 RID: 15191 RVA: 0x00152E70 File Offset: 0x00151470
		private static object CoerceSize(DependencyObject d, object value)
		{
			if (((Size)value).IsEmpty)
			{
				return new Size(0.0, 0.0);
			}
			return value;
		}

		// Token: 0x06003B58 RID: 15192 RVA: 0x00152EAB File Offset: 0x001514AB
		public new ArcSegment Clone()
		{
			return (ArcSegment)base.Clone();
		}

		// Token: 0x06003B59 RID: 15193 RVA: 0x00152EB8 File Offset: 0x001514B8
		public new ArcSegment CloneCurrentValue()
		{
			return (ArcSegment)base.CloneCurrentValue();
		}

		// Token: 0x17000D0F RID: 3343
		// (get) Token: 0x06003B5A RID: 15194 RVA: 0x00152EC5 File Offset: 0x001514C5
		// (set) Token: 0x06003B5B RID: 15195 RVA: 0x00152ED7 File Offset: 0x001514D7
		public Point Point
		{
			get
			{
				return (Point)base.GetValue(ArcSegment.PointProperty);
			}
			set
			{
				base.SetValueInternal(ArcSegment.PointProperty, value);
			}
		}

		// Token: 0x17000D10 RID: 3344
		// (get) Token: 0x06003B5C RID: 15196 RVA: 0x00152EEA File Offset: 0x001514EA
		// (set) Token: 0x06003B5D RID: 15197 RVA: 0x00152EFC File Offset: 0x001514FC
		public Size Size
		{
			get
			{
				return (Size)base.GetValue(ArcSegment.SizeProperty);
			}
			set
			{
				base.SetValueInternal(ArcSegment.SizeProperty, value);
			}
		}

		// Token: 0x17000D11 RID: 3345
		// (get) Token: 0x06003B5E RID: 15198 RVA: 0x00152F0F File Offset: 0x0015150F
		// (set) Token: 0x06003B5F RID: 15199 RVA: 0x00152F21 File Offset: 0x00151521
		public double RotationAngle
		{
			get
			{
				return (double)base.GetValue(ArcSegment.RotationAngleProperty);
			}
			set
			{
				base.SetValueInternal(ArcSegment.RotationAngleProperty, value);
			}
		}

		// Token: 0x17000D12 RID: 3346
		// (get) Token: 0x06003B60 RID: 15200 RVA: 0x00152F34 File Offset: 0x00151534
		// (set) Token: 0x06003B61 RID: 15201 RVA: 0x00152F46 File Offset: 0x00151546
		public bool IsLargeArc
		{
			get
			{
				return (bool)base.GetValue(ArcSegment.IsLargeArcProperty);
			}
			set
			{
				base.SetValueInternal(ArcSegment.IsLargeArcProperty, BooleanBoxes.Box(value));
			}
		}

		// Token: 0x17000D13 RID: 3347
		// (get) Token: 0x06003B62 RID: 15202 RVA: 0x00152F59 File Offset: 0x00151559
		// (set) Token: 0x06003B63 RID: 15203 RVA: 0x00152F6B File Offset: 0x0015156B
		public SweepDirection SweepDirection
		{
			get
			{
				return (SweepDirection)base.GetValue(ArcSegment.SweepDirectionProperty);
			}
			set
			{
				base.SetValueInternal(ArcSegment.SweepDirectionProperty, value);
			}
		}

		// Token: 0x06003B64 RID: 15204 RVA: 0x00152F7E File Offset: 0x0015157E
		protected override Freezable CreateInstanceCore()
		{
			return new ArcSegment();
		}

		// Token: 0x06003B65 RID: 15205 RVA: 0x00152F88 File Offset: 0x00151588
		static ArcSegment()
		{
			Type typeFromHandle = typeof(ArcSegment);
			ArcSegment.PointProperty = Animatable.RegisterProperty("Point", typeof(Point), typeFromHandle, default(Point), null, null, false, null);
			ArcSegment.SizeProperty = Animatable.RegisterProperty("Size", typeof(Size), typeFromHandle, default(Size), null, null, false, new CoerceValueCallback(ArcSegment.CoerceSize));
			ArcSegment.RotationAngleProperty = Animatable.RegisterProperty("RotationAngle", typeof(double), typeFromHandle, 0.0, null, null, false, null);
			ArcSegment.IsLargeArcProperty = Animatable.RegisterProperty("IsLargeArc", typeof(bool), typeFromHandle, false, null, null, false, null);
			ArcSegment.SweepDirectionProperty = Animatable.RegisterProperty("SweepDirection", typeof(SweepDirection), typeFromHandle, SweepDirection.Counterclockwise, null, new ValidateValueCallback(ValidateEnums.IsSweepDirectionValid), false, null);
		}

		// Token: 0x040026B0 RID: 9904
		public static readonly DependencyProperty PointProperty;

		// Token: 0x040026B1 RID: 9905
		public static readonly DependencyProperty SizeProperty;

		// Token: 0x040026B2 RID: 9906
		public static readonly DependencyProperty RotationAngleProperty;

		// Token: 0x040026B3 RID: 9907
		public static readonly DependencyProperty IsLargeArcProperty;

		// Token: 0x040026B4 RID: 9908
		public static readonly DependencyProperty SweepDirectionProperty;

		// Token: 0x040026B5 RID: 9909
		internal static Point s_Point;

		// Token: 0x040026B6 RID: 9910
		internal static Size s_Size;

		// Token: 0x040026B7 RID: 9911
		internal const double c_RotationAngle = 0.0;

		// Token: 0x040026B8 RID: 9912
		internal const bool c_IsLargeArc = false;

		// Token: 0x040026B9 RID: 9913
		internal const SweepDirection c_SweepDirection = SweepDirection.Counterclockwise;
	}
}
