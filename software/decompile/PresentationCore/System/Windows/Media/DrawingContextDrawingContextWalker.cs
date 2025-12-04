using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;

namespace System.Windows.Media
{
	// Token: 0x02000623 RID: 1571
	internal class DrawingContextDrawingContextWalker : DrawingContextWalker
	{
		// Token: 0x06003E6E RID: 15982 RVA: 0x0015C4E4 File Offset: 0x0015AAE4
		public DrawingContextDrawingContextWalker(DrawingContext drawingContext)
		{
			this._drawingContext = drawingContext;
		}

		// Token: 0x06003E6F RID: 15983 RVA: 0x0015C4F3 File Offset: 0x0015AAF3
		public override void DrawLine(Pen pen, Point point0, Point point1)
		{
			this._drawingContext.DrawLine(pen, point0, point1);
		}

		// Token: 0x06003E70 RID: 15984 RVA: 0x0015C503 File Offset: 0x0015AB03
		public override void DrawLine(Pen pen, Point point0, AnimationClock point0Animations, Point point1, AnimationClock point1Animations)
		{
			this._drawingContext.DrawLine(pen, point0, point0Animations, point1, point1Animations);
		}

		// Token: 0x06003E71 RID: 15985 RVA: 0x0015C517 File Offset: 0x0015AB17
		public override void DrawRectangle(Brush brush, Pen pen, Rect rectangle)
		{
			this._drawingContext.DrawRectangle(brush, pen, rectangle);
		}

		// Token: 0x06003E72 RID: 15986 RVA: 0x0015C527 File Offset: 0x0015AB27
		public override void DrawRectangle(Brush brush, Pen pen, Rect rectangle, AnimationClock rectangleAnimations)
		{
			this._drawingContext.DrawRectangle(brush, pen, rectangle, rectangleAnimations);
		}

		// Token: 0x06003E73 RID: 15987 RVA: 0x0015C539 File Offset: 0x0015AB39
		public override void DrawRoundedRectangle(Brush brush, Pen pen, Rect rectangle, double radiusX, double radiusY)
		{
			this._drawingContext.DrawRoundedRectangle(brush, pen, rectangle, radiusX, radiusY);
		}

		// Token: 0x06003E74 RID: 15988 RVA: 0x0015C550 File Offset: 0x0015AB50
		public override void DrawRoundedRectangle(Brush brush, Pen pen, Rect rectangle, AnimationClock rectangleAnimations, double radiusX, AnimationClock radiusXAnimations, double radiusY, AnimationClock radiusYAnimations)
		{
			this._drawingContext.DrawRoundedRectangle(brush, pen, rectangle, rectangleAnimations, radiusX, radiusXAnimations, radiusY, radiusYAnimations);
		}

		// Token: 0x06003E75 RID: 15989 RVA: 0x0015C575 File Offset: 0x0015AB75
		public override void DrawEllipse(Brush brush, Pen pen, Point center, double radiusX, double radiusY)
		{
			this._drawingContext.DrawEllipse(brush, pen, center, radiusX, radiusY);
		}

		// Token: 0x06003E76 RID: 15990 RVA: 0x0015C58C File Offset: 0x0015AB8C
		public override void DrawEllipse(Brush brush, Pen pen, Point center, AnimationClock centerAnimations, double radiusX, AnimationClock radiusXAnimations, double radiusY, AnimationClock radiusYAnimations)
		{
			this._drawingContext.DrawEllipse(brush, pen, center, centerAnimations, radiusX, radiusXAnimations, radiusY, radiusYAnimations);
		}

		// Token: 0x06003E77 RID: 15991 RVA: 0x0015C5B1 File Offset: 0x0015ABB1
		public override void DrawGeometry(Brush brush, Pen pen, Geometry geometry)
		{
			this._drawingContext.DrawGeometry(brush, pen, geometry);
		}

		// Token: 0x06003E78 RID: 15992 RVA: 0x0015C5C1 File Offset: 0x0015ABC1
		public override void DrawImage(ImageSource imageSource, Rect rectangle)
		{
			this._drawingContext.DrawImage(imageSource, rectangle);
		}

		// Token: 0x06003E79 RID: 15993 RVA: 0x0015C5D0 File Offset: 0x0015ABD0
		public override void DrawImage(ImageSource imageSource, Rect rectangle, AnimationClock rectangleAnimations)
		{
			this._drawingContext.DrawImage(imageSource, rectangle, rectangleAnimations);
		}

		// Token: 0x06003E7A RID: 15994 RVA: 0x0015C5E0 File Offset: 0x0015ABE0
		public override void DrawGlyphRun(Brush foregroundBrush, GlyphRun glyphRun)
		{
			this._drawingContext.DrawGlyphRun(foregroundBrush, glyphRun);
		}

		// Token: 0x06003E7B RID: 15995 RVA: 0x0015C5EF File Offset: 0x0015ABEF
		public override void DrawDrawing(Drawing drawing)
		{
			this._drawingContext.DrawDrawing(drawing);
		}

		// Token: 0x06003E7C RID: 15996 RVA: 0x0015C5FD File Offset: 0x0015ABFD
		public override void DrawVideo(MediaPlayer player, Rect rectangle)
		{
			this._drawingContext.DrawVideo(player, rectangle);
		}

		// Token: 0x06003E7D RID: 15997 RVA: 0x0015C60C File Offset: 0x0015AC0C
		public override void DrawVideo(MediaPlayer player, Rect rectangle, AnimationClock rectangleAnimations)
		{
			this._drawingContext.DrawVideo(player, rectangle, rectangleAnimations);
		}

		// Token: 0x06003E7E RID: 15998 RVA: 0x0015C61C File Offset: 0x0015AC1C
		public override void PushClip(Geometry clipGeometry)
		{
			this._drawingContext.PushClip(clipGeometry);
		}

		// Token: 0x06003E7F RID: 15999 RVA: 0x0015C62A File Offset: 0x0015AC2A
		public override void PushOpacityMask(Brush opacityMask)
		{
			this._drawingContext.PushOpacityMask(opacityMask);
		}

		// Token: 0x06003E80 RID: 16000 RVA: 0x0015C638 File Offset: 0x0015AC38
		public override void PushOpacity(double opacity)
		{
			this._drawingContext.PushOpacity(opacity);
		}

		// Token: 0x06003E81 RID: 16001 RVA: 0x0015C646 File Offset: 0x0015AC46
		public override void PushOpacity(double opacity, AnimationClock opacityAnimations)
		{
			this._drawingContext.PushOpacity(opacity, opacityAnimations);
		}

		// Token: 0x06003E82 RID: 16002 RVA: 0x0015C655 File Offset: 0x0015AC55
		public override void PushTransform(Transform transform)
		{
			this._drawingContext.PushTransform(transform);
		}

		// Token: 0x06003E83 RID: 16003 RVA: 0x0015C663 File Offset: 0x0015AC63
		public override void PushGuidelineSet(GuidelineSet guidelines)
		{
			this._drawingContext.PushGuidelineSet(guidelines);
		}

		// Token: 0x06003E84 RID: 16004 RVA: 0x0015C671 File Offset: 0x0015AC71
		internal override void PushGuidelineY1(double coordinate)
		{
			this._drawingContext.PushGuidelineY1(coordinate);
		}

		// Token: 0x06003E85 RID: 16005 RVA: 0x0015C67F File Offset: 0x0015AC7F
		internal override void PushGuidelineY2(double leadingCoordinate, double offsetToDrivenCoordinate)
		{
			this._drawingContext.PushGuidelineY2(leadingCoordinate, offsetToDrivenCoordinate);
		}

		// Token: 0x06003E86 RID: 16006 RVA: 0x0015C68E File Offset: 0x0015AC8E
		[Obsolete("BitmapEffects are deprecated and no longer function.  Consider using Effects where appropriate instead.")]
		public override void PushEffect(BitmapEffect effect, BitmapEffectInput effectInput)
		{
			this._drawingContext.PushEffect(effect, effectInput);
		}

		// Token: 0x06003E87 RID: 16007 RVA: 0x0015C69D File Offset: 0x0015AC9D
		public override void Pop()
		{
			this._drawingContext.Pop();
		}

		// Token: 0x0400285C RID: 10332
		private DrawingContext _drawingContext;
	}
}
