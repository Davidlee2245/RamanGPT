using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000782 RID: 1922
	public class PointAnimationUsingPath : PointAnimationBase
	{
		// Token: 0x17000FCC RID: 4044
		// (get) Token: 0x060049FC RID: 18940 RVA: 0x0017D48B File Offset: 0x0017BA8B
		// (set) Token: 0x060049FD RID: 18941 RVA: 0x0017D49D File Offset: 0x0017BA9D
		public PathGeometry PathGeometry
		{
			get
			{
				return (PathGeometry)base.GetValue(PointAnimationUsingPath.PathGeometryProperty);
			}
			set
			{
				base.SetValue(PointAnimationUsingPath.PathGeometryProperty, value);
			}
		}

		// Token: 0x060049FE RID: 18942 RVA: 0x0017D4AB File Offset: 0x0017BAAB
		public new PointAnimationUsingPath Clone()
		{
			return (PointAnimationUsingPath)base.Clone();
		}

		// Token: 0x060049FF RID: 18943 RVA: 0x0017D4B8 File Offset: 0x0017BAB8
		protected override Freezable CreateInstanceCore()
		{
			return new PointAnimationUsingPath();
		}

		// Token: 0x06004A00 RID: 18944 RVA: 0x0017D4BF File Offset: 0x0017BABF
		protected override void OnChanged()
		{
			this._isValid = false;
			base.OnChanged();
		}

		// Token: 0x06004A01 RID: 18945 RVA: 0x0017D4D0 File Offset: 0x0017BAD0
		protected override Point GetCurrentValueCore(Point defaultOriginValue, Point defaultDestinationValue, AnimationClock animationClock)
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
			double num = (double)(animationClock.CurrentIteration - 1).Value;
			if (this.IsCumulative && num > 0.0)
			{
				point += this._accumulatingVector * num;
			}
			if (this.IsAdditive)
			{
				return defaultOriginValue + (Vector)point;
			}
			return point;
		}

		// Token: 0x17000FCD RID: 4045
		// (get) Token: 0x06004A02 RID: 18946 RVA: 0x0017C9AC File Offset: 0x0017AFAC
		// (set) Token: 0x06004A03 RID: 18947 RVA: 0x0017C9BE File Offset: 0x0017AFBE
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

		// Token: 0x17000FCE RID: 4046
		// (get) Token: 0x06004A04 RID: 18948 RVA: 0x0017C9CC File Offset: 0x0017AFCC
		// (set) Token: 0x06004A05 RID: 18949 RVA: 0x0017C9DE File Offset: 0x0017AFDE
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

		// Token: 0x06004A06 RID: 18950 RVA: 0x0017D584 File Offset: 0x0017BB84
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
				this._accumulatingVector.X = point3.X - point.X;
				this._accumulatingVector.Y = point3.Y - point.Y;
			}
			this._isValid = true;
		}

		// Token: 0x04002DAA RID: 11690
		private bool _isValid;

		// Token: 0x04002DAB RID: 11691
		private Vector _accumulatingVector;

		// Token: 0x04002DAC RID: 11692
		public static readonly DependencyProperty PathGeometryProperty = DependencyProperty.Register("PathGeometry", typeof(PathGeometry), typeof(PointAnimationUsingPath), new PropertyMetadata(null));
	}
}
