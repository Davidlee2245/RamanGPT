using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Input;
using System.Windows.Media;
using MS.Internal;
using MS.Internal.Ink;
using MS.Internal.Ink.InkSerializedFormat;
using MS.Internal.PresentationCore;

namespace System.Windows.Ink
{
	// Token: 0x02000340 RID: 832
	public class Stroke : INotifyPropertyChanged
	{
		// Token: 0x0600232B RID: 9003 RVA: 0x000FA745 File Offset: 0x000F8D45
		public Stroke(StylusPointCollection stylusPoints) : this(stylusPoints, new DrawingAttributes(), null)
		{
		}

		// Token: 0x0600232C RID: 9004 RVA: 0x000FA754 File Offset: 0x000F8D54
		public Stroke(StylusPointCollection stylusPoints, DrawingAttributes drawingAttributes) : this(stylusPoints, drawingAttributes, null)
		{
		}

		// Token: 0x0600232D RID: 9005 RVA: 0x000FA760 File Offset: 0x000F8D60
		internal Stroke(StylusPointCollection stylusPoints, DrawingAttributes drawingAttributes, ExtendedPropertyCollection extendedProperties)
		{
			if (stylusPoints == null)
			{
				throw new ArgumentNullException("stylusPoints");
			}
			if (stylusPoints.Count == 0)
			{
				throw new ArgumentException(SR.Get("InvalidStylusPointCollectionZeroCount"), "stylusPoints");
			}
			if (drawingAttributes == null)
			{
				throw new ArgumentNullException("drawingAttributes");
			}
			this._drawingAttributes = drawingAttributes;
			this._stylusPoints = stylusPoints;
			this._extendedProperties = extendedProperties;
			this.Initialize();
		}

		// Token: 0x0600232E RID: 9006 RVA: 0x000FA7F0 File Offset: 0x000F8DF0
		private void Initialize()
		{
			this._drawingAttributes.AttributeChanged += this.DrawingAttributes_Changed;
			this._stylusPoints.Changed += this.StylusPoints_Changed;
			this._stylusPoints.CountGoingToZero += this.StylusPoints_CountGoingToZero;
		}

		// Token: 0x0600232F RID: 9007 RVA: 0x000FA844 File Offset: 0x000F8E44
		public virtual Stroke Clone()
		{
			Stroke stroke = (Stroke)base.MemberwiseClone();
			stroke.DrawingAttributesChanged = null;
			stroke.DrawingAttributesReplaced = null;
			stroke.StylusPointsReplaced = null;
			stroke.StylusPointsChanged = null;
			stroke.PropertyDataChanged = null;
			stroke.Invalidated = null;
			stroke._propertyChanged = null;
			if (this._cloneStylusPoints)
			{
				stroke._stylusPoints = this._stylusPoints.Clone();
			}
			stroke._drawingAttributes = this._drawingAttributes.Clone();
			if (this._extendedProperties != null)
			{
				stroke._extendedProperties = this._extendedProperties.Clone();
			}
			stroke.Initialize();
			stroke._cloneStylusPoints = true;
			return stroke;
		}

		// Token: 0x06002330 RID: 9008 RVA: 0x000FA8E8 File Offset: 0x000F8EE8
		public virtual void Transform(Matrix transformMatrix, bool applyToStylusTip)
		{
			if (transformMatrix.IsIdentity)
			{
				return;
			}
			if (!transformMatrix.HasInverse)
			{
				throw new ArgumentException(SR.Get("MatrixNotInvertible"), "transformMatrix");
			}
			if (MatrixHelper.ContainsNaN(transformMatrix))
			{
				throw new ArgumentException(SR.Get("InvalidMatrixContainsNaN"), "transformMatrix");
			}
			if (MatrixHelper.ContainsInfinity(transformMatrix))
			{
				throw new ArgumentException(SR.Get("InvalidMatrixContainsInfinity"), "transformMatrix");
			}
			this._cachedGeometry = null;
			this._cachedBounds = Rect.Empty;
			if (applyToStylusTip)
			{
				this._delayRaiseInvalidated = true;
			}
			try
			{
				this._stylusPoints.Transform(new MatrixTransform(transformMatrix));
				if (applyToStylusTip)
				{
					Matrix matrix = this._drawingAttributes.StylusTipTransform;
					transformMatrix.OffsetX = 0.0;
					transformMatrix.OffsetY = 0.0;
					matrix *= transformMatrix;
					if (matrix.HasInverse)
					{
						this._drawingAttributes.StylusTipTransform = matrix;
					}
				}
				if (this._delayRaiseInvalidated)
				{
					this.OnInvalidated(EventArgs.Empty);
				}
			}
			finally
			{
				this._delayRaiseInvalidated = false;
			}
		}

		// Token: 0x06002331 RID: 9009 RVA: 0x000FAA00 File Offset: 0x000F9000
		public StylusPointCollection GetBezierStylusPoints()
		{
			if (this._stylusPoints.Count < 2)
			{
				return this._stylusPoints;
			}
			Bezier bezier = new Bezier();
			if (!bezier.ConstructBezierState(this._stylusPoints, (double)this.DrawingAttributes.FittingError))
			{
				return this._stylusPoints.Clone();
			}
			double num = 0.5;
			StylusShape stylusShape = this.DrawingAttributes.StylusShape;
			if (stylusShape != null)
			{
				Rect boundingBox = stylusShape.BoundingBox;
				double num2 = Math.Min(boundingBox.Width, boundingBox.Height);
				num = Math.Log10(num2 + num2);
				num *= StrokeCollectionSerializer.AvalonToHimetricMultiplier / 2.0;
				if (num < 0.5)
				{
					num = 0.5;
				}
			}
			List<Point> bezierPoints = bezier.Flatten(num);
			return this.GetInterpolatedStylusPoints(bezierPoints);
		}

		// Token: 0x06002332 RID: 9010 RVA: 0x000FAAC4 File Offset: 0x000F90C4
		private StylusPointCollection GetInterpolatedStylusPoints(List<Point> bezierPoints)
		{
			StylusPointCollection stylusPointCollection = new StylusPointCollection(this._stylusPoints.Description, bezierPoints.Count);
			this.AddInterpolatedBezierPoint(stylusPointCollection, bezierPoints[0], this._stylusPoints[0].GetAdditionalData(), this._stylusPoints[0].PressureFactor);
			if (bezierPoints.Count == 1)
			{
				return stylusPointCollection;
			}
			double num = 0.0;
			double num2 = 0.0;
			double num3 = this.GetDistanceBetweenPoints((Point)this._stylusPoints[0], (Point)this._stylusPoints[1]);
			int num4 = 1;
			int i = this._stylusPoints.Count;
			for (int j = 1; j < bezierPoints.Count - 1; j++)
			{
				num += this.GetDistanceBetweenPoints(bezierPoints[j - 1], bezierPoints[j]);
				while (i > num4)
				{
					if (num >= num2 && num < num3)
					{
						StylusPoint stylusPoint = this._stylusPoints[num4 - 1];
						float num5 = ((float)num - (float)num2) / ((float)num3 - (float)num2);
						float pressureFactor = stylusPoint.PressureFactor;
						float num6 = this._stylusPoints[num4].PressureFactor - pressureFactor;
						float pressure = num5 * num6 + pressureFactor;
						this.AddInterpolatedBezierPoint(stylusPointCollection, bezierPoints[j], stylusPoint.GetAdditionalData(), pressure);
						break;
					}
					num4++;
					if (i > num4)
					{
						num2 = num3;
						num3 += this.GetDistanceBetweenPoints((Point)this._stylusPoints[num4 - 1], (Point)this._stylusPoints[num4]);
					}
				}
			}
			this.AddInterpolatedBezierPoint(stylusPointCollection, bezierPoints[bezierPoints.Count - 1], this._stylusPoints[i - 1].GetAdditionalData(), this._stylusPoints[i - 1].PressureFactor);
			return stylusPointCollection;
		}

		// Token: 0x06002333 RID: 9011 RVA: 0x000FACAC File Offset: 0x000F92AC
		private double GetDistanceBetweenPoints(Point p1, Point p2)
		{
			return Math.Sqrt((p2 - p1).LengthSquared);
		}

		// Token: 0x06002334 RID: 9012 RVA: 0x000FACD0 File Offset: 0x000F92D0
		private void AddInterpolatedBezierPoint(StylusPointCollection bezierStylusPoints, Point bezierPoint, int[] additionalData, float pressure)
		{
			double x = (bezierPoint.X > StylusPoint.MaxXY) ? StylusPoint.MaxXY : ((bezierPoint.X < StylusPoint.MinXY) ? StylusPoint.MinXY : bezierPoint.X);
			double y = (bezierPoint.Y > StylusPoint.MaxXY) ? StylusPoint.MaxXY : ((bezierPoint.Y < StylusPoint.MinXY) ? StylusPoint.MinXY : bezierPoint.Y);
			StylusPoint item = new StylusPoint(x, y, pressure, bezierStylusPoints.Description, additionalData, false, false);
			bezierStylusPoints.Add(item);
		}

		// Token: 0x06002335 RID: 9013 RVA: 0x000FAD5C File Offset: 0x000F935C
		public void AddPropertyData(Guid propertyDataId, object propertyData)
		{
			DrawingAttributes.ValidateStylusTipTransform(propertyDataId, propertyData);
			object previousValue = null;
			if (this.ContainsPropertyData(propertyDataId))
			{
				previousValue = this.GetPropertyData(propertyDataId);
				this.ExtendedProperties[propertyDataId] = propertyData;
			}
			else
			{
				this.ExtendedProperties.Add(propertyDataId, propertyData);
			}
			this.OnPropertyDataChanged(new PropertyDataChangedEventArgs(propertyDataId, propertyData, previousValue));
		}

		// Token: 0x06002336 RID: 9014 RVA: 0x000FADB0 File Offset: 0x000F93B0
		public void RemovePropertyData(Guid propertyDataId)
		{
			object propertyData = this.GetPropertyData(propertyDataId);
			this.ExtendedProperties.Remove(propertyDataId);
			this.OnPropertyDataChanged(new PropertyDataChangedEventArgs(propertyDataId, null, propertyData));
		}

		// Token: 0x06002337 RID: 9015 RVA: 0x000FADDF File Offset: 0x000F93DF
		public object GetPropertyData(Guid propertyDataId)
		{
			return this.ExtendedProperties[propertyDataId];
		}

		// Token: 0x06002338 RID: 9016 RVA: 0x000FADED File Offset: 0x000F93ED
		public Guid[] GetPropertyDataIds()
		{
			return this.ExtendedProperties.GetGuidArray();
		}

		// Token: 0x06002339 RID: 9017 RVA: 0x000FADFA File Offset: 0x000F93FA
		public bool ContainsPropertyData(Guid propertyDataId)
		{
			return this.ExtendedProperties.Contains(propertyDataId);
		}

		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x0600233A RID: 9018 RVA: 0x000FAE08 File Offset: 0x000F9408
		// (set) Token: 0x0600233B RID: 9019 RVA: 0x000FAE10 File Offset: 0x000F9410
		public DrawingAttributes DrawingAttributes
		{
			get
			{
				return this._drawingAttributes;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this._drawingAttributes.AttributeChanged -= this.DrawingAttributes_Changed;
				DrawingAttributesReplacedEventArgs e = new DrawingAttributesReplacedEventArgs(value, this._drawingAttributes);
				DrawingAttributes drawingAttributes = this._drawingAttributes;
				this._drawingAttributes = value;
				if (!DrawingAttributes.GeometricallyEqual(drawingAttributes, this._drawingAttributes))
				{
					this._cachedGeometry = null;
					this._cachedBounds = Rect.Empty;
				}
				this._drawingAttributes.AttributeChanged += this.DrawingAttributes_Changed;
				this.OnDrawingAttributesReplaced(e);
				this.OnInvalidated(EventArgs.Empty);
				this.OnPropertyChanged("DrawingAttributes");
			}
		}

		// Token: 0x170006F5 RID: 1781
		// (get) Token: 0x0600233C RID: 9020 RVA: 0x000FAEB5 File Offset: 0x000F94B5
		// (set) Token: 0x0600233D RID: 9021 RVA: 0x000FAEC0 File Offset: 0x000F94C0
		public StylusPointCollection StylusPoints
		{
			get
			{
				return this._stylusPoints;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (value.Count == 0)
				{
					throw new ArgumentException(SR.Get("InvalidStylusPointCollectionZeroCount"));
				}
				this._cachedGeometry = null;
				this._cachedBounds = Rect.Empty;
				StylusPointsReplacedEventArgs e = new StylusPointsReplacedEventArgs(value, this._stylusPoints);
				this._stylusPoints.Changed -= this.StylusPoints_Changed;
				this._stylusPoints.CountGoingToZero -= this.StylusPoints_CountGoingToZero;
				this._stylusPoints = value;
				this._stylusPoints.Changed += this.StylusPoints_Changed;
				this._stylusPoints.CountGoingToZero += this.StylusPoints_CountGoingToZero;
				this.OnStylusPointsReplaced(e);
				this.OnInvalidated(EventArgs.Empty);
				this.OnPropertyChanged("StylusPoints");
			}
		}

		// Token: 0x1400015A RID: 346
		// (add) Token: 0x0600233E RID: 9022 RVA: 0x000FAF94 File Offset: 0x000F9594
		// (remove) Token: 0x0600233F RID: 9023 RVA: 0x000FAFCC File Offset: 0x000F95CC
		public event PropertyDataChangedEventHandler DrawingAttributesChanged;

		// Token: 0x1400015B RID: 347
		// (add) Token: 0x06002340 RID: 9024 RVA: 0x000FB004 File Offset: 0x000F9604
		// (remove) Token: 0x06002341 RID: 9025 RVA: 0x000FB03C File Offset: 0x000F963C
		public event DrawingAttributesReplacedEventHandler DrawingAttributesReplaced;

		// Token: 0x1400015C RID: 348
		// (add) Token: 0x06002342 RID: 9026 RVA: 0x000FB074 File Offset: 0x000F9674
		// (remove) Token: 0x06002343 RID: 9027 RVA: 0x000FB0AC File Offset: 0x000F96AC
		public event StylusPointsReplacedEventHandler StylusPointsReplaced;

		// Token: 0x1400015D RID: 349
		// (add) Token: 0x06002344 RID: 9028 RVA: 0x000FB0E4 File Offset: 0x000F96E4
		// (remove) Token: 0x06002345 RID: 9029 RVA: 0x000FB11C File Offset: 0x000F971C
		public event EventHandler StylusPointsChanged;

		// Token: 0x1400015E RID: 350
		// (add) Token: 0x06002346 RID: 9030 RVA: 0x000FB154 File Offset: 0x000F9754
		// (remove) Token: 0x06002347 RID: 9031 RVA: 0x000FB18C File Offset: 0x000F978C
		public event PropertyDataChangedEventHandler PropertyDataChanged;

		// Token: 0x1400015F RID: 351
		// (add) Token: 0x06002348 RID: 9032 RVA: 0x000FB1C4 File Offset: 0x000F97C4
		// (remove) Token: 0x06002349 RID: 9033 RVA: 0x000FB1FC File Offset: 0x000F97FC
		public event EventHandler Invalidated;

		// Token: 0x14000160 RID: 352
		// (add) Token: 0x0600234A RID: 9034 RVA: 0x000FB231 File Offset: 0x000F9831
		// (remove) Token: 0x0600234B RID: 9035 RVA: 0x000FB24A File Offset: 0x000F984A
		event PropertyChangedEventHandler INotifyPropertyChanged.PropertyChanged
		{
			add
			{
				this._propertyChanged = (PropertyChangedEventHandler)Delegate.Combine(this._propertyChanged, value);
			}
			remove
			{
				this._propertyChanged = (PropertyChangedEventHandler)Delegate.Remove(this._propertyChanged, value);
			}
		}

		// Token: 0x0600234C RID: 9036 RVA: 0x000FB263 File Offset: 0x000F9863
		protected virtual void OnDrawingAttributesChanged(PropertyDataChangedEventArgs e)
		{
			if (e == null)
			{
				throw new ArgumentNullException("e", SR.Get("EventArgIsNull"));
			}
			if (this.DrawingAttributesChanged != null)
			{
				this.DrawingAttributesChanged(this, e);
			}
		}

		// Token: 0x0600234D RID: 9037 RVA: 0x000FB292 File Offset: 0x000F9892
		protected virtual void OnDrawingAttributesReplaced(DrawingAttributesReplacedEventArgs e)
		{
			if (e == null)
			{
				throw new ArgumentNullException("e");
			}
			if (this.DrawingAttributesReplaced != null)
			{
				this.DrawingAttributesReplaced(this, e);
			}
		}

		// Token: 0x0600234E RID: 9038 RVA: 0x000FB2B7 File Offset: 0x000F98B7
		protected virtual void OnStylusPointsReplaced(StylusPointsReplacedEventArgs e)
		{
			if (e == null)
			{
				throw new ArgumentNullException("e", SR.Get("EventArgIsNull"));
			}
			if (this.StylusPointsReplaced != null)
			{
				this.StylusPointsReplaced(this, e);
			}
		}

		// Token: 0x0600234F RID: 9039 RVA: 0x000FB2E6 File Offset: 0x000F98E6
		protected virtual void OnStylusPointsChanged(EventArgs e)
		{
			if (e == null)
			{
				throw new ArgumentNullException("e", SR.Get("EventArgIsNull"));
			}
			if (this.StylusPointsChanged != null)
			{
				this.StylusPointsChanged(this, e);
			}
		}

		// Token: 0x06002350 RID: 9040 RVA: 0x000FB315 File Offset: 0x000F9915
		protected virtual void OnPropertyDataChanged(PropertyDataChangedEventArgs e)
		{
			if (e == null)
			{
				throw new ArgumentNullException("e", SR.Get("EventArgIsNull"));
			}
			if (this.PropertyDataChanged != null)
			{
				this.PropertyDataChanged(this, e);
			}
		}

		// Token: 0x06002351 RID: 9041 RVA: 0x000FB344 File Offset: 0x000F9944
		protected virtual void OnInvalidated(EventArgs e)
		{
			if (e == null)
			{
				throw new ArgumentNullException("e", SR.Get("EventArgIsNull"));
			}
			if (this.Invalidated != null)
			{
				this.Invalidated(this, e);
			}
		}

		// Token: 0x06002352 RID: 9042 RVA: 0x000FB373 File Offset: 0x000F9973
		protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
		{
			if (this._propertyChanged != null)
			{
				this._propertyChanged(this, e);
			}
		}

		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x06002353 RID: 9043 RVA: 0x000FB38A File Offset: 0x000F998A
		internal ExtendedPropertyCollection ExtendedProperties
		{
			get
			{
				if (this._extendedProperties == null)
				{
					this._extendedProperties = new ExtendedPropertyCollection();
				}
				return this._extendedProperties;
			}
		}

		// Token: 0x06002354 RID: 9044 RVA: 0x000FB3AC File Offset: 0x000F99AC
		private StrokeCollection Clip(StrokeFIndices[] cutAt)
		{
			StrokeCollection strokeCollection = new StrokeCollection();
			if (cutAt.Length == 0)
			{
				return strokeCollection;
			}
			if (cutAt.Length == 1 && cutAt[0].IsFull)
			{
				strokeCollection.Add(this.Clone());
				return strokeCollection;
			}
			StylusPointCollection sourceStylusPoints = this.StylusPoints;
			if (this.DrawingAttributes.FitToCurve)
			{
				sourceStylusPoints = this.GetBezierStylusPoints();
			}
			foreach (StrokeFIndices strokeFIndices in cutAt)
			{
				if (!DoubleUtil.GreaterThanOrClose(strokeFIndices.BeginFIndex, strokeFIndices.EndFIndex))
				{
					Stroke item = this.Copy(sourceStylusPoints, strokeFIndices.BeginFIndex, strokeFIndices.EndFIndex);
					strokeCollection.Add(item);
				}
			}
			return strokeCollection;
		}

		// Token: 0x06002355 RID: 9045 RVA: 0x000FB450 File Offset: 0x000F9A50
		private StrokeCollection Erase(StrokeFIndices[] cutAt)
		{
			StrokeCollection strokeCollection = new StrokeCollection();
			if (cutAt.Length == 0 || (cutAt.Length == 1 && cutAt[0].IsFull))
			{
				return strokeCollection;
			}
			StylusPointCollection sourceStylusPoints = this.StylusPoints;
			if (this.DrawingAttributes.FitToCurve)
			{
				sourceStylusPoints = this.GetBezierStylusPoints();
			}
			int i = 0;
			double num = StrokeFIndices.BeforeFirst;
			if (cutAt[0].BeginFIndex == StrokeFIndices.BeforeFirst)
			{
				num = cutAt[0].EndFIndex;
				i++;
			}
			while (i < cutAt.Length)
			{
				StrokeFIndices strokeFIndices = cutAt[i];
				if (!DoubleUtil.GreaterThanOrClose(num, strokeFIndices.BeginFIndex))
				{
					Stroke item = this.Copy(sourceStylusPoints, num, strokeFIndices.BeginFIndex);
					strokeCollection.Add(item);
					num = strokeFIndices.EndFIndex;
				}
				i++;
			}
			if (num != StrokeFIndices.AfterLast)
			{
				Stroke item2 = this.Copy(sourceStylusPoints, num, StrokeFIndices.AfterLast);
				strokeCollection.Add(item2);
			}
			return strokeCollection;
		}

		// Token: 0x06002356 RID: 9046 RVA: 0x000FB52C File Offset: 0x000F9B2C
		private Stroke Copy(StylusPointCollection sourceStylusPoints, double beginFIndex, double endFIndex)
		{
			int num = DoubleUtil.AreClose(StrokeFIndices.BeforeFirst, beginFIndex) ? 0 : ((int)Math.Floor(beginFIndex));
			int num2 = DoubleUtil.AreClose(StrokeFIndices.AfterLast, endFIndex) ? (sourceStylusPoints.Count - 1) : ((int)Math.Ceiling(endFIndex));
			int num3 = num2 - num + 1;
			StylusPointCollection stylusPointCollection = new StylusPointCollection(this.StylusPoints.Description, num3);
			for (int i = 0; i < num3; i++)
			{
				StylusPoint item = sourceStylusPoints[i + num];
				stylusPointCollection.Add(item);
			}
			if (!DoubleUtil.AreClose(beginFIndex, StrokeFIndices.BeforeFirst))
			{
				beginFIndex -= (double)num;
			}
			if (!DoubleUtil.AreClose(endFIndex, StrokeFIndices.AfterLast))
			{
				endFIndex -= (double)num;
			}
			if (stylusPointCollection.Count > 1)
			{
				Point point = (Point)stylusPointCollection[0];
				Point point2 = (Point)stylusPointCollection[stylusPointCollection.Count - 1];
				if (!DoubleUtil.AreClose(endFIndex, StrokeFIndices.AfterLast) && !DoubleUtil.AreClose((double)num2, endFIndex))
				{
					double findex = Math.Ceiling(endFIndex) - endFIndex;
					point2 = this.GetIntermediatePoint(stylusPointCollection[stylusPointCollection.Count - 1], stylusPointCollection[stylusPointCollection.Count - 2], findex);
				}
				if (!DoubleUtil.AreClose(beginFIndex, StrokeFIndices.BeforeFirst) && !DoubleUtil.AreClose((double)num, beginFIndex))
				{
					point = this.GetIntermediatePoint(stylusPointCollection[0], stylusPointCollection[1], beginFIndex);
				}
				StylusPoint value = stylusPointCollection[stylusPointCollection.Count - 1];
				value.X = point2.X;
				value.Y = point2.Y;
				stylusPointCollection[stylusPointCollection.Count - 1] = value;
				StylusPoint value2 = stylusPointCollection[0];
				value2.X = point.X;
				value2.Y = point.Y;
				stylusPointCollection[0] = value2;
			}
			Stroke stroke = null;
			try
			{
				this._cloneStylusPoints = false;
				stroke = this.Clone();
				if (stroke.DrawingAttributes.FitToCurve)
				{
					stroke.DrawingAttributes.FitToCurve = false;
				}
				stroke.StylusPoints = stylusPointCollection;
			}
			finally
			{
				this._cloneStylusPoints = true;
			}
			return stroke;
		}

		// Token: 0x06002357 RID: 9047 RVA: 0x000FB734 File Offset: 0x000F9D34
		private Point GetIntermediatePoint(StylusPoint p1, StylusPoint p2, double findex)
		{
			double num = p2.X - p1.X;
			double num2 = p2.Y - p1.Y;
			double num3 = num * findex;
			double num4 = num2 * findex;
			return new Point(p1.X + num3, p1.Y + num4);
		}

		// Token: 0x06002358 RID: 9048 RVA: 0x000FB77E File Offset: 0x000F9D7E
		private void DrawingAttributes_Changed(object sender, PropertyDataChangedEventArgs e)
		{
			if (DrawingAttributes.IsGeometricalDaGuid(e.PropertyGuid))
			{
				this._cachedGeometry = null;
				this._cachedBounds = Rect.Empty;
			}
			this.OnDrawingAttributesChanged(e);
			if (!this._delayRaiseInvalidated)
			{
				this.OnInvalidated(EventArgs.Empty);
			}
		}

		// Token: 0x06002359 RID: 9049 RVA: 0x000FB7B9 File Offset: 0x000F9DB9
		private void StylusPoints_Changed(object sender, EventArgs e)
		{
			this._cachedGeometry = null;
			this._cachedBounds = Rect.Empty;
			this.OnStylusPointsChanged(EventArgs.Empty);
			if (!this._delayRaiseInvalidated)
			{
				this.OnInvalidated(EventArgs.Empty);
			}
		}

		// Token: 0x0600235A RID: 9050 RVA: 0x000FB7EB File Offset: 0x000F9DEB
		private void StylusPoints_CountGoingToZero(object sender, CancelEventArgs e)
		{
			e.Cancel = true;
		}

		// Token: 0x0600235B RID: 9051 RVA: 0x000FB7F4 File Offset: 0x000F9DF4
		private void OnPropertyChanged(string propertyName)
		{
			this.OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
		}

		// Token: 0x0600235C RID: 9052 RVA: 0x000FB804 File Offset: 0x000F9E04
		public virtual Rect GetBounds()
		{
			if (this._cachedBounds.IsEmpty)
			{
				StrokeNodeIterator iterator = StrokeNodeIterator.GetIterator(this, this.DrawingAttributes);
				for (int i = 0; i < iterator.Count; i++)
				{
					this._cachedBounds.Union(iterator[i].GetBounds());
				}
			}
			return this._cachedBounds;
		}

		// Token: 0x0600235D RID: 9053 RVA: 0x000FB85C File Offset: 0x000F9E5C
		public void Draw(DrawingContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			this.Draw(context, this.DrawingAttributes);
		}

		// Token: 0x0600235E RID: 9054 RVA: 0x000FB87C File Offset: 0x000F9E7C
		public void Draw(DrawingContext drawingContext, DrawingAttributes drawingAttributes)
		{
			if (drawingContext == null)
			{
				throw new ArgumentNullException("context");
			}
			if (null == drawingAttributes)
			{
				throw new ArgumentNullException("drawingAttributes");
			}
			if (drawingAttributes.IsHighlighter)
			{
				drawingContext.PushOpacity(StrokeRenderer.HighlighterOpacity);
				try
				{
					this.DrawInternal(drawingContext, StrokeRenderer.GetHighlighterAttributes(this, this.DrawingAttributes), false);
					return;
				}
				finally
				{
					drawingContext.Pop();
				}
			}
			this.DrawInternal(drawingContext, drawingAttributes, false);
		}

		// Token: 0x0600235F RID: 9055 RVA: 0x000FB8F4 File Offset: 0x000F9EF4
		public StrokeCollection GetClipResult(Rect bounds)
		{
			return this.GetClipResult(new Point[]
			{
				bounds.TopLeft,
				bounds.TopRight,
				bounds.BottomRight,
				bounds.BottomLeft
			});
		}

		// Token: 0x06002360 RID: 9056 RVA: 0x000FB948 File Offset: 0x000F9F48
		public StrokeCollection GetClipResult(IEnumerable<Point> lassoPoints)
		{
			if (lassoPoints == null)
			{
				throw new ArgumentNullException("lassoPoints");
			}
			if (IEnumerablePointHelper.GetCount(lassoPoints) == 0)
			{
				throw new ArgumentException(SR.Get("EmptyArray"));
			}
			Lasso lasso = new SingleLoopLasso();
			lasso.AddPoints(lassoPoints);
			return this.Clip(this.HitTest(lasso));
		}

		// Token: 0x06002361 RID: 9057 RVA: 0x000FB998 File Offset: 0x000F9F98
		public StrokeCollection GetEraseResult(Rect bounds)
		{
			return this.GetEraseResult(new Point[]
			{
				bounds.TopLeft,
				bounds.TopRight,
				bounds.BottomRight,
				bounds.BottomLeft
			});
		}

		// Token: 0x06002362 RID: 9058 RVA: 0x000FB9EC File Offset: 0x000F9FEC
		public StrokeCollection GetEraseResult(IEnumerable<Point> lassoPoints)
		{
			if (lassoPoints == null)
			{
				throw new ArgumentNullException("lassoPoints");
			}
			if (IEnumerablePointHelper.GetCount(lassoPoints) == 0)
			{
				throw new ArgumentException(SR.Get("EmptyArray"));
			}
			Lasso lasso = new SingleLoopLasso();
			lasso.AddPoints(lassoPoints);
			return this.Erase(this.HitTest(lasso));
		}

		// Token: 0x06002363 RID: 9059 RVA: 0x000FBA39 File Offset: 0x000FA039
		public StrokeCollection GetEraseResult(IEnumerable<Point> eraserPath, StylusShape eraserShape)
		{
			if (eraserShape == null)
			{
				throw new ArgumentNullException("eraserShape");
			}
			if (eraserPath == null)
			{
				throw new ArgumentNullException("eraserPath");
			}
			return this.Erase(this.EraseTest(eraserPath, eraserShape));
		}

		// Token: 0x06002364 RID: 9060 RVA: 0x000FBA65 File Offset: 0x000FA065
		public bool HitTest(Point point)
		{
			return this.HitTest(new Point[]
			{
				point
			}, new EllipseStylusShape(this.TapHitPointSize, this.TapHitPointSize, this.TapHitRotation));
		}

		// Token: 0x06002365 RID: 9061 RVA: 0x000FBA94 File Offset: 0x000FA094
		public bool HitTest(Point point, double diameter)
		{
			if (double.IsNaN(diameter) || diameter < DrawingAttributes.MinWidth || diameter > DrawingAttributes.MaxWidth)
			{
				throw new ArgumentOutOfRangeException("diameter", SR.Get("InvalidDiameter"));
			}
			return this.HitTest(new Point[]
			{
				point
			}, new EllipseStylusShape(diameter, diameter, this.TapHitRotation));
		}

		// Token: 0x06002366 RID: 9062 RVA: 0x000FBAF0 File Offset: 0x000FA0F0
		public bool HitTest(Rect bounds, int percentageWithinBounds)
		{
			if (percentageWithinBounds < 0 || percentageWithinBounds > 100)
			{
				throw new ArgumentOutOfRangeException("percentageWithinBounds");
			}
			if (percentageWithinBounds == 0)
			{
				return true;
			}
			StrokeInfo strokeInfo = null;
			bool result;
			try
			{
				strokeInfo = new StrokeInfo(this);
				StylusPointCollection stylusPoints = strokeInfo.StylusPoints;
				double num = strokeInfo.TotalWeight * (double)percentageWithinBounds / 100.0 - Stroke.PercentageTolerance;
				for (int i = 0; i < stylusPoints.Count; i++)
				{
					if (bounds.Contains((Point)stylusPoints[i]))
					{
						num -= strokeInfo.GetPointWeight(i);
						if (DoubleUtil.LessThanOrClose(num, 0.0))
						{
							return true;
						}
					}
				}
				result = false;
			}
			finally
			{
				if (strokeInfo != null)
				{
					strokeInfo.Detach();
				}
			}
			return result;
		}

		// Token: 0x06002367 RID: 9063 RVA: 0x000FBBA8 File Offset: 0x000FA1A8
		public bool HitTest(IEnumerable<Point> lassoPoints, int percentageWithinLasso)
		{
			if (lassoPoints == null)
			{
				throw new ArgumentNullException("lassoPoints");
			}
			if (percentageWithinLasso < 0 || percentageWithinLasso > 100)
			{
				throw new ArgumentOutOfRangeException("percentageWithinLasso");
			}
			if (percentageWithinLasso == 0)
			{
				return true;
			}
			StrokeInfo strokeInfo = null;
			bool result;
			try
			{
				strokeInfo = new StrokeInfo(this);
				StylusPointCollection stylusPoints = strokeInfo.StylusPoints;
				double num = strokeInfo.TotalWeight * (double)percentageWithinLasso / 100.0 - Stroke.PercentageTolerance;
				Lasso lasso = new SingleLoopLasso();
				lasso.AddPoints(lassoPoints);
				for (int i = 0; i < stylusPoints.Count; i++)
				{
					if (lasso.Contains((Point)stylusPoints[i]))
					{
						num -= strokeInfo.GetPointWeight(i);
						if (DoubleUtil.LessThan(num, 0.0))
						{
							return true;
						}
					}
				}
				result = false;
			}
			finally
			{
				if (strokeInfo != null)
				{
					strokeInfo.Detach();
				}
			}
			return result;
		}

		// Token: 0x06002368 RID: 9064 RVA: 0x000FBC80 File Offset: 0x000FA280
		public bool HitTest(IEnumerable<Point> path, StylusShape stylusShape)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			if (stylusShape == null)
			{
				throw new ArgumentNullException("stylusShape");
			}
			if (IEnumerablePointHelper.GetCount(path) == 0)
			{
				return false;
			}
			ErasingStroke erasingStroke = new ErasingStroke(stylusShape);
			erasingStroke.MoveTo(path);
			Rect bounds = erasingStroke.Bounds;
			return !bounds.IsEmpty && bounds.IntersectsWith(this.GetBounds()) && erasingStroke.HitTest(StrokeNodeIterator.GetIterator(this, this.DrawingAttributes));
		}

		// Token: 0x06002369 RID: 9065 RVA: 0x000FBCF8 File Offset: 0x000FA2F8
		protected virtual void DrawCore(DrawingContext drawingContext, DrawingAttributes drawingAttributes)
		{
			if (drawingContext == null)
			{
				throw new ArgumentNullException("drawingContext");
			}
			if (null == drawingAttributes)
			{
				throw new ArgumentNullException("drawingAttributes");
			}
			if (this._drawAsHollow)
			{
				DrawingAttributes drawingAttributes2 = drawingAttributes.Clone();
				drawingAttributes2.Height = Math.Max(drawingAttributes2.Height, DrawingAttributes.DefaultHeight);
				drawingAttributes2.Width = Math.Max(drawingAttributes2.Width, DrawingAttributes.DefaultWidth);
				Matrix stylusTipTransform;
				Matrix stylusTipTransform2;
				Stroke.CalcHollowTransforms(drawingAttributes2, out stylusTipTransform, out stylusTipTransform2);
				drawingAttributes2.StylusTipTransform = stylusTipTransform2;
				SolidColorBrush solidColorBrush = new SolidColorBrush(drawingAttributes.Color);
				solidColorBrush.Freeze();
				drawingContext.DrawGeometry(solidColorBrush, null, this.GetGeometry(drawingAttributes2));
				drawingAttributes2.StylusTipTransform = stylusTipTransform;
				drawingContext.DrawGeometry(Brushes.White, null, this.GetGeometry(drawingAttributes2));
				return;
			}
			SolidColorBrush solidColorBrush2 = new SolidColorBrush(drawingAttributes.Color);
			solidColorBrush2.Freeze();
			drawingContext.DrawGeometry(solidColorBrush2, null, this.GetGeometry(drawingAttributes));
		}

		// Token: 0x0600236A RID: 9066 RVA: 0x000FBDD6 File Offset: 0x000FA3D6
		public Geometry GetGeometry()
		{
			return this.GetGeometry(this.DrawingAttributes);
		}

		// Token: 0x0600236B RID: 9067 RVA: 0x000FBDE4 File Offset: 0x000FA3E4
		public Geometry GetGeometry(DrawingAttributes drawingAttributes)
		{
			if (drawingAttributes == null)
			{
				throw new ArgumentNullException("drawingAttributes");
			}
			bool flag = DrawingAttributes.GeometricallyEqual(drawingAttributes, this.DrawingAttributes);
			if (flag && (!flag || this._cachedGeometry != null))
			{
				return this._cachedGeometry;
			}
			Geometry geometry;
			Rect bounds;
			StrokeRenderer.CalcGeometryAndBounds(StrokeNodeIterator.GetIterator(this, drawingAttributes), drawingAttributes, true, out geometry, out bounds);
			if (!flag)
			{
				return geometry;
			}
			this.SetGeometry(geometry);
			this.SetBounds(bounds);
			return geometry;
		}

		// Token: 0x0600236C RID: 9068 RVA: 0x000FBE50 File Offset: 0x000FA450
		[FriendAccessAllowed]
		internal void DrawInternal(DrawingContext dc, DrawingAttributes DrawingAttributes, bool drawAsHollow)
		{
			if (drawAsHollow)
			{
				try
				{
					this._drawAsHollow = true;
					this.DrawCore(dc, DrawingAttributes);
					return;
				}
				finally
				{
					this._drawAsHollow = false;
				}
			}
			this.DrawCore(dc, DrawingAttributes);
		}

		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x0600236D RID: 9069 RVA: 0x000FBE94 File Offset: 0x000FA494
		// (set) Token: 0x0600236E RID: 9070 RVA: 0x000FBE9C File Offset: 0x000FA49C
		[FriendAccessAllowed]
		internal bool IsSelected
		{
			get
			{
				return this._isSelected;
			}
			set
			{
				if (value != this._isSelected)
				{
					this._isSelected = value;
					this.OnInvalidated(EventArgs.Empty);
				}
			}
		}

		// Token: 0x0600236F RID: 9071 RVA: 0x000FBEB9 File Offset: 0x000FA4B9
		internal void SetGeometry(Geometry geometry)
		{
			this._cachedGeometry = geometry;
		}

		// Token: 0x06002370 RID: 9072 RVA: 0x000FBEC2 File Offset: 0x000FA4C2
		internal void SetBounds(Rect newBounds)
		{
			this._cachedBounds = newBounds;
		}

		// Token: 0x06002371 RID: 9073 RVA: 0x000FBECC File Offset: 0x000FA4CC
		internal StrokeIntersection[] EraseTest(IEnumerable<Point> path, StylusShape shape)
		{
			if (IEnumerablePointHelper.GetCount(path) == 0)
			{
				return Array.Empty<StrokeIntersection>();
			}
			ErasingStroke erasingStroke = new ErasingStroke(shape, path);
			List<StrokeIntersection> list = new List<StrokeIntersection>();
			erasingStroke.EraseTest(StrokeNodeIterator.GetIterator(this, this.DrawingAttributes), list);
			return list.ToArray();
		}

		// Token: 0x06002372 RID: 9074 RVA: 0x000FBF10 File Offset: 0x000FA510
		internal StrokeIntersection[] HitTest(Lasso lasso)
		{
			if (lasso.IsEmpty)
			{
				return Array.Empty<StrokeIntersection>();
			}
			if (!lasso.Bounds.IntersectsWith(this.GetBounds()))
			{
				return Array.Empty<StrokeIntersection>();
			}
			return lasso.HitTest(StrokeNodeIterator.GetIterator(this, this.DrawingAttributes));
		}

		// Token: 0x06002373 RID: 9075 RVA: 0x000FBF5C File Offset: 0x000FA55C
		internal StrokeCollection Erase(StrokeIntersection[] cutAt)
		{
			if (cutAt.Length == 0)
			{
				return new StrokeCollection
				{
					this.Clone()
				};
			}
			StrokeFIndices[] hitSegments = StrokeIntersection.GetHitSegments(cutAt);
			return this.Erase(hitSegments);
		}

		// Token: 0x06002374 RID: 9076 RVA: 0x000FBF90 File Offset: 0x000FA590
		internal StrokeCollection Clip(StrokeIntersection[] cutAt)
		{
			if (cutAt.Length == 0)
			{
				return new StrokeCollection();
			}
			StrokeFIndices[] inSegments = StrokeIntersection.GetInSegments(cutAt);
			if (inSegments.Length == 0)
			{
				return new StrokeCollection();
			}
			return this.Clip(inSegments);
		}

		// Token: 0x06002375 RID: 9077 RVA: 0x000FBFC0 File Offset: 0x000FA5C0
		private static void CalcHollowTransforms(DrawingAttributes originalDa, out Matrix innerTransform, out Matrix outerTransform)
		{
			innerTransform = (outerTransform = Matrix.Identity);
			Point point = originalDa.StylusTipTransform.Transform(new Point(originalDa.Width, 0.0));
			Point point2 = originalDa.StylusTipTransform.Transform(new Point(0.0, originalDa.Height));
			double num = Math.Sqrt(point.X * point.X + point.Y * point.Y);
			double num2 = Math.Sqrt(point2.X * point2.X + point2.Y * point2.Y);
			double scaleX = DoubleUtil.GreaterThan(num, Stroke.HollowLineSize) ? ((num - Stroke.HollowLineSize) / num) : 1.0;
			double scaleY = DoubleUtil.GreaterThan(num2, Stroke.HollowLineSize) ? ((num2 - Stroke.HollowLineSize) / num2) : 1.0;
			innerTransform.Scale(scaleX, scaleY);
			innerTransform *= originalDa.StylusTipTransform;
			outerTransform.Scale((num + Stroke.HollowLineSize) / num, (num2 + Stroke.HollowLineSize) / num2);
			outerTransform *= originalDa.StylusTipTransform;
		}

		// Token: 0x04001686 RID: 5766
		private ExtendedPropertyCollection _extendedProperties;

		// Token: 0x04001687 RID: 5767
		private DrawingAttributes _drawingAttributes;

		// Token: 0x04001688 RID: 5768
		private StylusPointCollection _stylusPoints;

		// Token: 0x04001689 RID: 5769
		internal double TapHitPointSize = 1.0;

		// Token: 0x0400168A RID: 5770
		internal double TapHitRotation;

		// Token: 0x0400168B RID: 5771
		private Geometry _cachedGeometry;

		// Token: 0x0400168C RID: 5772
		private bool _isSelected;

		// Token: 0x0400168D RID: 5773
		private bool _drawAsHollow;

		// Token: 0x0400168E RID: 5774
		private bool _cloneStylusPoints = true;

		// Token: 0x0400168F RID: 5775
		private bool _delayRaiseInvalidated;

		// Token: 0x04001690 RID: 5776
		private static readonly double HollowLineSize = 1.0;

		// Token: 0x04001691 RID: 5777
		private Rect _cachedBounds = Rect.Empty;

		// Token: 0x04001692 RID: 5778
		private PropertyChangedEventHandler _propertyChanged;

		// Token: 0x04001693 RID: 5779
		private const string DrawingAttributesName = "DrawingAttributes";

		// Token: 0x04001694 RID: 5780
		private const string StylusPointsName = "StylusPoints";

		// Token: 0x04001695 RID: 5781
		internal static readonly double PercentageTolerance = 0.0001;
	}
}
