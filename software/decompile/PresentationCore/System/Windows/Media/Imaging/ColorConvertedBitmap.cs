using System;
using System.ComponentModel;
using System.Windows.Media.Animation;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Win32.PresentationCore;

namespace System.Windows.Media.Imaging
{
	// Token: 0x02000888 RID: 2184
	public sealed class ColorConvertedBitmap : BitmapSource, ISupportInitialize
	{
		// Token: 0x06005644 RID: 22084 RVA: 0x0014B560 File Offset: 0x00149B60
		public ColorConvertedBitmap() : base(true)
		{
		}

		// Token: 0x06005645 RID: 22085 RVA: 0x001A2924 File Offset: 0x001A0F24
		public ColorConvertedBitmap(BitmapSource source, ColorContext sourceColorContext, ColorContext destinationColorContext, PixelFormat format) : base(true)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (sourceColorContext == null)
			{
				throw new ArgumentNullException("sourceColorContext");
			}
			if (destinationColorContext == null)
			{
				throw new ArgumentNullException("destinationColorContext");
			}
			this._bitmapInit.BeginInit();
			this.Source = source;
			this.SourceColorContext = sourceColorContext;
			this.DestinationColorContext = destinationColorContext;
			this.DestinationFormat = format;
			this._bitmapInit.EndInit();
			this.FinalizeCreation();
		}

		// Token: 0x06005646 RID: 22086 RVA: 0x001A0B5C File Offset: 0x0019F15C
		public void BeginInit()
		{
			base.WritePreamble();
			this._bitmapInit.BeginInit();
		}

		// Token: 0x06005647 RID: 22087 RVA: 0x001A1D82 File Offset: 0x001A0382
		public void EndInit()
		{
			base.WritePreamble();
			this._bitmapInit.EndInit();
			this.IsValidForFinalizeCreation(true);
			this.FinalizeCreation();
		}

		// Token: 0x06005648 RID: 22088 RVA: 0x001A29A7 File Offset: 0x001A0FA7
		private void ClonePrequel(ColorConvertedBitmap otherColorConvertedBitmap)
		{
			this.BeginInit();
		}

		// Token: 0x06005649 RID: 22089 RVA: 0x001A29AF File Offset: 0x001A0FAF
		private void ClonePostscript(ColorConvertedBitmap otherColorConvertedBitmap)
		{
			this.EndInit();
		}

		// Token: 0x0600564A RID: 22090 RVA: 0x001A29B8 File Offset: 0x001A0FB8
		internal override void FinalizeCreation()
		{
			this._bitmapInit.EnsureInitializedComplete();
			BitmapSourceSafeMILHandle bitmapSourceSafeMILHandle = null;
			HRESULT.Check(UnsafeNativeMethods.WICCodec.CreateColorTransform(out bitmapSourceSafeMILHandle));
			object syncObject = this._syncObject;
			lock (syncObject)
			{
				Guid guid = this.DestinationFormat.Guid;
				HRESULT.Check(UnsafeNativeMethods.WICColorTransform.Initialize(bitmapSourceSafeMILHandle, this.Source.WicSourceHandle, this.SourceColorContext.ColorContextHandle, this.DestinationColorContext.ColorContextHandle, ref guid));
			}
			base.WicSourceHandle = bitmapSourceSafeMILHandle;
			this._isSourceCached = this.Source.IsSourceCached;
			base.CreationCompleted = true;
			this.UpdateCachedSettings();
		}

		// Token: 0x0600564B RID: 22091 RVA: 0x001A2A70 File Offset: 0x001A1070
		private void SourcePropertyChangedHook(DependencyPropertyChangedEventArgs e)
		{
			if (!e.IsASubPropertyChange)
			{
				BitmapSource bitmapSource = e.NewValue as BitmapSource;
				this._source = bitmapSource;
				base.RegisterDownloadEventSource(this._source);
				this._syncObject = ((bitmapSource != null) ? bitmapSource.SyncObject : this._bitmapInit);
			}
		}

		// Token: 0x0600564C RID: 22092 RVA: 0x001A2AC0 File Offset: 0x001A10C0
		internal override bool IsValidForFinalizeCreation(bool throwIfInvalid)
		{
			if (this.Source == null)
			{
				if (throwIfInvalid)
				{
					throw new InvalidOperationException(SR.Get("Image_NoArgument", new object[]
					{
						"Source"
					}));
				}
				return false;
			}
			else if (this.SourceColorContext == null)
			{
				if (throwIfInvalid)
				{
					throw new InvalidOperationException(SR.Get("Color_NullColorContext"));
				}
				return false;
			}
			else
			{
				if (!(this.DestinationColorContext == null))
				{
					return true;
				}
				if (throwIfInvalid)
				{
					throw new InvalidOperationException(SR.Get("Image_NoArgument", new object[]
					{
						"DestinationColorContext"
					}));
				}
				return false;
			}
		}

		// Token: 0x0600564D RID: 22093 RVA: 0x001A2B4D File Offset: 0x001A114D
		private void SourceColorContextPropertyChangedHook(DependencyPropertyChangedEventArgs e)
		{
			if (!e.IsASubPropertyChange)
			{
				this._sourceColorContext = (e.NewValue as ColorContext);
			}
		}

		// Token: 0x0600564E RID: 22094 RVA: 0x001A2B6A File Offset: 0x001A116A
		private void DestinationColorContextPropertyChangedHook(DependencyPropertyChangedEventArgs e)
		{
			if (!e.IsASubPropertyChange)
			{
				this._destinationColorContext = (e.NewValue as ColorContext);
			}
		}

		// Token: 0x0600564F RID: 22095 RVA: 0x001A2B87 File Offset: 0x001A1187
		private void DestinationFormatPropertyChangedHook(DependencyPropertyChangedEventArgs e)
		{
			if (!e.IsASubPropertyChange)
			{
				this._destinationFormat = (PixelFormat)e.NewValue;
			}
		}

		// Token: 0x06005650 RID: 22096 RVA: 0x001A2BA4 File Offset: 0x001A11A4
		private static object CoerceSource(DependencyObject d, object value)
		{
			ColorConvertedBitmap colorConvertedBitmap = (ColorConvertedBitmap)d;
			if (!colorConvertedBitmap._bitmapInit.IsInInit)
			{
				return colorConvertedBitmap._source;
			}
			return value;
		}

		// Token: 0x06005651 RID: 22097 RVA: 0x001A2BD0 File Offset: 0x001A11D0
		private static object CoerceSourceColorContext(DependencyObject d, object value)
		{
			ColorConvertedBitmap colorConvertedBitmap = (ColorConvertedBitmap)d;
			if (!colorConvertedBitmap._bitmapInit.IsInInit)
			{
				return colorConvertedBitmap._sourceColorContext;
			}
			return value;
		}

		// Token: 0x06005652 RID: 22098 RVA: 0x001A2BFC File Offset: 0x001A11FC
		private static object CoerceDestinationColorContext(DependencyObject d, object value)
		{
			ColorConvertedBitmap colorConvertedBitmap = (ColorConvertedBitmap)d;
			if (!colorConvertedBitmap._bitmapInit.IsInInit)
			{
				return colorConvertedBitmap._destinationColorContext;
			}
			return value;
		}

		// Token: 0x06005653 RID: 22099 RVA: 0x001A2C28 File Offset: 0x001A1228
		private static object CoerceDestinationFormat(DependencyObject d, object value)
		{
			ColorConvertedBitmap colorConvertedBitmap = (ColorConvertedBitmap)d;
			if (!colorConvertedBitmap._bitmapInit.IsInInit)
			{
				return colorConvertedBitmap._destinationFormat;
			}
			return value;
		}

		// Token: 0x06005654 RID: 22100 RVA: 0x001A2C56 File Offset: 0x001A1256
		public new ColorConvertedBitmap Clone()
		{
			return (ColorConvertedBitmap)base.Clone();
		}

		// Token: 0x06005655 RID: 22101 RVA: 0x001A2C63 File Offset: 0x001A1263
		public new ColorConvertedBitmap CloneCurrentValue()
		{
			return (ColorConvertedBitmap)base.CloneCurrentValue();
		}

		// Token: 0x06005656 RID: 22102 RVA: 0x001A2C70 File Offset: 0x001A1270
		private static void SourcePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			ColorConvertedBitmap colorConvertedBitmap = (ColorConvertedBitmap)d;
			colorConvertedBitmap.SourcePropertyChangedHook(e);
			if (e.IsASubPropertyChange && e.OldValueSource == e.NewValueSource)
			{
				return;
			}
			colorConvertedBitmap.PropertyChanged(ColorConvertedBitmap.SourceProperty);
		}

		// Token: 0x06005657 RID: 22103 RVA: 0x001A2CB0 File Offset: 0x001A12B0
		private static void SourceColorContextPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			ColorConvertedBitmap colorConvertedBitmap = (ColorConvertedBitmap)d;
			colorConvertedBitmap.SourceColorContextPropertyChangedHook(e);
			colorConvertedBitmap.PropertyChanged(ColorConvertedBitmap.SourceColorContextProperty);
		}

		// Token: 0x06005658 RID: 22104 RVA: 0x001A2CC9 File Offset: 0x001A12C9
		private static void DestinationColorContextPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			ColorConvertedBitmap colorConvertedBitmap = (ColorConvertedBitmap)d;
			colorConvertedBitmap.DestinationColorContextPropertyChangedHook(e);
			colorConvertedBitmap.PropertyChanged(ColorConvertedBitmap.DestinationColorContextProperty);
		}

		// Token: 0x06005659 RID: 22105 RVA: 0x001A2CE2 File Offset: 0x001A12E2
		private static void DestinationFormatPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			ColorConvertedBitmap colorConvertedBitmap = (ColorConvertedBitmap)d;
			colorConvertedBitmap.DestinationFormatPropertyChangedHook(e);
			colorConvertedBitmap.PropertyChanged(ColorConvertedBitmap.DestinationFormatProperty);
		}

		// Token: 0x1700122B RID: 4651
		// (get) Token: 0x0600565A RID: 22106 RVA: 0x001A2CFB File Offset: 0x001A12FB
		// (set) Token: 0x0600565B RID: 22107 RVA: 0x001A2D0D File Offset: 0x001A130D
		public BitmapSource Source
		{
			get
			{
				return (BitmapSource)base.GetValue(ColorConvertedBitmap.SourceProperty);
			}
			set
			{
				base.SetValueInternal(ColorConvertedBitmap.SourceProperty, value);
			}
		}

		// Token: 0x1700122C RID: 4652
		// (get) Token: 0x0600565C RID: 22108 RVA: 0x001A2D1B File Offset: 0x001A131B
		// (set) Token: 0x0600565D RID: 22109 RVA: 0x001A2D2D File Offset: 0x001A132D
		public ColorContext SourceColorContext
		{
			get
			{
				return (ColorContext)base.GetValue(ColorConvertedBitmap.SourceColorContextProperty);
			}
			set
			{
				base.SetValueInternal(ColorConvertedBitmap.SourceColorContextProperty, value);
			}
		}

		// Token: 0x1700122D RID: 4653
		// (get) Token: 0x0600565E RID: 22110 RVA: 0x001A2D3B File Offset: 0x001A133B
		// (set) Token: 0x0600565F RID: 22111 RVA: 0x001A2D4D File Offset: 0x001A134D
		public ColorContext DestinationColorContext
		{
			get
			{
				return (ColorContext)base.GetValue(ColorConvertedBitmap.DestinationColorContextProperty);
			}
			set
			{
				base.SetValueInternal(ColorConvertedBitmap.DestinationColorContextProperty, value);
			}
		}

		// Token: 0x1700122E RID: 4654
		// (get) Token: 0x06005660 RID: 22112 RVA: 0x001A2D5B File Offset: 0x001A135B
		// (set) Token: 0x06005661 RID: 22113 RVA: 0x001A2D6D File Offset: 0x001A136D
		public PixelFormat DestinationFormat
		{
			get
			{
				return (PixelFormat)base.GetValue(ColorConvertedBitmap.DestinationFormatProperty);
			}
			set
			{
				base.SetValueInternal(ColorConvertedBitmap.DestinationFormatProperty, value);
			}
		}

		// Token: 0x06005662 RID: 22114 RVA: 0x001A2D80 File Offset: 0x001A1380
		protected override Freezable CreateInstanceCore()
		{
			return new ColorConvertedBitmap();
		}

		// Token: 0x06005663 RID: 22115 RVA: 0x001A2D88 File Offset: 0x001A1388
		protected override void CloneCore(Freezable source)
		{
			ColorConvertedBitmap otherColorConvertedBitmap = (ColorConvertedBitmap)source;
			this.ClonePrequel(otherColorConvertedBitmap);
			base.CloneCore(source);
			this.ClonePostscript(otherColorConvertedBitmap);
		}

		// Token: 0x06005664 RID: 22116 RVA: 0x001A2DB4 File Offset: 0x001A13B4
		protected override void CloneCurrentValueCore(Freezable source)
		{
			ColorConvertedBitmap otherColorConvertedBitmap = (ColorConvertedBitmap)source;
			this.ClonePrequel(otherColorConvertedBitmap);
			base.CloneCurrentValueCore(source);
			this.ClonePostscript(otherColorConvertedBitmap);
		}

		// Token: 0x06005665 RID: 22117 RVA: 0x001A2DE0 File Offset: 0x001A13E0
		protected override void GetAsFrozenCore(Freezable source)
		{
			ColorConvertedBitmap otherColorConvertedBitmap = (ColorConvertedBitmap)source;
			this.ClonePrequel(otherColorConvertedBitmap);
			base.GetAsFrozenCore(source);
			this.ClonePostscript(otherColorConvertedBitmap);
		}

		// Token: 0x06005666 RID: 22118 RVA: 0x001A2E0C File Offset: 0x001A140C
		protected override void GetCurrentValueAsFrozenCore(Freezable source)
		{
			ColorConvertedBitmap otherColorConvertedBitmap = (ColorConvertedBitmap)source;
			this.ClonePrequel(otherColorConvertedBitmap);
			base.GetCurrentValueAsFrozenCore(source);
			this.ClonePostscript(otherColorConvertedBitmap);
		}

		// Token: 0x06005667 RID: 22119 RVA: 0x001A2E38 File Offset: 0x001A1438
		static ColorConvertedBitmap()
		{
			Type typeFromHandle = typeof(ColorConvertedBitmap);
			ColorConvertedBitmap.SourceProperty = Animatable.RegisterProperty("Source", typeof(BitmapSource), typeFromHandle, null, new PropertyChangedCallback(ColorConvertedBitmap.SourcePropertyChanged), null, false, new CoerceValueCallback(ColorConvertedBitmap.CoerceSource));
			ColorConvertedBitmap.SourceColorContextProperty = Animatable.RegisterProperty("SourceColorContext", typeof(ColorContext), typeFromHandle, null, new PropertyChangedCallback(ColorConvertedBitmap.SourceColorContextPropertyChanged), null, false, new CoerceValueCallback(ColorConvertedBitmap.CoerceSourceColorContext));
			ColorConvertedBitmap.DestinationColorContextProperty = Animatable.RegisterProperty("DestinationColorContext", typeof(ColorContext), typeFromHandle, null, new PropertyChangedCallback(ColorConvertedBitmap.DestinationColorContextPropertyChanged), null, false, new CoerceValueCallback(ColorConvertedBitmap.CoerceDestinationColorContext));
			ColorConvertedBitmap.DestinationFormatProperty = Animatable.RegisterProperty("DestinationFormat", typeof(PixelFormat), typeFromHandle, PixelFormats.Pbgra32, new PropertyChangedCallback(ColorConvertedBitmap.DestinationFormatPropertyChanged), null, false, new CoerceValueCallback(ColorConvertedBitmap.CoerceDestinationFormat));
		}

		// Token: 0x04003002 RID: 12290
		private BitmapSource _source;

		// Token: 0x04003003 RID: 12291
		private ColorContext _sourceColorContext;

		// Token: 0x04003004 RID: 12292
		private ColorContext _destinationColorContext;

		// Token: 0x04003005 RID: 12293
		private PixelFormat _destinationFormat;

		// Token: 0x04003006 RID: 12294
		public static readonly DependencyProperty SourceProperty;

		// Token: 0x04003007 RID: 12295
		public static readonly DependencyProperty SourceColorContextProperty;

		// Token: 0x04003008 RID: 12296
		public static readonly DependencyProperty DestinationColorContextProperty;

		// Token: 0x04003009 RID: 12297
		public static readonly DependencyProperty DestinationFormatProperty;

		// Token: 0x0400300A RID: 12298
		internal static BitmapSource s_Source = null;

		// Token: 0x0400300B RID: 12299
		internal static ColorContext s_SourceColorContext = null;

		// Token: 0x0400300C RID: 12300
		internal static ColorContext s_DestinationColorContext = null;

		// Token: 0x0400300D RID: 12301
		internal static PixelFormat s_DestinationFormat = PixelFormats.Pbgra32;
	}
}
