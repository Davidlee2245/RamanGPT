using System;
using System.ComponentModel;
using System.Windows.Media;
using MS.Internal;
using MS.Internal.Ink.InkSerializedFormat;
using MS.Internal.PresentationCore;

namespace System.Windows.Ink
{
	// Token: 0x02000341 RID: 833
	public class DrawingAttributes : INotifyPropertyChanged
	{
		// Token: 0x06002377 RID: 9079 RVA: 0x000FC129 File Offset: 0x000FA729
		public DrawingAttributes()
		{
			this._extendedProperties = new ExtendedPropertyCollection();
			this.Initialize();
		}

		// Token: 0x06002378 RID: 9080 RVA: 0x000FC14D File Offset: 0x000FA74D
		internal DrawingAttributes(ExtendedPropertyCollection extendedProperties)
		{
			this._extendedProperties = extendedProperties;
			this.Initialize();
		}

		// Token: 0x06002379 RID: 9081 RVA: 0x000FC16D File Offset: 0x000FA76D
		private void Initialize()
		{
			this._extendedProperties.Changed += this.ExtendedPropertiesChanged_EventForwarder;
		}

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x0600237A RID: 9082 RVA: 0x000FC186 File Offset: 0x000FA786
		// (set) Token: 0x0600237B RID: 9083 RVA: 0x000FC1B0 File Offset: 0x000FA7B0
		public Color Color
		{
			get
			{
				if (!this._extendedProperties.Contains(KnownIds.Color))
				{
					return Colors.Black;
				}
				return (Color)this.GetExtendedPropertyBackedProperty(KnownIds.Color);
			}
			set
			{
				this.SetExtendedPropertyBackedProperty(KnownIds.Color, value);
			}
		}

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x0600237C RID: 9084 RVA: 0x000FC1C3 File Offset: 0x000FA7C3
		// (set) Token: 0x0600237D RID: 9085 RVA: 0x000FC1DA File Offset: 0x000FA7DA
		public StylusTip StylusTip
		{
			get
			{
				if (!this._extendedProperties.Contains(KnownIds.StylusTip))
				{
					return StylusTip.Ellipse;
				}
				return StylusTip.Rectangle;
			}
			set
			{
				this.SetExtendedPropertyBackedProperty(KnownIds.StylusTip, value);
			}
		}

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x0600237E RID: 9086 RVA: 0x000FC1ED File Offset: 0x000FA7ED
		// (set) Token: 0x0600237F RID: 9087 RVA: 0x000FC218 File Offset: 0x000FA818
		public Matrix StylusTipTransform
		{
			get
			{
				if (!this._extendedProperties.Contains(KnownIds.StylusTipTransform))
				{
					return Matrix.Identity;
				}
				return (Matrix)this.GetExtendedPropertyBackedProperty(KnownIds.StylusTipTransform);
			}
			set
			{
				Matrix matrix = value;
				if (matrix.OffsetX != 0.0 || matrix.OffsetY != 0.0)
				{
					throw new ArgumentException(SR.Get("InvalidSttValue"), "value");
				}
				this.SetExtendedPropertyBackedProperty(KnownIds.StylusTipTransform, value);
			}
		}

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x06002380 RID: 9088 RVA: 0x000FC271 File Offset: 0x000FA871
		// (set) Token: 0x06002381 RID: 9089 RVA: 0x000FC29B File Offset: 0x000FA89B
		public double Height
		{
			get
			{
				if (!this._extendedProperties.Contains(KnownIds.StylusHeight))
				{
					return DrawingAttributes.DefaultHeight;
				}
				return (double)this.GetExtendedPropertyBackedProperty(KnownIds.StylusHeight);
			}
			set
			{
				if (double.IsNaN(value) || value < DrawingAttributes.MinHeight || value > DrawingAttributes.MaxHeight)
				{
					throw new ArgumentOutOfRangeException("Height", SR.Get("InvalidDrawingAttributesHeight"));
				}
				this.SetExtendedPropertyBackedProperty(KnownIds.StylusHeight, value);
			}
		}

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x06002382 RID: 9090 RVA: 0x000FC2DB File Offset: 0x000FA8DB
		// (set) Token: 0x06002383 RID: 9091 RVA: 0x000FC305 File Offset: 0x000FA905
		public double Width
		{
			get
			{
				if (!this._extendedProperties.Contains(KnownIds.StylusWidth))
				{
					return DrawingAttributes.DefaultWidth;
				}
				return (double)this.GetExtendedPropertyBackedProperty(KnownIds.StylusWidth);
			}
			set
			{
				if (double.IsNaN(value) || value < DrawingAttributes.MinWidth || value > DrawingAttributes.MaxWidth)
				{
					throw new ArgumentOutOfRangeException("Width", SR.Get("InvalidDrawingAttributesWidth"));
				}
				this.SetExtendedPropertyBackedProperty(KnownIds.StylusWidth, value);
			}
		}

		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x06002384 RID: 9092 RVA: 0x000FC348 File Offset: 0x000FA948
		// (set) Token: 0x06002385 RID: 9093 RVA: 0x000FC36C File Offset: 0x000FA96C
		public bool FitToCurve
		{
			get
			{
				DrawingFlags drawingFlags = (DrawingFlags)this.GetExtendedPropertyBackedProperty(KnownIds.DrawingFlags);
				return (drawingFlags & DrawingFlags.FitToCurve) > DrawingFlags.Polyline;
			}
			set
			{
				DrawingFlags drawingFlags = (DrawingFlags)this.GetExtendedPropertyBackedProperty(KnownIds.DrawingFlags);
				if (value)
				{
					drawingFlags |= DrawingFlags.FitToCurve;
				}
				else
				{
					drawingFlags &= ~DrawingFlags.FitToCurve;
				}
				this.SetExtendedPropertyBackedProperty(KnownIds.DrawingFlags, drawingFlags);
			}
		}

		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x06002386 RID: 9094 RVA: 0x000FC3AC File Offset: 0x000FA9AC
		// (set) Token: 0x06002387 RID: 9095 RVA: 0x000FC3D0 File Offset: 0x000FA9D0
		public bool IgnorePressure
		{
			get
			{
				DrawingFlags drawingFlags = (DrawingFlags)this.GetExtendedPropertyBackedProperty(KnownIds.DrawingFlags);
				return (drawingFlags & DrawingFlags.IgnorePressure) > DrawingFlags.Polyline;
			}
			set
			{
				DrawingFlags drawingFlags = (DrawingFlags)this.GetExtendedPropertyBackedProperty(KnownIds.DrawingFlags);
				if (value)
				{
					drawingFlags |= DrawingFlags.IgnorePressure;
				}
				else
				{
					drawingFlags &= ~DrawingFlags.IgnorePressure;
				}
				this.SetExtendedPropertyBackedProperty(KnownIds.DrawingFlags, drawingFlags);
			}
		}

		// Token: 0x170006FF RID: 1791
		// (get) Token: 0x06002388 RID: 9096 RVA: 0x000FC40D File Offset: 0x000FAA0D
		// (set) Token: 0x06002389 RID: 9097 RVA: 0x000FC424 File Offset: 0x000FAA24
		public bool IsHighlighter
		{
			get
			{
				return this._extendedProperties.Contains(KnownIds.IsHighlighter);
			}
			set
			{
				this.SetExtendedPropertyBackedProperty(KnownIds.IsHighlighter, value);
				if (value)
				{
					this._v1RasterOperation = DrawingAttributeSerializer.RasterOperationMaskPen;
					return;
				}
				this._v1RasterOperation = DrawingAttributeSerializer.RasterOperationDefaultV1;
			}
		}

		// Token: 0x0600238A RID: 9098 RVA: 0x000FC451 File Offset: 0x000FAA51
		public void AddPropertyData(Guid propertyDataId, object propertyData)
		{
			DrawingAttributes.ValidateStylusTipTransform(propertyDataId, propertyData);
			this.SetExtendedPropertyBackedProperty(propertyDataId, propertyData);
		}

		// Token: 0x0600238B RID: 9099 RVA: 0x000FC462 File Offset: 0x000FAA62
		public void RemovePropertyData(Guid propertyDataId)
		{
			this.ExtendedProperties.Remove(propertyDataId);
		}

		// Token: 0x0600238C RID: 9100 RVA: 0x000FC470 File Offset: 0x000FAA70
		public object GetPropertyData(Guid propertyDataId)
		{
			return this.GetExtendedPropertyBackedProperty(propertyDataId);
		}

		// Token: 0x0600238D RID: 9101 RVA: 0x000FC479 File Offset: 0x000FAA79
		public Guid[] GetPropertyDataIds()
		{
			return this.ExtendedProperties.GetGuidArray();
		}

		// Token: 0x0600238E RID: 9102 RVA: 0x000FC486 File Offset: 0x000FAA86
		public bool ContainsPropertyData(Guid propertyDataId)
		{
			return this.ExtendedProperties.Contains(propertyDataId);
		}

		// Token: 0x17000700 RID: 1792
		// (get) Token: 0x0600238F RID: 9103 RVA: 0x000FC494 File Offset: 0x000FAA94
		internal ExtendedPropertyCollection ExtendedProperties
		{
			get
			{
				return this._extendedProperties;
			}
		}

		// Token: 0x06002390 RID: 9104 RVA: 0x000FC49C File Offset: 0x000FAA9C
		internal ExtendedPropertyCollection CopyPropertyData()
		{
			return this.ExtendedProperties.Clone();
		}

		// Token: 0x17000701 RID: 1793
		// (get) Token: 0x06002391 RID: 9105 RVA: 0x000FC4AC File Offset: 0x000FAAAC
		internal StylusShape StylusShape
		{
			get
			{
				StylusShape stylusShape;
				if (this.StylusTip == StylusTip.Rectangle)
				{
					stylusShape = new RectangleStylusShape(this.Width, this.Height);
				}
				else
				{
					stylusShape = new EllipseStylusShape(this.Width, this.Height);
				}
				stylusShape.Transform = this.StylusTipTransform;
				return stylusShape;
			}
		}

		// Token: 0x17000702 RID: 1794
		// (get) Token: 0x06002392 RID: 9106 RVA: 0x000FC4F4 File Offset: 0x000FAAF4
		// (set) Token: 0x06002393 RID: 9107 RVA: 0x000FC51F File Offset: 0x000FAB1F
		internal int FittingError
		{
			get
			{
				if (!this._extendedProperties.Contains(KnownIds.CurveFittingError))
				{
					return 0;
				}
				return (int)this._extendedProperties[KnownIds.CurveFittingError];
			}
			set
			{
				this._extendedProperties[KnownIds.CurveFittingError] = value;
			}
		}

		// Token: 0x17000703 RID: 1795
		// (get) Token: 0x06002394 RID: 9108 RVA: 0x000FC537 File Offset: 0x000FAB37
		// (set) Token: 0x06002395 RID: 9109 RVA: 0x000FC549 File Offset: 0x000FAB49
		internal DrawingFlags DrawingFlags
		{
			get
			{
				return (DrawingFlags)this.GetExtendedPropertyBackedProperty(KnownIds.DrawingFlags);
			}
			set
			{
				this.SetExtendedPropertyBackedProperty(KnownIds.DrawingFlags, value);
			}
		}

		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x06002396 RID: 9110 RVA: 0x000FC55C File Offset: 0x000FAB5C
		// (set) Token: 0x06002397 RID: 9111 RVA: 0x000FC564 File Offset: 0x000FAB64
		internal uint RasterOperation
		{
			get
			{
				return this._v1RasterOperation;
			}
			set
			{
				this._v1RasterOperation = value;
			}
		}

		// Token: 0x17000705 RID: 1797
		// (get) Token: 0x06002398 RID: 9112 RVA: 0x000FC56D File Offset: 0x000FAB6D
		// (set) Token: 0x06002399 RID: 9113 RVA: 0x000FC575 File Offset: 0x000FAB75
		internal bool HeightChangedForCompatabity
		{
			get
			{
				return this._heightChangedForCompatabity;
			}
			set
			{
				this._heightChangedForCompatabity = value;
			}
		}

		// Token: 0x14000161 RID: 353
		// (add) Token: 0x0600239A RID: 9114 RVA: 0x000FC57E File Offset: 0x000FAB7E
		// (remove) Token: 0x0600239B RID: 9115 RVA: 0x000FC597 File Offset: 0x000FAB97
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

		// Token: 0x0600239C RID: 9116 RVA: 0x000FC5B0 File Offset: 0x000FABB0
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x0600239D RID: 9117 RVA: 0x000FC5B8 File Offset: 0x000FABB8
		public override bool Equals(object o)
		{
			if (o == null || o.GetType() != base.GetType())
			{
				return false;
			}
			DrawingAttributes drawingAttributes = o as DrawingAttributes;
			return !(drawingAttributes == null) && this._extendedProperties == drawingAttributes._extendedProperties;
		}

		// Token: 0x0600239E RID: 9118 RVA: 0x000FC600 File Offset: 0x000FAC00
		public static bool operator ==(DrawingAttributes first, DrawingAttributes second)
		{
			return (first == null && second == null) || first == second || (first != null && second != null && first.Equals(second));
		}

		// Token: 0x0600239F RID: 9119 RVA: 0x000FC61D File Offset: 0x000FAC1D
		public static bool operator !=(DrawingAttributes first, DrawingAttributes second)
		{
			return !(first == second);
		}

		// Token: 0x060023A0 RID: 9120 RVA: 0x000FC629 File Offset: 0x000FAC29
		public virtual DrawingAttributes Clone()
		{
			DrawingAttributes drawingAttributes = (DrawingAttributes)base.MemberwiseClone();
			drawingAttributes.AttributeChanged = null;
			drawingAttributes.PropertyDataChanged = null;
			drawingAttributes._extendedProperties = this._extendedProperties.Clone();
			drawingAttributes.Initialize();
			return drawingAttributes;
		}

		// Token: 0x14000162 RID: 354
		// (add) Token: 0x060023A1 RID: 9121 RVA: 0x000FC65C File Offset: 0x000FAC5C
		// (remove) Token: 0x060023A2 RID: 9122 RVA: 0x000FC694 File Offset: 0x000FAC94
		public event PropertyDataChangedEventHandler AttributeChanged;

		// Token: 0x060023A3 RID: 9123 RVA: 0x000FC6CC File Offset: 0x000FACCC
		protected virtual void OnAttributeChanged(PropertyDataChangedEventArgs e)
		{
			if (e == null)
			{
				throw new ArgumentNullException("e", SR.Get("EventArgIsNull"));
			}
			try
			{
				this.PrivateNotifyPropertyChanged(e);
			}
			finally
			{
				if (this.AttributeChanged != null)
				{
					this.AttributeChanged(this, e);
				}
			}
		}

		// Token: 0x14000163 RID: 355
		// (add) Token: 0x060023A4 RID: 9124 RVA: 0x000FC724 File Offset: 0x000FAD24
		// (remove) Token: 0x060023A5 RID: 9125 RVA: 0x000FC75C File Offset: 0x000FAD5C
		public event PropertyDataChangedEventHandler PropertyDataChanged;

		// Token: 0x060023A6 RID: 9126 RVA: 0x000FC791 File Offset: 0x000FAD91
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

		// Token: 0x060023A7 RID: 9127 RVA: 0x000FC7C0 File Offset: 0x000FADC0
		protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
		{
			if (this._propertyChanged != null)
			{
				this._propertyChanged(this, e);
			}
		}

		// Token: 0x060023A8 RID: 9128 RVA: 0x000FC7D8 File Offset: 0x000FADD8
		internal static object GetDefaultDrawingAttributeValue(Guid id)
		{
			if (KnownIds.Color == id)
			{
				return Colors.Black;
			}
			if (KnownIds.StylusWidth == id)
			{
				return DrawingAttributes.DefaultWidth;
			}
			if (KnownIds.StylusTip == id)
			{
				return StylusTip.Ellipse;
			}
			if (KnownIds.DrawingFlags == id)
			{
				return DrawingFlags.AntiAliased;
			}
			if (KnownIds.StylusHeight == id)
			{
				return DrawingAttributes.DefaultHeight;
			}
			if (KnownIds.StylusTipTransform == id)
			{
				return Matrix.Identity;
			}
			if (KnownIds.IsHighlighter == id)
			{
				return false;
			}
			return null;
		}

		// Token: 0x060023A9 RID: 9129 RVA: 0x000FC884 File Offset: 0x000FAE84
		internal static void ValidateStylusTipTransform(Guid propertyDataId, object propertyData)
		{
			if (propertyData == null)
			{
				throw new ArgumentNullException("propertyData");
			}
			if (propertyDataId == KnownIds.StylusTipTransform && propertyData.GetType() == typeof(string))
			{
				throw new ArgumentException(SR.Get("InvalidValueType", new object[]
				{
					typeof(Matrix)
				}), "propertyData");
			}
		}

		// Token: 0x060023AA RID: 9130 RVA: 0x000FC8EC File Offset: 0x000FAEEC
		internal static bool RemoveIdFromExtendedProperties(Guid id)
		{
			return KnownIds.Color == id || KnownIds.Transparency == id || KnownIds.StylusWidth == id || KnownIds.DrawingFlags == id || KnownIds.StylusHeight == id || KnownIds.CurveFittingError == id;
		}

		// Token: 0x060023AB RID: 9131 RVA: 0x000FC94C File Offset: 0x000FAF4C
		internal static bool GeometricallyEqual(DrawingAttributes left, DrawingAttributes right)
		{
			return left == right || (left.StylusTip == right.StylusTip && left.StylusTipTransform == right.StylusTipTransform && DoubleUtil.AreClose(left.Width, right.Width) && DoubleUtil.AreClose(left.Height, right.Height) && left.DrawingFlags == right.DrawingFlags);
		}

		// Token: 0x060023AC RID: 9132 RVA: 0x000FC9B8 File Offset: 0x000FAFB8
		internal static bool IsGeometricalDaGuid(Guid guid)
		{
			return guid == KnownIds.StylusHeight || guid == KnownIds.StylusWidth || guid == KnownIds.StylusTipTransform || guid == KnownIds.StylusTip || guid == KnownIds.DrawingFlags;
		}

		// Token: 0x060023AD RID: 9133 RVA: 0x000FCA0C File Offset: 0x000FB00C
		private void ExtendedPropertiesChanged_EventForwarder(object sender, ExtendedPropertiesChangedEventArgs args)
		{
			if (!(args.NewProperty == null))
			{
				if (args.OldProperty == null)
				{
					object defaultDrawingAttributeValue = DrawingAttributes.GetDefaultDrawingAttributeValue(args.NewProperty.Id);
					if (defaultDrawingAttributeValue == null)
					{
						PropertyDataChangedEventArgs e = new PropertyDataChangedEventArgs(args.NewProperty.Id, args.NewProperty.Value, null);
						this.OnPropertyDataChanged(e);
						return;
					}
					if (!defaultDrawingAttributeValue.Equals(args.NewProperty.Value))
					{
						PropertyDataChangedEventArgs e2 = new PropertyDataChangedEventArgs(args.NewProperty.Id, args.NewProperty.Value, defaultDrawingAttributeValue);
						this.OnAttributeChanged(e2);
						return;
					}
				}
				else if (DrawingAttributes.GetDefaultDrawingAttributeValue(args.NewProperty.Id) != null)
				{
					if (!args.NewProperty.Value.Equals(args.OldProperty.Value))
					{
						PropertyDataChangedEventArgs e3 = new PropertyDataChangedEventArgs(args.NewProperty.Id, args.NewProperty.Value, args.OldProperty.Value);
						this.OnAttributeChanged(e3);
						return;
					}
				}
				else if (!args.NewProperty.Value.Equals(args.OldProperty.Value))
				{
					PropertyDataChangedEventArgs e4 = new PropertyDataChangedEventArgs(args.NewProperty.Id, args.NewProperty.Value, args.OldProperty.Value);
					this.OnPropertyDataChanged(e4);
				}
				return;
			}
			object defaultDrawingAttributeValue2 = DrawingAttributes.GetDefaultDrawingAttributeValue(args.OldProperty.Id);
			if (defaultDrawingAttributeValue2 != null)
			{
				ExtendedProperty extendedProperty = new ExtendedProperty(args.OldProperty.Id, defaultDrawingAttributeValue2);
				PropertyDataChangedEventArgs e5 = new PropertyDataChangedEventArgs(args.OldProperty.Id, extendedProperty.Value, args.OldProperty.Value);
				this.OnAttributeChanged(e5);
				return;
			}
			PropertyDataChangedEventArgs e6 = new PropertyDataChangedEventArgs(args.OldProperty.Id, null, args.OldProperty.Value);
			this.OnPropertyDataChanged(e6);
		}

		// Token: 0x060023AE RID: 9134 RVA: 0x000FCBD4 File Offset: 0x000FB1D4
		private void SetExtendedPropertyBackedProperty(Guid id, object value)
		{
			if (this._extendedProperties.Contains(id))
			{
				object defaultDrawingAttributeValue = DrawingAttributes.GetDefaultDrawingAttributeValue(id);
				if (defaultDrawingAttributeValue != null && defaultDrawingAttributeValue.Equals(value))
				{
					this._extendedProperties.Remove(id);
					return;
				}
				if (!this.GetExtendedPropertyBackedProperty(id).Equals(value))
				{
					this._extendedProperties[id] = value;
					return;
				}
			}
			else
			{
				object defaultDrawingAttributeValue2 = DrawingAttributes.GetDefaultDrawingAttributeValue(id);
				if (defaultDrawingAttributeValue2 == null || !defaultDrawingAttributeValue2.Equals(value))
				{
					this._extendedProperties[id] = value;
				}
			}
		}

		// Token: 0x060023AF RID: 9135 RVA: 0x000FCC4C File Offset: 0x000FB24C
		private object GetExtendedPropertyBackedProperty(Guid id)
		{
			if (this._extendedProperties.Contains(id))
			{
				return this._extendedProperties[id];
			}
			if (DrawingAttributes.GetDefaultDrawingAttributeValue(id) != null)
			{
				return DrawingAttributes.GetDefaultDrawingAttributeValue(id);
			}
			throw new ArgumentException(SR.Get("EPGuidNotFound"), "id");
		}

		// Token: 0x060023B0 RID: 9136 RVA: 0x000FCC8C File Offset: 0x000FB28C
		private void PrivateNotifyPropertyChanged(PropertyDataChangedEventArgs e)
		{
			if (e.PropertyGuid == KnownIds.Color)
			{
				this.OnPropertyChanged("Color");
				return;
			}
			if (e.PropertyGuid == KnownIds.StylusTip)
			{
				this.OnPropertyChanged("StylusTip");
				return;
			}
			if (e.PropertyGuid == KnownIds.StylusTipTransform)
			{
				this.OnPropertyChanged("StylusTipTransform");
				return;
			}
			if (e.PropertyGuid == KnownIds.StylusHeight)
			{
				this.OnPropertyChanged("Height");
				return;
			}
			if (e.PropertyGuid == KnownIds.StylusWidth)
			{
				this.OnPropertyChanged("Width");
				return;
			}
			if (e.PropertyGuid == KnownIds.IsHighlighter)
			{
				this.OnPropertyChanged("IsHighlighter");
				return;
			}
			if (e.PropertyGuid == KnownIds.DrawingFlags)
			{
				DrawingFlags drawingFlags = (DrawingFlags)e.PreviousValue ^ (DrawingFlags)e.NewValue;
				if ((drawingFlags & DrawingFlags.FitToCurve) != DrawingFlags.Polyline)
				{
					this.OnPropertyChanged("FitToCurve");
				}
				if ((drawingFlags & DrawingFlags.IgnorePressure) != DrawingFlags.Polyline)
				{
					this.OnPropertyChanged("IgnorePressure");
				}
			}
		}

		// Token: 0x060023B1 RID: 9137 RVA: 0x000FCD95 File Offset: 0x000FB395
		private void OnPropertyChanged(string propertyName)
		{
			this.OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
		}

		// Token: 0x04001698 RID: 5784
		private PropertyChangedEventHandler _propertyChanged;

		// Token: 0x04001699 RID: 5785
		private ExtendedPropertyCollection _extendedProperties;

		// Token: 0x0400169A RID: 5786
		private uint _v1RasterOperation = DrawingAttributeSerializer.RasterOperationDefaultV1;

		// Token: 0x0400169B RID: 5787
		private bool _heightChangedForCompatabity;

		// Token: 0x0400169C RID: 5788
		internal static readonly float StylusPrecision = 1000f;

		// Token: 0x0400169D RID: 5789
		internal static readonly double DefaultWidth = 2.0031496062992127;

		// Token: 0x0400169E RID: 5790
		internal static readonly double DefaultHeight = 2.0031496062992127;

		// Token: 0x0400169F RID: 5791
		public static readonly double MinHeight = 3.77952755905512E-05;

		// Token: 0x040016A0 RID: 5792
		public static readonly double MinWidth = 3.77952755905512E-05;

		// Token: 0x040016A1 RID: 5793
		public static readonly double MaxHeight = 162329.461417323;

		// Token: 0x040016A2 RID: 5794
		public static readonly double MaxWidth = 162329.461417323;
	}
}
