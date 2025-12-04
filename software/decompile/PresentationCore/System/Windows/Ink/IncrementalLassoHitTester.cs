using System;
using System.Collections.Generic;
using System.Windows.Input;
using MS.Internal;
using MS.Internal.Ink;

namespace System.Windows.Ink
{
	// Token: 0x020005BE RID: 1470
	public class IncrementalLassoHitTester : IncrementalHitTester
	{
		// Token: 0x1400019B RID: 411
		// (add) Token: 0x06003AAA RID: 15018 RVA: 0x00152050 File Offset: 0x00150650
		// (remove) Token: 0x06003AAB RID: 15019 RVA: 0x00152088 File Offset: 0x00150688
		public event LassoSelectionChangedEventHandler SelectionChanged;

		// Token: 0x06003AAC RID: 15020 RVA: 0x001520BD File Offset: 0x001506BD
		internal IncrementalLassoHitTester(StrokeCollection strokes, int percentageWithinLasso) : base(strokes)
		{
			this._lasso = new SingleLoopLasso();
			this._percentIntersect = percentageWithinLasso;
		}

		// Token: 0x06003AAD RID: 15021 RVA: 0x001520D8 File Offset: 0x001506D8
		protected override void AddPointsCore(IEnumerable<Point> points)
		{
			int i = (this._lasso.PointCount != 0) ? (this._lasso.PointCount - 1) : 0;
			this._lasso.AddPoints(points);
			if (this._lasso.IsEmpty || (i == this._lasso.PointCount - 1 && !this._lasso.IsIncrementalLassoDirty) || this.SelectionChanged == null)
			{
				return;
			}
			StrokeCollection strokeCollection = null;
			StrokeCollection strokeCollection2 = null;
			Lasso lasso = new Lasso();
			if (!this._lasso.IsIncrementalLassoDirty)
			{
				if (0 < i)
				{
					lasso.AddPoint(this._lasso[0]);
				}
				while (i < this._lasso.PointCount)
				{
					lasso.AddPoint(this._lasso[i]);
					i++;
				}
			}
			foreach (StrokeInfo strokeInfo in base.StrokeInfos)
			{
				Lasso lasso2;
				if (strokeInfo.IsDirty || this._lasso.IsIncrementalLassoDirty)
				{
					lasso2 = this._lasso;
					strokeInfo.IsDirty = false;
				}
				else
				{
					lasso2 = lasso;
				}
				double num = 0.0;
				if (lasso2.Bounds.IntersectsWith(strokeInfo.StrokeBounds))
				{
					StylusPointCollection stylusPoints = strokeInfo.StylusPoints;
					for (int j = 0; j < stylusPoints.Count; j++)
					{
						if (lasso2.Contains((Point)stylusPoints[j]))
						{
							double pointWeight = strokeInfo.GetPointWeight(j);
							if (lasso2 == this._lasso || this._lasso.Contains((Point)stylusPoints[j]))
							{
								num += pointWeight;
							}
							else
							{
								num -= pointWeight;
							}
						}
					}
				}
				if (num != 0.0 || lasso2 == this._lasso)
				{
					strokeInfo.HitWeight = ((lasso2 == this._lasso) ? num : (strokeInfo.HitWeight + num));
					bool flag = DoubleUtil.GreaterThanOrClose(strokeInfo.HitWeight, strokeInfo.TotalWeight * (double)this._percentIntersect / 100.0 - Stroke.PercentageTolerance);
					if (strokeInfo.IsHit != flag)
					{
						strokeInfo.IsHit = flag;
						if (flag)
						{
							if (strokeCollection == null)
							{
								strokeCollection = new StrokeCollection();
							}
							strokeCollection.Add(strokeInfo.Stroke);
						}
						else
						{
							if (strokeCollection2 == null)
							{
								strokeCollection2 = new StrokeCollection();
							}
							strokeCollection2.Add(strokeInfo.Stroke);
						}
					}
				}
			}
			this._lasso.IsIncrementalLassoDirty = false;
			if (strokeCollection != null || strokeCollection2 != null)
			{
				this.OnSelectionChanged(new LassoSelectionChangedEventArgs(strokeCollection, strokeCollection2));
			}
		}

		// Token: 0x06003AAE RID: 15022 RVA: 0x00152378 File Offset: 0x00150978
		protected void OnSelectionChanged(LassoSelectionChangedEventArgs eventArgs)
		{
			if (this.SelectionChanged != null)
			{
				this.SelectionChanged(this, eventArgs);
			}
		}

		// Token: 0x0400267B RID: 9851
		private Lasso _lasso;

		// Token: 0x0400267C RID: 9852
		private int _percentIntersect;
	}
}
