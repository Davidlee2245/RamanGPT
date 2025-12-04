using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Threading;
using MS.Utility;

namespace System.Windows.Media
{
	// Token: 0x02000203 RID: 515
	public abstract class DrawingContext : DispatcherObject, IDisposable
	{
		// Token: 0x060018C6 RID: 6342 RVA: 0x00088418 File Offset: 0x00086A18
		internal DrawingContext()
		{
		}

		// Token: 0x060018C7 RID: 6343 RVA: 0x000CFFCA File Offset: 0x000CE5CA
		public void DrawText(FormattedText formattedText, Point origin)
		{
			EventTrace.EasyTraceEvent(EventTrace.Keyword.KeywordGeneral, EventTrace.Level.Verbose, EventTrace.Event.WClientStringBegin, "DrawingContext.DrawText Start");
			this.VerifyApiNonstructuralChange();
			if (formattedText == null)
			{
				return;
			}
			formattedText.Draw(this, origin);
			EventTrace.EasyTraceEvent(EventTrace.Keyword.KeywordGeneral, EventTrace.Level.Verbose, EventTrace.Event.WClientStringEnd, "DrawingContext.DrawText End");
		}

		// Token: 0x060018C8 RID: 6344
		public abstract void Close();

		// Token: 0x060018C9 RID: 6345 RVA: 0x000CFFF8 File Offset: 0x000CE5F8
		void IDisposable.Dispose()
		{
			base.VerifyAccess();
			this.DisposeCore();
			GC.SuppressFinalize(this);
		}

		// Token: 0x060018CA RID: 6346
		protected abstract void DisposeCore();

		// Token: 0x060018CB RID: 6347 RVA: 0x0008966F File Offset: 0x00087C6F
		protected virtual void VerifyApiNonstructuralChange()
		{
			base.VerifyAccess();
		}

		// Token: 0x060018CC RID: 6348
		public abstract void DrawLine(Pen pen, Point point0, Point point1);

		// Token: 0x060018CD RID: 6349
		public abstract void DrawLine(Pen pen, Point point0, AnimationClock point0Animations, Point point1, AnimationClock point1Animations);

		// Token: 0x060018CE RID: 6350
		public abstract void DrawRectangle(Brush brush, Pen pen, Rect rectangle);

		// Token: 0x060018CF RID: 6351
		public abstract void DrawRectangle(Brush brush, Pen pen, Rect rectangle, AnimationClock rectangleAnimations);

		// Token: 0x060018D0 RID: 6352
		public abstract void DrawRoundedRectangle(Brush brush, Pen pen, Rect rectangle, double radiusX, double radiusY);

		// Token: 0x060018D1 RID: 6353
		public abstract void DrawRoundedRectangle(Brush brush, Pen pen, Rect rectangle, AnimationClock rectangleAnimations, double radiusX, AnimationClock radiusXAnimations, double radiusY, AnimationClock radiusYAnimations);

		// Token: 0x060018D2 RID: 6354
		public abstract void DrawEllipse(Brush brush, Pen pen, Point center, double radiusX, double radiusY);

		// Token: 0x060018D3 RID: 6355
		public abstract void DrawEllipse(Brush brush, Pen pen, Point center, AnimationClock centerAnimations, double radiusX, AnimationClock radiusXAnimations, double radiusY, AnimationClock radiusYAnimations);

		// Token: 0x060018D4 RID: 6356
		public abstract void DrawGeometry(Brush brush, Pen pen, Geometry geometry);

		// Token: 0x060018D5 RID: 6357
		public abstract void DrawImage(ImageSource imageSource, Rect rectangle);

		// Token: 0x060018D6 RID: 6358
		public abstract void DrawImage(ImageSource imageSource, Rect rectangle, AnimationClock rectangleAnimations);

		// Token: 0x060018D7 RID: 6359
		public abstract void DrawGlyphRun(Brush foregroundBrush, GlyphRun glyphRun);

		// Token: 0x060018D8 RID: 6360
		public abstract void DrawDrawing(Drawing drawing);

		// Token: 0x060018D9 RID: 6361
		public abstract void DrawVideo(MediaPlayer player, Rect rectangle);

		// Token: 0x060018DA RID: 6362
		public abstract void DrawVideo(MediaPlayer player, Rect rectangle, AnimationClock rectangleAnimations);

		// Token: 0x060018DB RID: 6363
		public abstract void PushClip(Geometry clipGeometry);

		// Token: 0x060018DC RID: 6364
		public abstract void PushOpacityMask(Brush opacityMask);

		// Token: 0x060018DD RID: 6365
		public abstract void PushOpacity(double opacity);

		// Token: 0x060018DE RID: 6366
		public abstract void PushOpacity(double opacity, AnimationClock opacityAnimations);

		// Token: 0x060018DF RID: 6367
		public abstract void PushTransform(Transform transform);

		// Token: 0x060018E0 RID: 6368
		public abstract void PushGuidelineSet(GuidelineSet guidelines);

		// Token: 0x060018E1 RID: 6369
		internal abstract void PushGuidelineY1(double coordinate);

		// Token: 0x060018E2 RID: 6370
		internal abstract void PushGuidelineY2(double leadingCoordinate, double offsetToDrivenCoordinate);

		// Token: 0x060018E3 RID: 6371
		[Obsolete("BitmapEffects are deprecated and no longer function.  Consider using Effects where appropriate instead.")]
		public abstract void PushEffect(BitmapEffect effect, BitmapEffectInput effectInput);

		// Token: 0x060018E4 RID: 6372
		public abstract void Pop();
	}
}
