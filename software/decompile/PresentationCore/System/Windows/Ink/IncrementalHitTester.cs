using System;
using System.Collections.Generic;
using System.Windows.Input;
using MS.Internal.Ink;
using MS.Internal.PresentationCore;

namespace System.Windows.Ink
{
	// Token: 0x020005BD RID: 1469
	public abstract class IncrementalHitTester
	{
		// Token: 0x06003AA0 RID: 15008 RVA: 0x00151C26 File Offset: 0x00150226
		public void AddPoint(Point point)
		{
			this.AddPoints(new Point[]
			{
				point
			});
		}

		// Token: 0x06003AA1 RID: 15009 RVA: 0x00151C3C File Offset: 0x0015023C
		public void AddPoints(IEnumerable<Point> points)
		{
			if (points == null)
			{
				throw new ArgumentNullException("points");
			}
			if (IEnumerablePointHelper.GetCount(points) == 0)
			{
				throw new ArgumentException(SR.Get("EmptyArrayNotAllowedAsArgument"), "points");
			}
			if (!this._fValid)
			{
				throw new InvalidOperationException(SR.Get("EndHitTestingCalled"));
			}
			this.AddPointsCore(points);
		}

		// Token: 0x06003AA2 RID: 15010 RVA: 0x00151C94 File Offset: 0x00150294
		public void AddPoints(StylusPointCollection stylusPoints)
		{
			if (stylusPoints == null)
			{
				throw new ArgumentNullException("stylusPoints");
			}
			if (stylusPoints.Count == 0)
			{
				throw new ArgumentException(SR.Get("EmptyArrayNotAllowedAsArgument"), "stylusPoints");
			}
			if (!this._fValid)
			{
				throw new InvalidOperationException(SR.Get("EndHitTestingCalled"));
			}
			Point[] array = new Point[stylusPoints.Count];
			for (int i = 0; i < stylusPoints.Count; i++)
			{
				array[i] = (Point)stylusPoints[i];
			}
			this.AddPointsCore(array);
		}

		// Token: 0x06003AA3 RID: 15011 RVA: 0x00151D1C File Offset: 0x0015031C
		public void EndHitTesting()
		{
			if (this._strokes != null)
			{
				this._strokes.StrokesChangedInternal -= this.OnStrokesChanged;
				this._strokes = null;
				int count = this._strokeInfos.Count;
				for (int i = 0; i < count; i++)
				{
					this._strokeInfos[i].Detach();
				}
				this._strokeInfos = null;
			}
			this._fValid = false;
		}

		// Token: 0x17000C7C RID: 3196
		// (get) Token: 0x06003AA4 RID: 15012 RVA: 0x00151D86 File Offset: 0x00150386
		public bool IsValid
		{
			get
			{
				return this._fValid;
			}
		}

		// Token: 0x06003AA5 RID: 15013 RVA: 0x00151D90 File Offset: 0x00150390
		internal IncrementalHitTester(StrokeCollection strokes)
		{
			this._strokeInfos = new List<StrokeInfo>(strokes.Count);
			for (int i = 0; i < strokes.Count; i++)
			{
				Stroke stroke = strokes[i];
				this._strokeInfos.Add(new StrokeInfo(stroke));
			}
			this._strokes = strokes;
			this._strokes.StrokesChangedInternal += this.OnStrokesChanged;
		}

		// Token: 0x06003AA6 RID: 15014
		protected abstract void AddPointsCore(IEnumerable<Point> points);

		// Token: 0x17000C7D RID: 3197
		// (get) Token: 0x06003AA7 RID: 15015 RVA: 0x00151E03 File Offset: 0x00150403
		internal List<StrokeInfo> StrokeInfos
		{
			get
			{
				return this._strokeInfos;
			}
		}

		// Token: 0x06003AA8 RID: 15016 RVA: 0x00151E0C File Offset: 0x0015040C
		private void OnStrokesChanged(object sender, StrokeCollectionChangedEventArgs args)
		{
			StrokeCollection added = args.Added;
			StrokeCollection removed = args.Removed;
			if (added.Count > 0)
			{
				int num = this._strokes.IndexOf(added[0]);
				for (int i = 0; i < added.Count; i++)
				{
					this._strokeInfos.Insert(num, new StrokeInfo(added[i]));
					num++;
				}
			}
			if (removed.Count > 0)
			{
				StrokeCollection strokeCollection = new StrokeCollection(removed);
				int num2 = 0;
				while (num2 < this._strokeInfos.Count && strokeCollection.Count > 0)
				{
					bool flag = false;
					for (int j = 0; j < strokeCollection.Count; j++)
					{
						if (strokeCollection[j] == this._strokeInfos[num2].Stroke)
						{
							this._strokeInfos.RemoveAt(num2);
							strokeCollection.RemoveAt(j);
							flag = true;
						}
					}
					if (!flag)
					{
						num2++;
					}
				}
			}
			if (this._strokes.Count != this._strokeInfos.Count)
			{
				this.RebuildStrokeInfoCache();
				return;
			}
			for (int k = 0; k < this._strokeInfos.Count; k++)
			{
				if (this._strokeInfos[k].Stroke != this._strokes[k])
				{
					this.RebuildStrokeInfoCache();
					return;
				}
			}
		}

		// Token: 0x06003AA9 RID: 15017 RVA: 0x00151F5C File Offset: 0x0015055C
		private void RebuildStrokeInfoCache()
		{
			List<StrokeInfo> list = new List<StrokeInfo>(this._strokes.Count);
			foreach (Stroke stroke in this._strokes)
			{
				bool flag = false;
				for (int i = 0; i < this._strokeInfos.Count; i++)
				{
					StrokeInfo strokeInfo = this._strokeInfos[i];
					if (strokeInfo != null && stroke == strokeInfo.Stroke)
					{
						list.Add(strokeInfo);
						this._strokeInfos[i] = null;
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					list.Add(new StrokeInfo(stroke));
				}
			}
			for (int j = 0; j < this._strokeInfos.Count; j++)
			{
				StrokeInfo strokeInfo2 = this._strokeInfos[j];
				if (strokeInfo2 != null)
				{
					strokeInfo2.Detach();
				}
			}
			this._strokeInfos = list;
		}

		// Token: 0x04002677 RID: 9847
		private StrokeCollection _strokes;

		// Token: 0x04002678 RID: 9848
		private List<StrokeInfo> _strokeInfos;

		// Token: 0x04002679 RID: 9849
		private bool _fValid = true;
	}
}
