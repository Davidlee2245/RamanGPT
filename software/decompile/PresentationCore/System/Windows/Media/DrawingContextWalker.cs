using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;

namespace System.Windows.Media
{
	// Token: 0x02000413 RID: 1043
	internal abstract class DrawingContextWalker : DrawingContext
	{
		// Token: 0x06002BFF RID: 11263 RVA: 0x00087B63 File Offset: 0x00086163
		public sealed override void Close()
		{
		}

		// Token: 0x06002C00 RID: 11264 RVA: 0x00087B63 File Offset: 0x00086163
		protected override void DisposeCore()
		{
		}

		// Token: 0x06002C01 RID: 11265 RVA: 0x0011D3AE File Offset: 0x0011B9AE
		protected void StopWalking()
		{
			this._stopWalking = true;
		}

		// Token: 0x17000878 RID: 2168
		// (get) Token: 0x06002C02 RID: 11266 RVA: 0x0011D3B7 File Offset: 0x0011B9B7
		// (set) Token: 0x06002C03 RID: 11267 RVA: 0x0011D3BF File Offset: 0x0011B9BF
		internal bool ShouldStopWalking
		{
			get
			{
				return this._stopWalking;
			}
			set
			{
				this._stopWalking = value;
			}
		}

		// Token: 0x06002C04 RID: 11268 RVA: 0x00087B63 File Offset: 0x00086163
		public override void DrawLine(Pen pen, Point point0, Point point1)
		{
		}

		// Token: 0x06002C05 RID: 11269 RVA: 0x00087B63 File Offset: 0x00086163
		public override void DrawLine(Pen pen, Point point0, AnimationClock point0Animations, Point point1, AnimationClock point1Animations)
		{
		}

		// Token: 0x06002C06 RID: 11270 RVA: 0x00087B63 File Offset: 0x00086163
		public override void DrawRectangle(Brush brush, Pen pen, Rect rectangle)
		{
		}

		// Token: 0x06002C07 RID: 11271 RVA: 0x00087B63 File Offset: 0x00086163
		public override void DrawRectangle(Brush brush, Pen pen, Rect rectangle, AnimationClock rectangleAnimations)
		{
		}

		// Token: 0x06002C08 RID: 11272 RVA: 0x00087B63 File Offset: 0x00086163
		public override void DrawRoundedRectangle(Brush brush, Pen pen, Rect rectangle, double radiusX, double radiusY)
		{
		}

		// Token: 0x06002C09 RID: 11273 RVA: 0x00087B63 File Offset: 0x00086163
		public override void DrawRoundedRectangle(Brush brush, Pen pen, Rect rectangle, AnimationClock rectangleAnimations, double radiusX, AnimationClock radiusXAnimations, double radiusY, AnimationClock radiusYAnimations)
		{
		}

		// Token: 0x06002C0A RID: 11274 RVA: 0x00087B63 File Offset: 0x00086163
		public override void DrawEllipse(Brush brush, Pen pen, Point center, double radiusX, double radiusY)
		{
		}

		// Token: 0x06002C0B RID: 11275 RVA: 0x00087B63 File Offset: 0x00086163
		public override void DrawEllipse(Brush brush, Pen pen, Point center, AnimationClock centerAnimations, double radiusX, AnimationClock radiusXAnimations, double radiusY, AnimationClock radiusYAnimations)
		{
		}

		// Token: 0x06002C0C RID: 11276 RVA: 0x00087B63 File Offset: 0x00086163
		public override void DrawGeometry(Brush brush, Pen pen, Geometry geometry)
		{
		}

		// Token: 0x06002C0D RID: 11277 RVA: 0x00087B63 File Offset: 0x00086163
		public override void DrawImage(ImageSource imageSource, Rect rectangle)
		{
		}

		// Token: 0x06002C0E RID: 11278 RVA: 0x00087B63 File Offset: 0x00086163
		public override void DrawImage(ImageSource imageSource, Rect rectangle, AnimationClock rectangleAnimations)
		{
		}

		// Token: 0x06002C0F RID: 11279 RVA: 0x00087B63 File Offset: 0x00086163
		public override void DrawGlyphRun(Brush foregroundBrush, GlyphRun glyphRun)
		{
		}

		// Token: 0x06002C10 RID: 11280 RVA: 0x0011D3C8 File Offset: 0x0011B9C8
		public override void DrawDrawing(Drawing drawing)
		{
			if (drawing != null)
			{
				drawing.WalkCurrentValue(this);
			}
		}

		// Token: 0x06002C11 RID: 11281 RVA: 0x00087B63 File Offset: 0x00086163
		public override void DrawVideo(MediaPlayer player, Rect rectangle)
		{
		}

		// Token: 0x06002C12 RID: 11282 RVA: 0x00087B63 File Offset: 0x00086163
		public override void DrawVideo(MediaPlayer player, Rect rectangle, AnimationClock rectangleAnimations)
		{
		}

		// Token: 0x06002C13 RID: 11283 RVA: 0x00087B63 File Offset: 0x00086163
		public override void PushClip(Geometry clipGeometry)
		{
		}

		// Token: 0x06002C14 RID: 11284 RVA: 0x00087B63 File Offset: 0x00086163
		public override void PushOpacityMask(Brush opacityMask)
		{
		}

		// Token: 0x06002C15 RID: 11285 RVA: 0x00087B63 File Offset: 0x00086163
		public override void PushOpacity(double opacity)
		{
		}

		// Token: 0x06002C16 RID: 11286 RVA: 0x00087B63 File Offset: 0x00086163
		public override void PushOpacity(double opacity, AnimationClock opacityAnimations)
		{
		}

		// Token: 0x06002C17 RID: 11287 RVA: 0x00087B63 File Offset: 0x00086163
		public override void PushTransform(Transform transform)
		{
		}

		// Token: 0x06002C18 RID: 11288 RVA: 0x00087B63 File Offset: 0x00086163
		public override void PushGuidelineSet(GuidelineSet guidelines)
		{
		}

		// Token: 0x06002C19 RID: 11289 RVA: 0x00087B63 File Offset: 0x00086163
		internal override void PushGuidelineY1(double coordinate)
		{
		}

		// Token: 0x06002C1A RID: 11290 RVA: 0x00087B63 File Offset: 0x00086163
		internal override void PushGuidelineY2(double leadingCoordinate, double offsetToDrivenCoordinate)
		{
		}

		// Token: 0x06002C1B RID: 11291 RVA: 0x00087B63 File Offset: 0x00086163
		[Obsolete("BitmapEffects are deprecated and no longer function.  Consider using Effects where appropriate instead.")]
		public override void PushEffect(BitmapEffect effect, BitmapEffectInput effectInput)
		{
		}

		// Token: 0x06002C1C RID: 11292 RVA: 0x00087B63 File Offset: 0x00086163
		public override void Pop()
		{
		}

		// Token: 0x04001E05 RID: 7685
		private bool _stopWalking;
	}
}
