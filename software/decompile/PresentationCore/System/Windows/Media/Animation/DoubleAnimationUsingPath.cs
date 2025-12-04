using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000774 RID: 1908
	public class DoubleAnimationUsingPath : DoubleAnimationBase
	{
		// Token: 0x17000FB5 RID: 4021
		// (get) Token: 0x0600499A RID: 18842 RVA: 0x0017C84E File Offset: 0x0017AE4E
		// (set) Token: 0x0600499B RID: 18843 RVA: 0x0017C860 File Offset: 0x0017AE60
		public PathGeometry PathGeometry
		{
			get
			{
				return (PathGeometry)base.GetValue(DoubleAnimationUsingPath.PathGeometryProperty);
			}
			set
			{
				base.SetValue(DoubleAnimationUsingPath.PathGeometryProperty, value);
			}
		}

		// Token: 0x17000FB6 RID: 4022
		// (get) Token: 0x0600499C RID: 18844 RVA: 0x0017C86E File Offset: 0x0017AE6E
		// (set) Token: 0x0600499D RID: 18845 RVA: 0x0017C880 File Offset: 0x0017AE80
		public PathAnimationSource Source
		{
			get
			{
				return (PathAnimationSource)base.GetValue(DoubleAnimationUsingPath.SourceProperty);
			}
			set
			{
				base.SetValue(DoubleAnimationUsingPath.SourceProperty, value);
			}
		}

		// Token: 0x0600499E RID: 18846 RVA: 0x0017C893 File Offset: 0x0017AE93
		public new DoubleAnimationUsingPath Clone()
		{
			return (DoubleAnimationUsingPath)base.Clone();
		}

		// Token: 0x0600499F RID: 18847 RVA: 0x0017C8A0 File Offset: 0x0017AEA0
		protected override Freezable CreateInstanceCore()
		{
			return new DoubleAnimationUsingPath();
		}

		// Token: 0x060049A0 RID: 18848 RVA: 0x0017C8A7 File Offset: 0x0017AEA7
		protected override void OnChanged()
		{
			this._isValid = false;
			base.OnChanged();
		}

		// Token: 0x060049A1 RID: 18849 RVA: 0x0017C8B8 File Offset: 0x0017AEB8
		protected override double GetCurrentValueCore(double defaultOriginValue, double defaultDestinationValue, AnimationClock animationClock)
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
			double num = 0.0;
			Point point;
			Point point2;
			pathGeometry.GetPointAtFractionLength(animationClock.CurrentProgress.Value, out point, out point2);
			switch (this.Source)
			{
			case PathAnimationSource.X:
				num = point.X;
				break;
			case PathAnimationSource.Y:
				num = point.Y;
				break;
			case PathAnimationSource.Angle:
				num = DoubleAnimationUsingPath.CalculateAngleFromTangentVector(point2.X, point2.Y);
				break;
			}
			double num2 = (double)(animationClock.CurrentIteration - 1).Value;
			if (this.IsCumulative && num2 > 0.0)
			{
				num += this._accumulatingValue * num2;
			}
			if (this.IsAdditive)
			{
				return defaultOriginValue + num;
			}
			return num;
		}

		// Token: 0x17000FB7 RID: 4023
		// (get) Token: 0x060049A2 RID: 18850 RVA: 0x0017C9AC File Offset: 0x0017AFAC
		// (set) Token: 0x060049A3 RID: 18851 RVA: 0x0017C9BE File Offset: 0x0017AFBE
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

		// Token: 0x17000FB8 RID: 4024
		// (get) Token: 0x060049A4 RID: 18852 RVA: 0x0017C9CC File Offset: 0x0017AFCC
		// (set) Token: 0x060049A5 RID: 18853 RVA: 0x0017C9DE File Offset: 0x0017AFDE
		public bool IsCumulative
		{
			get
			{
				return (bool)base.GetValue(AnimationTimeline.IsCumulativeProperty);
			}
			set
			{
				base.SetValue(AnimationTimeline.IsCumulativeProperty, value);
			}
		}

		// Token: 0x060049A6 RID: 18854 RVA: 0x0017C9EC File Offset: 0x0017AFEC
		private void Validate()
		{
			if (this.IsCumulative)
			{
				PathGeometry pathGeometry = this.PathGeometry;
				Point point;
				Point point2;
				pathGeometry.GetPointAtFractionLength(0.0, out point, out point2);
				Point point3;
				Point point4;
				pathGeometry.GetPointAtFractionLength(1.0, out point3, out point4);
				switch (this.Source)
				{
				case PathAnimationSource.X:
					this._accumulatingValue = point3.X - point.X;
					break;
				case PathAnimationSource.Y:
					this._accumulatingValue = point3.Y - point.Y;
					break;
				case PathAnimationSource.Angle:
					this._accumulatingValue = DoubleAnimationUsingPath.CalculateAngleFromTangentVector(point4.X, point4.Y) - DoubleAnimationUsingPath.CalculateAngleFromTangentVector(point2.X, point2.Y);
					break;
				}
			}
			this._isValid = true;
		}

		// Token: 0x060049A7 RID: 18855 RVA: 0x0017CAB0 File Offset: 0x0017B0B0
		internal static double CalculateAngleFromTangentVector(double x, double y)
		{
			double num = Math.Acos(x) * 57.29577951308232;
			if (y < 0.0)
			{
				num = 360.0 - num;
			}
			return num;
		}

		// Token: 0x04002D93 RID: 11667
		private bool _isValid;

		// Token: 0x04002D94 RID: 11668
		private double _accumulatingValue;

		// Token: 0x04002D95 RID: 11669
		public static readonly DependencyProperty PathGeometryProperty = DependencyProperty.Register("PathGeometry", typeof(PathGeometry), typeof(DoubleAnimationUsingPath), new PropertyMetadata(null));

		// Token: 0x04002D96 RID: 11670
		public static readonly DependencyProperty SourceProperty = DependencyProperty.Register("Source", typeof(PathAnimationSource), typeof(DoubleAnimationUsingPath), new PropertyMetadata(PathAnimationSource.X));
	}
}
