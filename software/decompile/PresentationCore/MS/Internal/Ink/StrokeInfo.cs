using System;
using System.Windows;
using System.Windows.Ink;
using System.Windows.Input;

namespace MS.Internal.Ink
{
	// Token: 0x02000345 RID: 837
	internal class StrokeInfo
	{
		// Token: 0x060023BB RID: 9147 RVA: 0x000FD1B0 File Offset: 0x000FB7B0
		internal StrokeInfo(Stroke stroke)
		{
			this._stroke = stroke;
			this._bounds = stroke.GetBounds();
			this._stroke.DrawingAttributesChanged += this.OnStrokeDrawingAttributesChanged;
			this._stroke.StylusPointsReplaced += this.OnStylusPointsReplaced;
			this._stroke.StylusPoints.Changed += this.OnStylusPointsChanged;
			this._stroke.DrawingAttributesReplaced += this.OnDrawingAttributesReplaced;
		}

		// Token: 0x17000708 RID: 1800
		// (get) Token: 0x060023BC RID: 9148 RVA: 0x000FD23E File Offset: 0x000FB83E
		internal Stroke Stroke
		{
			get
			{
				return this._stroke;
			}
		}

		// Token: 0x17000709 RID: 1801
		// (get) Token: 0x060023BD RID: 9149 RVA: 0x000FD246 File Offset: 0x000FB846
		internal Rect StrokeBounds
		{
			get
			{
				return this._bounds;
			}
		}

		// Token: 0x1700070A RID: 1802
		// (get) Token: 0x060023BE RID: 9150 RVA: 0x000FD24E File Offset: 0x000FB84E
		// (set) Token: 0x060023BF RID: 9151 RVA: 0x000FD256 File Offset: 0x000FB856
		internal bool IsDirty
		{
			get
			{
				return this._isDirty;
			}
			set
			{
				this._isDirty = value;
			}
		}

		// Token: 0x1700070B RID: 1803
		// (get) Token: 0x060023C0 RID: 9152 RVA: 0x000FD25F File Offset: 0x000FB85F
		// (set) Token: 0x060023C1 RID: 9153 RVA: 0x000FD267 File Offset: 0x000FB867
		internal bool IsHit
		{
			get
			{
				return this._isHit;
			}
			set
			{
				this._isHit = value;
			}
		}

		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x060023C2 RID: 9154 RVA: 0x000FD270 File Offset: 0x000FB870
		internal StylusPointCollection StylusPoints
		{
			get
			{
				if (this._stylusPoints == null)
				{
					if (this._stroke.DrawingAttributes.FitToCurve)
					{
						this._stylusPoints = this._stroke.GetBezierStylusPoints();
					}
					else
					{
						this._stylusPoints = this._stroke.StylusPoints;
					}
				}
				return this._stylusPoints;
			}
		}

		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x060023C3 RID: 9155 RVA: 0x000FD2C1 File Offset: 0x000FB8C1
		// (set) Token: 0x060023C4 RID: 9156 RVA: 0x000FD2CC File Offset: 0x000FB8CC
		internal double HitWeight
		{
			get
			{
				return this._hitWeight;
			}
			set
			{
				if (DoubleUtil.GreaterThan(value, this.TotalWeight))
				{
					this._hitWeight = this.TotalWeight;
					return;
				}
				if (DoubleUtil.LessThan(value, 0.0))
				{
					this._hitWeight = 0.0;
					return;
				}
				this._hitWeight = value;
			}
		}

		// Token: 0x1700070E RID: 1806
		// (get) Token: 0x060023C5 RID: 9157 RVA: 0x000FD31C File Offset: 0x000FB91C
		internal double TotalWeight
		{
			get
			{
				if (!this._totalWeightCached)
				{
					this._totalWeight = 0.0;
					for (int i = 0; i < this.StylusPoints.Count; i++)
					{
						this._totalWeight += this.GetPointWeight(i);
					}
					this._totalWeightCached = true;
				}
				return this._totalWeight;
			}
		}

		// Token: 0x060023C6 RID: 9158 RVA: 0x000FD378 File Offset: 0x000FB978
		internal double GetPointWeight(int index)
		{
			StylusPointCollection stylusPoints = this.StylusPoints;
			DrawingAttributes drawingAttributes = this.Stroke.DrawingAttributes;
			double num = 0.0;
			if (index == 0)
			{
				num += Math.Sqrt(drawingAttributes.Width * drawingAttributes.Width + drawingAttributes.Height * drawingAttributes.Height) / 2.0;
			}
			else
			{
				num += Math.Sqrt(((Point)stylusPoints[index] - (Point)stylusPoints[index - 1]).LengthSquared) / 2.0;
			}
			if (index == stylusPoints.Count - 1)
			{
				num += Math.Sqrt(drawingAttributes.Width * drawingAttributes.Width + drawingAttributes.Height * drawingAttributes.Height) / 2.0;
			}
			else
			{
				num += Math.Sqrt(((Point)stylusPoints[index + 1] - (Point)stylusPoints[index]).LengthSquared) / 2.0;
			}
			return num;
		}

		// Token: 0x060023C7 RID: 9159 RVA: 0x000FD484 File Offset: 0x000FBA84
		internal void Detach()
		{
			if (this._stroke != null)
			{
				this._stroke.DrawingAttributesChanged -= this.OnStrokeDrawingAttributesChanged;
				this._stroke.StylusPointsReplaced -= this.OnStylusPointsReplaced;
				this._stroke.StylusPoints.Changed -= this.OnStylusPointsChanged;
				this._stroke.DrawingAttributesReplaced -= this.OnDrawingAttributesReplaced;
				this._stroke = null;
			}
		}

		// Token: 0x060023C8 RID: 9160 RVA: 0x000FD501 File Offset: 0x000FBB01
		private void OnStylusPointsChanged(object sender, EventArgs args)
		{
			this.Invalidate();
		}

		// Token: 0x060023C9 RID: 9161 RVA: 0x000FD501 File Offset: 0x000FBB01
		private void OnStylusPointsReplaced(object sender, StylusPointsReplacedEventArgs args)
		{
			this.Invalidate();
		}

		// Token: 0x060023CA RID: 9162 RVA: 0x000FD509 File Offset: 0x000FBB09
		private void OnStrokeDrawingAttributesChanged(object sender, PropertyDataChangedEventArgs args)
		{
			if (DrawingAttributes.IsGeometricalDaGuid(args.PropertyGuid))
			{
				this.Invalidate();
			}
		}

		// Token: 0x060023CB RID: 9163 RVA: 0x000FD51E File Offset: 0x000FBB1E
		private void OnDrawingAttributesReplaced(object sender, DrawingAttributesReplacedEventArgs args)
		{
			if (!DrawingAttributes.GeometricallyEqual(args.NewDrawingAttributes, args.PreviousDrawingAttributes))
			{
				this.Invalidate();
			}
		}

		// Token: 0x060023CC RID: 9164 RVA: 0x000FD539 File Offset: 0x000FBB39
		private void Invalidate()
		{
			this._totalWeightCached = false;
			this._stylusPoints = null;
			this._hitWeight = 0.0;
			this._isDirty = true;
			this._bounds = this._stroke.GetBounds();
		}

		// Token: 0x040016B6 RID: 5814
		private Stroke _stroke;

		// Token: 0x040016B7 RID: 5815
		private Rect _bounds;

		// Token: 0x040016B8 RID: 5816
		private double _hitWeight;

		// Token: 0x040016B9 RID: 5817
		private bool _isHit;

		// Token: 0x040016BA RID: 5818
		private bool _isDirty = true;

		// Token: 0x040016BB RID: 5819
		private StylusPointCollection _stylusPoints;

		// Token: 0x040016BC RID: 5820
		private double _totalWeight;

		// Token: 0x040016BD RID: 5821
		private bool _totalWeightCached;
	}
}
