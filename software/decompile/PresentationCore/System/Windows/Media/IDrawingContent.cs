using System;
using System.Windows.Media.Composition;

namespace System.Windows.Media
{
	// Token: 0x020003D1 RID: 977
	internal interface IDrawingContent : DUCE.IResource
	{
		// Token: 0x060028EF RID: 10479
		Rect GetContentBounds(BoundsDrawingContextWalker ctx);

		// Token: 0x060028F0 RID: 10480
		void WalkContent(DrawingContextWalker walker);

		// Token: 0x060028F1 RID: 10481
		bool HitTestPoint(Point point);

		// Token: 0x060028F2 RID: 10482
		IntersectionDetail HitTestGeometry(PathGeometry geometry);

		// Token: 0x060028F3 RID: 10483
		void PropagateChangedHandler(EventHandler handler, bool adding);
	}
}
