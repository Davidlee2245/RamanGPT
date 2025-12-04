using System;
using System.Collections.Generic;
using System.Windows.Media.Effects;

namespace System.Windows.Media
{
	// Token: 0x0200062E RID: 1582
	internal class HitTestWithPointDrawingContextWalker : HitTestDrawingContextWalker
	{
		// Token: 0x06003F1A RID: 16154 RVA: 0x0015E0B7 File Offset: 0x0015C6B7
		internal HitTestWithPointDrawingContextWalker(Point point)
		{
			this._point = point;
		}

		// Token: 0x17000DCF RID: 3535
		// (get) Token: 0x06003F1B RID: 16155 RVA: 0x0015E0C6 File Offset: 0x0015C6C6
		internal override bool IsHit
		{
			get
			{
				return this._contains;
			}
		}

		// Token: 0x17000DD0 RID: 3536
		// (get) Token: 0x06003F1C RID: 16156 RVA: 0x0015E0CE File Offset: 0x0015C6CE
		internal override IntersectionDetail IntersectionDetail
		{
			get
			{
				if (!this._contains)
				{
					return IntersectionDetail.Empty;
				}
				return IntersectionDetail.FullyInside;
			}
		}

		// Token: 0x06003F1D RID: 16157 RVA: 0x0015E0DC File Offset: 0x0015C6DC
		public override void DrawGeometry(Brush brush, Pen pen, Geometry geometry)
		{
			if (this.IsCurrentLayerNoOp || geometry == null || geometry.IsEmpty())
			{
				return;
			}
			if (brush != null)
			{
				this._contains |= geometry.FillContains(this._point);
			}
			if (pen != null && !this._contains)
			{
				this._contains |= geometry.StrokeContains(pen, this._point);
			}
			if (this._contains)
			{
				base.StopWalking();
			}
		}

		// Token: 0x06003F1E RID: 16158 RVA: 0x0015E14C File Offset: 0x0015C74C
		public override void DrawGlyphRun(Brush foregroundBrush, GlyphRun glyphRun)
		{
			if (!this.IsCurrentLayerNoOp && glyphRun != null)
			{
				Rect rect = glyphRun.ComputeInkBoundingBox();
				if (!rect.IsEmpty)
				{
					rect.Offset((Vector)glyphRun.BaselineOrigin);
					this._contains |= rect.Contains(this._point);
					if (this._contains)
					{
						base.StopWalking();
					}
				}
			}
		}

		// Token: 0x06003F1F RID: 16159 RVA: 0x0015E1AE File Offset: 0x0015C7AE
		public override void PushClip(Geometry clipGeometry)
		{
			if (!this.IsPushNoOp())
			{
				this.PushPointStack(this._point);
				if (clipGeometry != null && !clipGeometry.FillContains(this._point))
				{
					this.IsCurrentLayerNoOp = true;
				}
			}
		}

		// Token: 0x06003F20 RID: 16160 RVA: 0x0015E1DC File Offset: 0x0015C7DC
		public override void PushOpacityMask(Brush brush)
		{
			if (!this.IsPushNoOp())
			{
				this.PushPointStack(this._point);
			}
		}

		// Token: 0x06003F21 RID: 16161 RVA: 0x0015E1DC File Offset: 0x0015C7DC
		public override void PushOpacity(double opacity)
		{
			if (!this.IsPushNoOp())
			{
				this.PushPointStack(this._point);
			}
		}

		// Token: 0x06003F22 RID: 16162 RVA: 0x0015E1F4 File Offset: 0x0015C7F4
		public override void PushTransform(Transform transform)
		{
			if (!this.IsPushNoOp())
			{
				if (transform == null || transform.IsIdentity)
				{
					this.PushPointStack(this._point);
					return;
				}
				Matrix value = transform.Value;
				if (value.HasInverse)
				{
					value.Invert();
					this.PushPointStack(this._point * value);
					return;
				}
				this.IsCurrentLayerNoOp = true;
			}
		}

		// Token: 0x06003F23 RID: 16163 RVA: 0x0015E1DC File Offset: 0x0015C7DC
		public override void PushGuidelineSet(GuidelineSet guidelines)
		{
			if (!this.IsPushNoOp())
			{
				this.PushPointStack(this._point);
			}
		}

		// Token: 0x06003F24 RID: 16164 RVA: 0x0015E1DC File Offset: 0x0015C7DC
		internal override void PushGuidelineY1(double coordinate)
		{
			if (!this.IsPushNoOp())
			{
				this.PushPointStack(this._point);
			}
		}

		// Token: 0x06003F25 RID: 16165 RVA: 0x0015E1DC File Offset: 0x0015C7DC
		internal override void PushGuidelineY2(double leadingCoordinate, double offsetToDrivenCoordinate)
		{
			if (!this.IsPushNoOp())
			{
				this.PushPointStack(this._point);
			}
		}

		// Token: 0x06003F26 RID: 16166 RVA: 0x0015E1DC File Offset: 0x0015C7DC
		[Obsolete("BitmapEffects are deprecated and no longer function.  Consider using Effects where appropriate instead.")]
		public override void PushEffect(BitmapEffect effect, BitmapEffectInput effectInput)
		{
			if (!this.IsPushNoOp())
			{
				this.PushPointStack(this._point);
			}
		}

		// Token: 0x06003F27 RID: 16167 RVA: 0x0015E252 File Offset: 0x0015C852
		public override void Pop()
		{
			if (!this.IsPopNoOp())
			{
				this.PopPointStack();
			}
		}

		// Token: 0x06003F28 RID: 16168 RVA: 0x0015E262 File Offset: 0x0015C862
		private void PushPointStack(Point point)
		{
			if (this._pointStack == null)
			{
				this._pointStack = new Stack<Point>(2);
			}
			this._pointStack.Push(this._point);
			this._point = point;
		}

		// Token: 0x06003F29 RID: 16169 RVA: 0x0015E290 File Offset: 0x0015C890
		private void PopPointStack()
		{
			this._point = this._pointStack.Pop();
		}

		// Token: 0x06003F2A RID: 16170 RVA: 0x0015E2A3 File Offset: 0x0015C8A3
		private bool IsPushNoOp()
		{
			if (this.IsCurrentLayerNoOp)
			{
				this._noOpLayerDepth++;
				return true;
			}
			return false;
		}

		// Token: 0x06003F2B RID: 16171 RVA: 0x0015E2BE File Offset: 0x0015C8BE
		private bool IsPopNoOp()
		{
			if (this.IsCurrentLayerNoOp)
			{
				this._noOpLayerDepth--;
				if (this._noOpLayerDepth == 0)
				{
					this.IsCurrentLayerNoOp = false;
				}
				return true;
			}
			return false;
		}

		// Token: 0x17000DD1 RID: 3537
		// (get) Token: 0x06003F2D RID: 16173 RVA: 0x0015E30A File Offset: 0x0015C90A
		// (set) Token: 0x06003F2C RID: 16172 RVA: 0x0015E2E8 File Offset: 0x0015C8E8
		private bool IsCurrentLayerNoOp
		{
			get
			{
				return this._currentLayerIsNoOp;
			}
			set
			{
				if (value)
				{
					this._currentLayerIsNoOp = true;
					this._noOpLayerDepth++;
					return;
				}
				this._currentLayerIsNoOp = false;
			}
		}

		// Token: 0x04002884 RID: 10372
		private Point _point;

		// Token: 0x04002885 RID: 10373
		private Stack<Point> _pointStack;

		// Token: 0x04002886 RID: 10374
		private bool _currentLayerIsNoOp;

		// Token: 0x04002887 RID: 10375
		private int _noOpLayerDepth;
	}
}
