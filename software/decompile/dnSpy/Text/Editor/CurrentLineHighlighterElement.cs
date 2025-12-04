using System;
using System.Windows;
using System.Windows.Media;
using dnSpy.Text.WPF;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000CD RID: 205
	internal sealed class CurrentLineHighlighterElement : UIElement
	{
		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000763 RID: 1891 RVA: 0x00021E39 File Offset: 0x00020039
		// (set) Token: 0x06000764 RID: 1892 RVA: 0x00021E41 File Offset: 0x00020041
		public Brush BackgroundBrush
		{
			get
			{
				return this.backgroundBrush;
			}
			set
			{
				if (!BrushComparer.Equals(this.backgroundBrush, value))
				{
					this.backgroundBrush = value;
					base.InvalidateVisual();
				}
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000765 RID: 1893 RVA: 0x00021E5E File Offset: 0x0002005E
		// (set) Token: 0x06000766 RID: 1894 RVA: 0x00021E68 File Offset: 0x00020068
		public Brush ForegroundBrush
		{
			get
			{
				return this.foregroundBrush;
			}
			set
			{
				if (!BrushComparer.Equals(this.foregroundBrush, value))
				{
					this.foregroundBrush = value;
					if (this.foregroundBrush == null)
					{
						this.pen = null;
					}
					else
					{
						this.pen = new Pen(this.foregroundBrush, 2.0);
						this.pen.DashCap = PenLineCap.Flat;
						if (this.pen.CanFreeze)
						{
							this.pen.Freeze();
						}
					}
					base.InvalidateVisual();
				}
			}
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x00021EE0 File Offset: 0x000200E0
		public void SetLine(ITextViewLine line, double width)
		{
			if (line == null)
			{
				throw new ArgumentNullException("line");
			}
			Rect newRect = new Rect(1.0, 1.0, Math.Max(0.0, width - 2.0), Math.Max(0.0, line.TextHeight + 1.0 - 2.0));
			if (this.geometry != null && newRect == this.geometryRect)
			{
				return;
			}
			this.geometryRect = newRect;
			if (this.geometryRect.Height == 0.0 || this.geometryRect.Width == 0.0)
			{
				this.geometry = null;
			}
			else
			{
				this.geometry = new RectangleGeometry(this.geometryRect);
				if (this.geometry.CanFreeze)
				{
					this.geometry.Freeze();
				}
			}
			base.InvalidateVisual();
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x00021FD7 File Offset: 0x000201D7
		protected override void OnRender(DrawingContext drawingContext)
		{
			base.OnRender(drawingContext);
			if (this.geometry != null)
			{
				drawingContext.DrawGeometry(this.BackgroundBrush, this.pen, this.geometry);
			}
		}

		// Token: 0x0400027C RID: 636
		private const int PEN_THICKNESS = 2;

		// Token: 0x0400027D RID: 637
		private Brush backgroundBrush;

		// Token: 0x0400027E RID: 638
		private Brush foregroundBrush;

		// Token: 0x0400027F RID: 639
		private Pen pen;

		// Token: 0x04000280 RID: 640
		private Rect geometryRect;

		// Token: 0x04000281 RID: 641
		private Geometry geometry;
	}
}
