using System;
using System.Collections.Generic;
using MS.Internal.Ink;

namespace System.Windows.Ink
{
	// Token: 0x020005C1 RID: 1473
	public class IncrementalStrokeHitTester : IncrementalHitTester
	{
		// Token: 0x1400019C RID: 412
		// (add) Token: 0x06003AB6 RID: 15030 RVA: 0x001523E8 File Offset: 0x001509E8
		// (remove) Token: 0x06003AB7 RID: 15031 RVA: 0x00152420 File Offset: 0x00150A20
		public event StrokeHitEventHandler StrokeHit;

		// Token: 0x06003AB8 RID: 15032 RVA: 0x00152455 File Offset: 0x00150A55
		internal IncrementalStrokeHitTester(StrokeCollection strokes, StylusShape eraserShape) : base(strokes)
		{
			this._erasingStroke = new ErasingStroke(eraserShape);
		}

		// Token: 0x06003AB9 RID: 15033 RVA: 0x0015246C File Offset: 0x00150A6C
		protected override void AddPointsCore(IEnumerable<Point> points)
		{
			this._erasingStroke.MoveTo(points);
			Rect bounds = this._erasingStroke.Bounds;
			if (bounds.IsEmpty)
			{
				return;
			}
			List<StrokeHitEventArgs> list = null;
			if (this.StrokeHit != null)
			{
				List<StrokeIntersection> list2 = new List<StrokeIntersection>();
				for (int i = 0; i < base.StrokeInfos.Count; i++)
				{
					StrokeInfo strokeInfo = base.StrokeInfos[i];
					if (bounds.IntersectsWith(strokeInfo.StrokeBounds) && this._erasingStroke.EraseTest(StrokeNodeIterator.GetIterator(strokeInfo.Stroke, strokeInfo.Stroke.DrawingAttributes), list2))
					{
						if (list == null)
						{
							list = new List<StrokeHitEventArgs>();
						}
						list.Add(new StrokeHitEventArgs(strokeInfo.Stroke, list2.ToArray()));
						list2.Clear();
					}
				}
			}
			if (list != null)
			{
				for (int j = 0; j < list.Count; j++)
				{
					StrokeHitEventArgs eventArgs = list[j];
					this.OnStrokeHit(eventArgs);
				}
			}
		}

		// Token: 0x06003ABA RID: 15034 RVA: 0x00152559 File Offset: 0x00150B59
		protected void OnStrokeHit(StrokeHitEventArgs eventArgs)
		{
			if (this.StrokeHit != null)
			{
				this.StrokeHit(this, eventArgs);
			}
		}

		// Token: 0x04002680 RID: 9856
		private ErasingStroke _erasingStroke;
	}
}
