using System;

namespace System.Windows.Media
{
	// Token: 0x0200062D RID: 1581
	internal abstract class HitTestDrawingContextWalker : DrawingContextWalker
	{
		// Token: 0x06003F11 RID: 16145 RVA: 0x0015E022 File Offset: 0x0015C622
		internal HitTestDrawingContextWalker()
		{
		}

		// Token: 0x17000DCD RID: 3533
		// (get) Token: 0x06003F12 RID: 16146
		internal abstract bool IsHit { get; }

		// Token: 0x17000DCE RID: 3534
		// (get) Token: 0x06003F13 RID: 16147
		internal abstract IntersectionDetail IntersectionDetail { get; }

		// Token: 0x06003F14 RID: 16148 RVA: 0x0015E02A File Offset: 0x0015C62A
		public override void DrawLine(Pen pen, Point point0, Point point1)
		{
			this.DrawGeometry(null, pen, new LineGeometry(point0, point1));
		}

		// Token: 0x06003F15 RID: 16149 RVA: 0x0015E03B File Offset: 0x0015C63B
		public override void DrawRectangle(Brush brush, Pen pen, Rect rectangle)
		{
			this.DrawGeometry(brush, pen, new RectangleGeometry(rectangle));
		}

		// Token: 0x06003F16 RID: 16150 RVA: 0x0015E04B File Offset: 0x0015C64B
		public override void DrawRoundedRectangle(Brush brush, Pen pen, Rect rectangle, double radiusX, double radiusY)
		{
			this.DrawGeometry(brush, pen, new RectangleGeometry(rectangle, radiusX, radiusY));
		}

		// Token: 0x06003F17 RID: 16151 RVA: 0x0015E05F File Offset: 0x0015C65F
		public override void DrawEllipse(Brush brush, Pen pen, Point center, double radiusX, double radiusY)
		{
			this.DrawGeometry(brush, pen, new EllipseGeometry(center, radiusX, radiusY));
		}

		// Token: 0x06003F18 RID: 16152 RVA: 0x0015E074 File Offset: 0x0015C674
		public override void DrawImage(ImageSource imageSource, Rect rectangle)
		{
			this.DrawGeometry(new ImageBrush
			{
				CanBeInheritanceContext = false,
				ImageSource = imageSource
			}, null, new RectangleGeometry(rectangle));
		}

		// Token: 0x06003F19 RID: 16153 RVA: 0x0015E0A3 File Offset: 0x0015C6A3
		public override void DrawVideo(MediaPlayer video, Rect rectangle)
		{
			this.DrawGeometry(Brushes.Black, null, new RectangleGeometry(rectangle));
		}

		// Token: 0x04002883 RID: 10371
		protected bool _contains;
	}
}
