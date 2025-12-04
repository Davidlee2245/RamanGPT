using System;

namespace System.Windows.Media
{
	// Token: 0x02000417 RID: 1047
	internal static class DrawingServices
	{
		// Token: 0x06002C6E RID: 11374 RVA: 0x00120064 File Offset: 0x0011E664
		internal static bool HitTestPoint(Drawing drawing, Point point)
		{
			if (drawing != null)
			{
				HitTestDrawingContextWalker hitTestDrawingContextWalker = new HitTestWithPointDrawingContextWalker(point);
				drawing.WalkCurrentValue(hitTestDrawingContextWalker);
				return hitTestDrawingContextWalker.IsHit;
			}
			return false;
		}

		// Token: 0x06002C6F RID: 11375 RVA: 0x0012008C File Offset: 0x0011E68C
		internal static IntersectionDetail HitTestGeometry(Drawing drawing, PathGeometry geometry)
		{
			if (drawing != null)
			{
				HitTestDrawingContextWalker hitTestDrawingContextWalker = new HitTestWithGeometryDrawingContextWalker(geometry);
				drawing.WalkCurrentValue(hitTestDrawingContextWalker);
				return hitTestDrawingContextWalker.IntersectionDetail;
			}
			return IntersectionDetail.Empty;
		}

		// Token: 0x06002C70 RID: 11376 RVA: 0x001200B4 File Offset: 0x0011E6B4
		internal static DrawingGroup DrawingGroupFromRenderData(RenderData renderData)
		{
			DrawingGroup drawingGroup = new DrawingGroup();
			DrawingContext drawingContext = drawingGroup.Open();
			DrawingDrawingContext drawingDrawingContext = drawingContext as DrawingDrawingContext;
			if (drawingDrawingContext != null)
			{
				drawingDrawingContext.CanBeInheritanceContext = false;
			}
			DrawingContextDrawingContextWalker ctx = new DrawingContextDrawingContextWalker(drawingContext);
			renderData.BaseValueDrawingContextWalk(ctx);
			drawingContext.Close();
			return drawingGroup;
		}
	}
}
