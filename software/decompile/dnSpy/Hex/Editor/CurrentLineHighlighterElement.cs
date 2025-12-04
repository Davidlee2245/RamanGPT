using System;
using System.Windows;
using System.Windows.Media;
using dnSpy.Contracts.Hex.Formatting;
using dnSpy.Text.WPF;

namespace dnSpy.Hex.Editor
{
	// Token: 0x0200041A RID: 1050
	internal sealed class CurrentLineHighlighterElement : UIElement
	{
		// Token: 0x17000A77 RID: 2679
		// (get) Token: 0x060022E2 RID: 8930 RVA: 0x0008FFB9 File Offset: 0x0008E1B9
		// (set) Token: 0x060022E3 RID: 8931 RVA: 0x0008FFC1 File Offset: 0x0008E1C1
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

		// Token: 0x17000A78 RID: 2680
		// (get) Token: 0x060022E4 RID: 8932 RVA: 0x0008FFDE File Offset: 0x0008E1DE
		// (set) Token: 0x060022E5 RID: 8933 RVA: 0x0008FFE8 File Offset: 0x0008E1E8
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

		// Token: 0x060022E6 RID: 8934 RVA: 0x00090060 File Offset: 0x0008E260
		public void SetLine(HexViewLine line, double width)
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

		// Token: 0x060022E7 RID: 8935 RVA: 0x00090157 File Offset: 0x0008E357
		protected override void OnRender(DrawingContext drawingContext)
		{
			base.OnRender(drawingContext);
			if (this.geometry != null)
			{
				drawingContext.DrawGeometry(this.BackgroundBrush, this.pen, this.geometry);
			}
		}

		// Token: 0x04000D94 RID: 3476
		private const int PEN_THICKNESS = 2;

		// Token: 0x04000D95 RID: 3477
		private Brush backgroundBrush;

		// Token: 0x04000D96 RID: 3478
		private Brush foregroundBrush;

		// Token: 0x04000D97 RID: 3479
		private Pen pen;

		// Token: 0x04000D98 RID: 3480
		private Rect geometryRect;

		// Token: 0x04000D99 RID: 3481
		private Geometry geometry;
	}
}
