using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000780 RID: 1920
	public class MatrixAnimationUsingPath : MatrixAnimationBase
	{
		// Token: 0x060049E5 RID: 18917 RVA: 0x0017D0CF File Offset: 0x0017B6CF
		public new MatrixAnimationUsingPath Clone()
		{
			return (MatrixAnimationUsingPath)base.Clone();
		}

		// Token: 0x060049E6 RID: 18918 RVA: 0x0017D0DC File Offset: 0x0017B6DC
		protected override Freezable CreateInstanceCore()
		{
			return new MatrixAnimationUsingPath();
		}

		// Token: 0x060049E7 RID: 18919 RVA: 0x0017D0E3 File Offset: 0x0017B6E3
		protected override void OnChanged()
		{
			this._isValid = false;
			base.OnChanged();
		}

		// Token: 0x17000FC6 RID: 4038
		// (get) Token: 0x060049E8 RID: 18920 RVA: 0x0017D0F2 File Offset: 0x0017B6F2
		// (set) Token: 0x060049E9 RID: 18921 RVA: 0x0017D104 File Offset: 0x0017B704
		public bool DoesRotateWithTangent
		{
			get
			{
				return (bool)base.GetValue(MatrixAnimationUsingPath.DoesRotateWithTangentProperty);
			}
			set
			{
				base.SetValue(MatrixAnimationUsingPath.DoesRotateWithTangentProperty, value);
			}
		}

		// Token: 0x17000FC7 RID: 4039
		// (get) Token: 0x060049EA RID: 18922 RVA: 0x0017C9AC File Offset: 0x0017AFAC
		// (set) Token: 0x060049EB RID: 18923 RVA: 0x0017C9BE File Offset: 0x0017AFBE
		public bool IsAdditive
		{
			get
			{
				return (bool)base.GetValue(AnimationTimeline.IsAdditiveProperty);
			}
			set
			{
				base.SetValue(AnimationTimeline.IsAdditiveProperty, value);
			}
		}

		// Token: 0x17000FC8 RID: 4040
		// (get) Token: 0x060049EC RID: 18924 RVA: 0x0017D112 File Offset: 0x0017B712
		// (set) Token: 0x060049ED RID: 18925 RVA: 0x0017D124 File Offset: 0x0017B724
		public bool IsAngleCumulative
		{
			get
			{
				return (bool)base.GetValue(MatrixAnimationUsingPath.IsAngleCumulativeProperty);
			}
			set
			{
				base.SetValue(MatrixAnimationUsingPath.IsAngleCumulativeProperty, value);
			}
		}

		// Token: 0x17000FC9 RID: 4041
		// (get) Token: 0x060049EE RID: 18926 RVA: 0x0017D132 File Offset: 0x0017B732
		// (set) Token: 0x060049EF RID: 18927 RVA: 0x0017D144 File Offset: 0x0017B744
		public bool IsOffsetCumulative
		{
			get
			{
				return (bool)base.GetValue(MatrixAnimationUsingPath.IsOffsetCumulativeProperty);
			}
			set
			{
				base.SetValue(MatrixAnimationUsingPath.IsOffsetCumulativeProperty, value);
			}
		}

		// Token: 0x17000FCA RID: 4042
		// (get) Token: 0x060049F0 RID: 18928 RVA: 0x0017D152 File Offset: 0x0017B752
		// (set) Token: 0x060049F1 RID: 18929 RVA: 0x0017D164 File Offset: 0x0017B764
		public PathGeometry PathGeometry
		{
			get
			{
				return (PathGeometry)base.GetValue(MatrixAnimationUsingPath.PathGeometryProperty);
			}
			set
			{
				base.SetValue(MatrixAnimationUsingPath.PathGeometryProperty, value);
			}
		}

		// Token: 0x060049F2 RID: 18930 RVA: 0x0017D174 File Offset: 0x0017B774
		protected override Matrix GetCurrentValueCore(Matrix defaultOriginValue, Matrix defaultDestinationValue, AnimationClock animationClock)
		{
			PathGeometry pathGeometry = this.PathGeometry;
			if (pathGeometry == null)
			{
				return defaultDestinationValue;
			}
			if (!this._isValid)
			{
				this.Validate();
			}
			Point point;
			Point point2;
			pathGeometry.GetPointAtFractionLength(animationClock.CurrentProgress.Value, out point, out point2);
			double num = 0.0;
			if (this.DoesRotateWithTangent)
			{
				num = DoubleAnimationUsingPath.CalculateAngleFromTangentVector(point2.X, point2.Y);
			}
			Matrix matrix = default(Matrix);
			double num2 = (double)(animationClock.CurrentIteration - 1).Value;
			if (num2 > 0.0)
			{
				if (this.IsOffsetCumulative)
				{
					point += this._accumulatingOffset * num2;
				}
				if (this.DoesRotateWithTangent && this.IsAngleCumulative)
				{
					num += this._accumulatingAngle * num2;
				}
			}
			matrix.Rotate(num);
			matrix.Translate(point.X, point.Y);
			if (this.IsAdditive)
			{
				return Matrix.Multiply(matrix, defaultOriginValue);
			}
			return matrix;
		}

		// Token: 0x060049F3 RID: 18931 RVA: 0x0017D290 File Offset: 0x0017B890
		private void Validate()
		{
			if (this.IsOffsetCumulative || this.IsAngleCumulative)
			{
				PathGeometry pathGeometry = this.PathGeometry;
				Point point;
				Point point2;
				pathGeometry.GetPointAtFractionLength(0.0, out point, out point2);
				Point point3;
				Point point4;
				pathGeometry.GetPointAtFractionLength(1.0, out point3, out point4);
				this._accumulatingAngle = DoubleAnimationUsingPath.CalculateAngleFromTangentVector(point4.X, point4.Y) - DoubleAnimationUsingPath.CalculateAngleFromTangentVector(point2.X, point2.Y);
				this._accumulatingOffset.X = point3.X - point.X;
				this._accumulatingOffset.Y = point3.Y - point.Y;
			}
			this._isValid = true;
		}

		// Token: 0x04002DA3 RID: 11683
		private bool _isValid;

		// Token: 0x04002DA4 RID: 11684
		private Vector _accumulatingOffset;

		// Token: 0x04002DA5 RID: 11685
		private double _accumulatingAngle;

		// Token: 0x04002DA6 RID: 11686
		public static readonly DependencyProperty DoesRotateWithTangentProperty = DependencyProperty.Register("DoesRotateWithTangent", typeof(bool), typeof(MatrixAnimationUsingPath), new PropertyMetadata(false));

		// Token: 0x04002DA7 RID: 11687
		public static readonly DependencyProperty IsAngleCumulativeProperty = DependencyProperty.Register("IsAngleCumulative", typeof(bool), typeof(MatrixAnimationUsingPath), new PropertyMetadata(false));

		// Token: 0x04002DA8 RID: 11688
		public static readonly DependencyProperty IsOffsetCumulativeProperty = DependencyProperty.Register("IsOffsetCumulative", typeof(bool), typeof(MatrixAnimationUsingPath), new PropertyMetadata(false));

		// Token: 0x04002DA9 RID: 11689
		public static readonly DependencyProperty PathGeometryProperty = DependencyProperty.Register("PathGeometry", typeof(PathGeometry), typeof(MatrixAnimationUsingPath), new PropertyMetadata(null));
	}
}
