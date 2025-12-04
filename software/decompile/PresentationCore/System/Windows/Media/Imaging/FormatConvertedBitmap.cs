using System;
using System.ComponentModel;
using System.Windows.Media.Animation;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Win32.PresentationCore;

namespace System.Windows.Media.Imaging
{
	// Token: 0x02000889 RID: 2185
	public sealed class FormatConvertedBitmap : BitmapSource, ISupportInitialize
	{
		// Token: 0x06005668 RID: 22120 RVA: 0x0014B560 File Offset: 0x00149B60
		public FormatConvertedBitmap() : base(true)
		{
		}

		// Token: 0x06005669 RID: 22121 RVA: 0x001A2F4C File Offset: 0x001A154C
		public FormatConvertedBitmap(BitmapSource source, PixelFormat destinationFormat, BitmapPalette destinationPalette, double alphaThreshold) : base(true)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (alphaThreshold < 0.0 || alphaThreshold > 100.0)
			{
				throw new ArgumentException(SR.Get("Image_AlphaThresholdOutOfRange"));
			}
			this._bitmapInit.BeginInit();
			this.Source = source;
			this.DestinationFormat = destinationFormat;
			this.DestinationPalette = destinationPalette;
			this.AlphaThreshold = alphaThreshold;
			this._bitmapInit.EndInit();
			this.FinalizeCreation();
		}

		// Token: 0x0600566A RID: 22122 RVA: 0x001A0B5C File Offset: 0x0019F15C
		public void BeginInit()
		{
			base.WritePreamble();
			this._bitmapInit.BeginInit();
		}

		// Token: 0x0600566B RID: 22123 RVA: 0x001A1D82 File Offset: 0x001A0382
		public void EndInit()
		{
			base.WritePreamble();
			this._bitmapInit.EndInit();
			this.IsValidForFinalizeCreation(true);
			this.FinalizeCreation();
		}

		// Token: 0x0600566C RID: 22124 RVA: 0x001A2FD1 File Offset: 0x001A15D1
		private void ClonePrequel(FormatConvertedBitmap otherFormatConvertedBitmap)
		{
			this.BeginInit();
		}

		// Token: 0x0600566D RID: 22125 RVA: 0x001A2FD9 File Offset: 0x001A15D9
		private void ClonePostscript(FormatConvertedBitmap otherFormatConvertedBitmap)
		{
			this.EndInit();
		}

		// Token: 0x0600566E RID: 22126 RVA: 0x001A2FE4 File Offset: 0x001A15E4
		internal override void FinalizeCreation()
		{
			this._bitmapInit.EnsureInitializedComplete();
			BitmapSourceSafeMILHandle bitmapSourceSafeMILHandle = null;
			using (FactoryMaker factoryMaker = new FactoryMaker())
			{
				try
				{
					HRESULT.Check(UnsafeNativeMethods.WICImagingFactory.CreateFormatConverter(factoryMaker.ImagingFactoryPtr, out bitmapSourceSafeMILHandle));
					SafeMILHandle bitmapPalette;
					if (this.DestinationPalette != null)
					{
						bitmapPalette = this.DestinationPalette.InternalPalette;
					}
					else
					{
						bitmapPalette = new SafeMILHandle();
					}
					Guid guid = this.DestinationFormat.Guid;
					object syncObject = this._syncObject;
					lock (syncObject)
					{
						HRESULT.Check(UnsafeNativeMethods.WICFormatConverter.Initialize(bitmapSourceSafeMILHandle, this.Source.WicSourceHandle, ref guid, DitherType.DitherTypeErrorDiffusion, bitmapPalette, this.AlphaThreshold, WICPaletteType.WICPaletteTypeOptimal));
					}
					base.WicSourceHandle = bitmapSourceSafeMILHandle;
					this._isSourceCached = false;
				}
				catch
				{
					this._bitmapInit.Reset();
					throw;
				}
				finally
				{
					if (bitmapSourceSafeMILHandle != null)
					{
						bitmapSourceSafeMILHandle.Close();
					}
				}
			}
			base.CreationCompleted = true;
			this.UpdateCachedSettings();
		}

		// Token: 0x0600566F RID: 22127 RVA: 0x001A30F8 File Offset: 0x001A16F8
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

		// Token: 0x06005670 RID: 22128 RVA: 0x001A3148 File Offset: 0x001A1748
		internal override bool IsValidForFinalizeCreation(bool throwIfInvalid)
		{
			if (this.Source != null)
			{
				if (this.DestinationFormat.Palettized)
				{
					if (this.DestinationPalette == null)
					{
						if (throwIfInvalid)
						{
							throw new InvalidOperationException(SR.Get("Image_IndexedPixelFormatRequiresPalette"));
						}
						return false;
					}
					else if (1 << this.DestinationFormat.BitsPerPixel < this.DestinationPalette.Colors.Count)
					{
						if (throwIfInvalid)
						{
							throw new InvalidOperationException(SR.Get("Image_PaletteColorsDoNotMatchFormat"));
						}
						return false;
					}
				}
				return true;
			}
			if (throwIfInvalid)
			{
				throw new InvalidOperationException(SR.Get("Image_NoArgument", new object[]
				{
					"Source"
				}));
			}
			return false;
		}

		// Token: 0x06005671 RID: 22129 RVA: 0x001A31E8 File Offset: 0x001A17E8
		private void DestinationFormatPropertyChangedHook(DependencyPropertyChangedEventArgs e)
		{
			if (!e.IsASubPropertyChange)
			{
				this._destinationFormat = (PixelFormat)e.NewValue;
			}
		}

		// Token: 0x06005672 RID: 22130 RVA: 0x001A3205 File Offset: 0x001A1805
		private void DestinationPalettePropertyChangedHook(DependencyPropertyChangedEventArgs e)
		{
			if (!e.IsASubPropertyChange)
			{
				this._destinationPalette = (e.NewValue as BitmapPalette);
			}
		}

		// Token: 0x06005673 RID: 22131 RVA: 0x001A3222 File Offset: 0x001A1822
		private void AlphaThresholdPropertyChangedHook(DependencyPropertyChangedEventArgs e)
		{
			if (!e.IsASubPropertyChange)
			{
				this._alphaThreshold = (double)e.NewValue;
			}
		}

		// Token: 0x06005674 RID: 22132 RVA: 0x001A3240 File Offset: 0x001A1840
		private static object CoerceSource(DependencyObject d, object value)
		{
			FormatConvertedBitmap formatConvertedBitmap = (FormatConvertedBitmap)d;
			if (!formatConvertedBitmap._bitmapInit.IsInInit)
			{
				return formatConvertedBitmap._source;
			}
			return value;
		}

		// Token: 0x06005675 RID: 22133 RVA: 0x001A326C File Offset: 0x001A186C
		private static object CoerceDestinationFormat(DependencyObject d, object value)
		{
			FormatConvertedBitmap formatConvertedBitmap = (FormatConvertedBitmap)d;
			if (!formatConvertedBitmap._bitmapInit.IsInInit)
			{
				return formatConvertedBitmap._destinationFormat;
			}
			if (((PixelFormat)value).Format != PixelFormatEnum.Default)
			{
				return value;
			}
			if (formatConvertedBitmap.Source != null)
			{
				return formatConvertedBitmap.Source.Format;
			}
			return formatConvertedBitmap._destinationFormat;
		}

		// Token: 0x06005676 RID: 22134 RVA: 0x001A32D0 File Offset: 0x001A18D0
		private static object CoerceDestinationPalette(DependencyObject d, object value)
		{
			FormatConvertedBitmap formatConvertedBitmap = (FormatConvertedBitmap)d;
			if (!formatConvertedBitmap._bitmapInit.IsInInit)
			{
				return formatConvertedBitmap._destinationPalette;
			}
			return value;
		}

		// Token: 0x06005677 RID: 22135 RVA: 0x001A32FC File Offset: 0x001A18FC
		private static object CoerceAlphaThreshold(DependencyObject d, object value)
		{
			FormatConvertedBitmap formatConvertedBitmap = (FormatConvertedBitmap)d;
			if (!formatConvertedBitmap._bitmapInit.IsInInit)
			{
				return formatConvertedBitmap._alphaThreshold;
			}
			return value;
		}

		// Token: 0x06005678 RID: 22136 RVA: 0x001A332A File Offset: 0x001A192A
		public new FormatConvertedBitmap Clone()
		{
			return (FormatConvertedBitmap)base.Clone();
		}

		// Token: 0x06005679 RID: 22137 RVA: 0x001A3337 File Offset: 0x001A1937
		public new FormatConvertedBitmap CloneCurrentValue()
		{
			return (FormatConvertedBitmap)base.CloneCurrentValue();
		}

		// Token: 0x0600567A RID: 22138 RVA: 0x001A3344 File Offset: 0x001A1944
		private static void SourcePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			FormatConvertedBitmap formatConvertedBitmap = (FormatConvertedBitmap)d;
			formatConvertedBitmap.SourcePropertyChangedHook(e);
			if (e.IsASubPropertyChange && e.OldValueSource == e.NewValueSource)
			{
				return;
			}
			formatConvertedBitmap.PropertyChanged(FormatConvertedBitmap.SourceProperty);
		}

		// Token: 0x0600567B RID: 22139 RVA: 0x001A3384 File Offset: 0x001A1984
		private static void DestinationFormatPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			FormatConvertedBitmap formatConvertedBitmap = (FormatConvertedBitmap)d;
			formatConvertedBitmap.DestinationFormatPropertyChangedHook(e);
			formatConvertedBitmap.PropertyChanged(FormatConvertedBitmap.DestinationFormatProperty);
		}

		// Token: 0x0600567C RID: 22140 RVA: 0x001A339D File Offset: 0x001A199D
		private static void DestinationPalettePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			FormatConvertedBitmap formatConvertedBitmap = (FormatConvertedBitmap)d;
			formatConvertedBitmap.DestinationPalettePropertyChangedHook(e);
			formatConvertedBitmap.PropertyChanged(FormatConvertedBitmap.DestinationPaletteProperty);
		}

		// Token: 0x0600567D RID: 22141 RVA: 0x001A33B6 File Offset: 0x001A19B6
		private static void AlphaThresholdPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			FormatConvertedBitmap formatConvertedBitmap = (FormatConvertedBitmap)d;
			formatConvertedBitmap.AlphaThresholdPropertyChangedHook(e);
			formatConvertedBitmap.PropertyChanged(FormatConvertedBitmap.AlphaThresholdProperty);
		}

		// Token: 0x1700122F RID: 4655
		// (get) Token: 0x0600567E RID: 22142 RVA: 0x001A33CF File Offset: 0x001A19CF
		// (set) Token: 0x0600567F RID: 22143 RVA: 0x001A33E1 File Offset: 0x001A19E1
		public BitmapSource Source
		{
			get
			{
				return (BitmapSource)base.GetValue(FormatConvertedBitmap.SourceProperty);
			}
			set
			{
				base.SetValueInternal(FormatConvertedBitmap.SourceProperty, value);
			}
		}

		// Token: 0x17001230 RID: 4656
		// (get) Token: 0x06005680 RID: 22144 RVA: 0x001A33EF File Offset: 0x001A19EF
		// (set) Token: 0x06005681 RID: 22145 RVA: 0x001A3401 File Offset: 0x001A1A01
		public PixelFormat DestinationFormat
		{
			get
			{
				return (PixelFormat)base.GetValue(FormatConvertedBitmap.DestinationFormatProperty);
			}
			set
			{
				base.SetValueInternal(FormatConvertedBitmap.DestinationFormatProperty, value);
			}
		}

		// Token: 0x17001231 RID: 4657
		// (get) Token: 0x06005682 RID: 22146 RVA: 0x001A3414 File Offset: 0x001A1A14
		// (set) Token: 0x06005683 RID: 22147 RVA: 0x001A3426 File Offset: 0x001A1A26
		public BitmapPalette DestinationPalette
		{
			get
			{
				return (BitmapPalette)base.GetValue(FormatConvertedBitmap.DestinationPaletteProperty);
			}
			set
			{
				base.SetValueInternal(FormatConvertedBitmap.DestinationPaletteProperty, value);
			}
		}

		// Token: 0x17001232 RID: 4658
		// (get) Token: 0x06005684 RID: 22148 RVA: 0x001A3434 File Offset: 0x001A1A34
		// (set) Token: 0x06005685 RID: 22149 RVA: 0x001A3446 File Offset: 0x001A1A46
		public double AlphaThreshold
		{
			get
			{
				return (double)base.GetValue(FormatConvertedBitmap.AlphaThresholdProperty);
			}
			set
			{
				base.SetValueInternal(FormatConvertedBitmap.AlphaThresholdProperty, value);
			}
		}

		// Token: 0x06005686 RID: 22150 RVA: 0x001A3459 File Offset: 0x001A1A59
		protected override Freezable CreateInstanceCore()
		{
			return new FormatConvertedBitmap();
		}

		// Token: 0x06005687 RID: 22151 RVA: 0x001A3460 File Offset: 0x001A1A60
		protected override void CloneCore(Freezable source)
		{
			FormatConvertedBitmap otherFormatConvertedBitmap = (FormatConvertedBitmap)source;
			this.ClonePrequel(otherFormatConvertedBitmap);
			base.CloneCore(source);
			this.ClonePostscript(otherFormatConvertedBitmap);
		}

		// Token: 0x06005688 RID: 22152 RVA: 0x001A348C File Offset: 0x001A1A8C
		protected override void CloneCurrentValueCore(Freezable source)
		{
			FormatConvertedBitmap otherFormatConvertedBitmap = (FormatConvertedBitmap)source;
			this.ClonePrequel(otherFormatConvertedBitmap);
			base.CloneCurrentValueCore(source);
			this.ClonePostscript(otherFormatConvertedBitmap);
		}

		// Token: 0x06005689 RID: 22153 RVA: 0x001A34B8 File Offset: 0x001A1AB8
		protected override void GetAsFrozenCore(Freezable source)
		{
			FormatConvertedBitmap otherFormatConvertedBitmap = (FormatConvertedBitmap)source;
			this.ClonePrequel(otherFormatConvertedBitmap);
			base.GetAsFrozenCore(source);
			this.ClonePostscript(otherFormatConvertedBitmap);
		}

		// Token: 0x0600568A RID: 22154 RVA: 0x001A34E4 File Offset: 0x001A1AE4
		protected override void GetCurrentValueAsFrozenCore(Freezable source)
		{
			FormatConvertedBitmap otherFormatConvertedBitmap = (FormatConvertedBitmap)source;
			this.ClonePrequel(otherFormatConvertedBitmap);
			base.GetCurrentValueAsFrozenCore(source);
			this.ClonePostscript(otherFormatConvertedBitmap);
		}

		// Token: 0x0600568B RID: 22155 RVA: 0x001A3510 File Offset: 0x001A1B10
		static FormatConvertedBitmap()
		{
			Type typeFromHandle = typeof(FormatConvertedBitmap);
			FormatConvertedBitmap.SourceProperty = Animatable.RegisterProperty("Source", typeof(BitmapSource), typeFromHandle, null, new PropertyChangedCallback(FormatConvertedBitmap.SourcePropertyChanged), null, false, new CoerceValueCallback(FormatConvertedBitmap.CoerceSource));
			FormatConvertedBitmap.DestinationFormatProperty = Animatable.RegisterProperty("DestinationFormat", typeof(PixelFormat), typeFromHandle, PixelFormats.Pbgra32, new PropertyChangedCallback(FormatConvertedBitmap.DestinationFormatPropertyChanged), null, false, new CoerceValueCallback(FormatConvertedBitmap.CoerceDestinationFormat));
			FormatConvertedBitmap.DestinationPaletteProperty = Animatable.RegisterProperty("DestinationPalette", typeof(BitmapPalette), typeFromHandle, null, new PropertyChangedCallback(FormatConvertedBitmap.DestinationPalettePropertyChanged), null, false, new CoerceValueCallback(FormatConvertedBitmap.CoerceDestinationPalette));
			FormatConvertedBitmap.AlphaThresholdProperty = Animatable.RegisterProperty("AlphaThreshold", typeof(double), typeFromHandle, 0.0, new PropertyChangedCallback(FormatConvertedBitmap.AlphaThresholdPropertyChanged), null, false, new CoerceValueCallback(FormatConvertedBitmap.CoerceAlphaThreshold));
		}

		// Token: 0x0400300E RID: 12302
		private BitmapSource _source;

		// Token: 0x0400300F RID: 12303
		private PixelFormat _destinationFormat;

		// Token: 0x04003010 RID: 12304
		private BitmapPalette _destinationPalette;

		// Token: 0x04003011 RID: 12305
		private double _alphaThreshold;

		// Token: 0x04003012 RID: 12306
		public static readonly DependencyProperty SourceProperty;

		// Token: 0x04003013 RID: 12307
		public static readonly DependencyProperty DestinationFormatProperty;

		// Token: 0x04003014 RID: 12308
		public static readonly DependencyProperty DestinationPaletteProperty;

		// Token: 0x04003015 RID: 12309
		public static readonly DependencyProperty AlphaThresholdProperty;

		// Token: 0x04003016 RID: 12310
		internal static BitmapSource s_Source = null;

		// Token: 0x04003017 RID: 12311
		internal static PixelFormat s_DestinationFormat = PixelFormats.Pbgra32;

		// Token: 0x04003018 RID: 12312
		internal static BitmapPalette s_DestinationPalette = null;

		// Token: 0x04003019 RID: 12313
		internal const double c_AlphaThreshold = 0.0;
	}
}
