using System;
using System.Collections.Generic;
using System.Windows.Media.Effects;
using MS.Internal;

namespace System.Windows.Media
{
	// Token: 0x020003FC RID: 1020
	internal class BoundsDrawingContextWalker : DrawingContextWalker
	{
		// Token: 0x06002AF8 RID: 11000 RVA: 0x001199FC File Offset: 0x00117FFC
		public BoundsDrawingContextWalker()
		{
			this._bounds = Rect.Empty;
			this._transform = Matrix.Identity;
		}

		// Token: 0x1700084C RID: 2124
		// (get) Token: 0x06002AF9 RID: 11001 RVA: 0x00119A1A File Offset: 0x0011801A
		public Rect Bounds
		{
			get
			{
				return this._bounds;
			}
		}

		// Token: 0x06002AFA RID: 11002 RVA: 0x00119A24 File Offset: 0x00118024
		public override void DrawLine(Pen pen, Point point0, Point point1)
		{
			if (Pen.ContributesToBounds(pen))
			{
				Rect boundsHelper = LineGeometry.GetBoundsHelper(pen, this._transform, point0, point1, Matrix.Identity, Geometry.StandardFlatteningTolerance, ToleranceType.Absolute);
				this.AddTransformedBounds(ref boundsHelper);
			}
		}

		// Token: 0x06002AFB RID: 11003 RVA: 0x00119A5C File Offset: 0x0011805C
		public override void DrawRectangle(Brush brush, Pen pen, Rect rectangle)
		{
			if (brush != null || Pen.ContributesToBounds(pen))
			{
				Rect boundsHelper = RectangleGeometry.GetBoundsHelper(pen, this._transform, rectangle, 0.0, 0.0, Matrix.Identity, Geometry.StandardFlatteningTolerance, ToleranceType.Absolute);
				this.AddTransformedBounds(ref boundsHelper);
			}
		}

		// Token: 0x06002AFC RID: 11004 RVA: 0x00119AA8 File Offset: 0x001180A8
		public override void DrawRoundedRectangle(Brush brush, Pen pen, Rect rectangle, double radiusX, double radiusY)
		{
			if (brush != null || Pen.ContributesToBounds(pen))
			{
				Rect boundsHelper = RectangleGeometry.GetBoundsHelper(pen, this._transform, rectangle, radiusX, radiusY, Matrix.Identity, Geometry.StandardFlatteningTolerance, ToleranceType.Absolute);
				this.AddTransformedBounds(ref boundsHelper);
			}
		}

		// Token: 0x06002AFD RID: 11005 RVA: 0x00119AE8 File Offset: 0x001180E8
		public override void DrawEllipse(Brush brush, Pen pen, Point center, double radiusX, double radiusY)
		{
			if (brush != null || Pen.ContributesToBounds(pen))
			{
				Rect boundsHelper = EllipseGeometry.GetBoundsHelper(pen, this._transform, center, radiusX, radiusY, Matrix.Identity, Geometry.StandardFlatteningTolerance, ToleranceType.Absolute);
				this.AddTransformedBounds(ref boundsHelper);
			}
		}

		// Token: 0x06002AFE RID: 11006 RVA: 0x00119B28 File Offset: 0x00118128
		public override void DrawGeometry(Brush brush, Pen pen, Geometry geometry)
		{
			if (geometry != null && (brush != null || Pen.ContributesToBounds(pen)))
			{
				Rect boundsInternal = geometry.GetBoundsInternal(pen, this._transform);
				this.AddTransformedBounds(ref boundsInternal);
			}
		}

		// Token: 0x06002AFF RID: 11007 RVA: 0x00119B59 File Offset: 0x00118159
		public override void DrawImage(ImageSource imageSource, Rect rectangle)
		{
			if (imageSource != null)
			{
				this.AddBounds(ref rectangle);
			}
		}

		// Token: 0x06002B00 RID: 11008 RVA: 0x00119B59 File Offset: 0x00118159
		public override void DrawVideo(MediaPlayer video, Rect rectangle)
		{
			if (video != null)
			{
				this.AddBounds(ref rectangle);
			}
		}

		// Token: 0x06002B01 RID: 11009 RVA: 0x00119B68 File Offset: 0x00118168
		public override void DrawGlyphRun(Brush foregroundBrush, GlyphRun glyphRun)
		{
			if (foregroundBrush != null && glyphRun != null)
			{
				Rect rect = glyphRun.ComputeInkBoundingBox();
				if (!rect.IsEmpty)
				{
					rect.Offset((Vector)glyphRun.BaselineOrigin);
					this.AddBounds(ref rect);
				}
			}
		}

		// Token: 0x06002B02 RID: 11010 RVA: 0x00119BA5 File Offset: 0x001181A5
		public override void PushOpacityMask(Brush brush)
		{
			this.PushTypeStack(BoundsDrawingContextWalker.PushType.OpacityMask);
		}

		// Token: 0x06002B03 RID: 11011 RVA: 0x00119BB0 File Offset: 0x001181B0
		public override void PushClip(Geometry clipGeometry)
		{
			if (this._haveClip)
			{
				if (this._clipStack == null)
				{
					this._clipStack = new Stack<Rect>(2);
				}
				this._clipStack.Push(this._clip);
			}
			this.PushTypeStack(BoundsDrawingContextWalker.PushType.Clip);
			if (clipGeometry != null)
			{
				if (!this._haveClip)
				{
					this._haveClip = true;
					this._clip = clipGeometry.GetBoundsInternal(null, this._transform);
					return;
				}
				this._clip.Intersect(clipGeometry.GetBoundsInternal(null, this._transform));
			}
		}

		// Token: 0x06002B04 RID: 11012 RVA: 0x00119C2F File Offset: 0x0011822F
		public override void PushOpacity(double opacity)
		{
			this.PushTypeStack(BoundsDrawingContextWalker.PushType.Opacity);
		}

		// Token: 0x06002B05 RID: 11013 RVA: 0x00119C38 File Offset: 0x00118238
		public override void PushTransform(Transform transform)
		{
			if (this._transformStack == null)
			{
				this._transformStack = new Stack<Matrix>(2);
			}
			this._transformStack.Push(this._transform);
			this.PushTypeStack(BoundsDrawingContextWalker.PushType.Transform);
			Matrix trans = Matrix.Identity;
			if (transform != null && !transform.IsIdentity)
			{
				trans = transform.Value;
			}
			this._transform = trans * this._transform;
		}

		// Token: 0x06002B06 RID: 11014 RVA: 0x00119C9B File Offset: 0x0011829B
		public override void PushGuidelineSet(GuidelineSet guidelines)
		{
			this.PushTypeStack(BoundsDrawingContextWalker.PushType.Guidelines);
		}

		// Token: 0x06002B07 RID: 11015 RVA: 0x00119C9B File Offset: 0x0011829B
		internal override void PushGuidelineY1(double coordinate)
		{
			this.PushTypeStack(BoundsDrawingContextWalker.PushType.Guidelines);
		}

		// Token: 0x06002B08 RID: 11016 RVA: 0x00119C9B File Offset: 0x0011829B
		internal override void PushGuidelineY2(double leadingCoordinate, double offsetToDrivenCoordinate)
		{
			this.PushTypeStack(BoundsDrawingContextWalker.PushType.Guidelines);
		}

		// Token: 0x06002B09 RID: 11017 RVA: 0x00119CA4 File Offset: 0x001182A4
		[Obsolete("BitmapEffects are deprecated and no longer function.  Consider using Effects where appropriate instead.")]
		public override void PushEffect(BitmapEffect effect, BitmapEffectInput effectInput)
		{
			this.PushTypeStack(BoundsDrawingContextWalker.PushType.BitmapEffect);
		}

		// Token: 0x06002B0A RID: 11018 RVA: 0x00119CB0 File Offset: 0x001182B0
		public override void Pop()
		{
			BoundsDrawingContextWalker.PushType pushType = this._pushTypeStack.Pop();
			if (pushType == BoundsDrawingContextWalker.PushType.Transform)
			{
				this._transform = this._transformStack.Pop();
				return;
			}
			if (pushType != BoundsDrawingContextWalker.PushType.Clip)
			{
				return;
			}
			if (this._clipStack != null && this._clipStack.Count > 0)
			{
				this._clip = this._clipStack.Pop();
				return;
			}
			this._haveClip = false;
		}

		// Token: 0x06002B0B RID: 11019 RVA: 0x00119D16 File Offset: 0x00118316
		private void AddBounds(ref Rect bounds)
		{
			if (!this._transform.IsIdentity)
			{
				MatrixUtil.TransformRect(ref bounds, ref this._transform);
			}
			this.AddTransformedBounds(ref bounds);
		}

		// Token: 0x06002B0C RID: 11020 RVA: 0x00119D38 File Offset: 0x00118338
		private void AddTransformedBounds(ref Rect bounds)
		{
			if (DoubleUtil.RectHasNaN(bounds))
			{
				bounds.X = double.NegativeInfinity;
				bounds.Y = double.NegativeInfinity;
				bounds.Width = double.PositiveInfinity;
				bounds.Height = double.PositiveInfinity;
			}
			if (this._haveClip)
			{
				bounds.Intersect(this._clip);
			}
			this._bounds.Union(bounds);
		}

		// Token: 0x06002B0D RID: 11021 RVA: 0x00119DB3 File Offset: 0x001183B3
		private void PushTypeStack(BoundsDrawingContextWalker.PushType pushType)
		{
			if (this._pushTypeStack == null)
			{
				this._pushTypeStack = new Stack<BoundsDrawingContextWalker.PushType>(2);
			}
			this._pushTypeStack.Push(pushType);
		}

		// Token: 0x06002B0E RID: 11022 RVA: 0x00119DD5 File Offset: 0x001183D5
		internal void ClearState()
		{
			this._clip = Rect.Empty;
			this._bounds = Rect.Empty;
			this._haveClip = false;
			this._transform = default(Matrix);
			this._pushTypeStack = null;
			this._transformStack = null;
			this._clipStack = null;
		}

		// Token: 0x04001D8D RID: 7565
		private Rect _bounds;

		// Token: 0x04001D8E RID: 7566
		private Rect _clip;

		// Token: 0x04001D8F RID: 7567
		private bool _haveClip;

		// Token: 0x04001D90 RID: 7568
		private Matrix _transform;

		// Token: 0x04001D91 RID: 7569
		private Stack<BoundsDrawingContextWalker.PushType> _pushTypeStack;

		// Token: 0x04001D92 RID: 7570
		private Stack<Matrix> _transformStack;

		// Token: 0x04001D93 RID: 7571
		private Stack<Rect> _clipStack;

		// Token: 0x020005DD RID: 1501
		private enum PushType
		{
			// Token: 0x040026F6 RID: 9974
			Transform,
			// Token: 0x040026F7 RID: 9975
			Clip,
			// Token: 0x040026F8 RID: 9976
			Opacity,
			// Token: 0x040026F9 RID: 9977
			OpacityMask,
			// Token: 0x040026FA RID: 9978
			Guidelines,
			// Token: 0x040026FB RID: 9979
			BitmapEffect
		}
	}
}
