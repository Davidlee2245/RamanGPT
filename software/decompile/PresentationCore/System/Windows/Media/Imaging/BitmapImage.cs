using System;
using System.ComponentModel;
using System.IO;
using System.Net.Cache;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using MS.Internal;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Imaging
{
	// Token: 0x02000885 RID: 2181
	public sealed class BitmapImage : BitmapSource, ISupportInitialize, IUriContext
	{
		// Token: 0x060055C6 RID: 21958 RVA: 0x0014B560 File Offset: 0x00149B60
		public BitmapImage() : base(true)
		{
		}

		// Token: 0x060055C7 RID: 21959 RVA: 0x001A0B1B File Offset: 0x0019F11B
		public BitmapImage(Uri uriSource) : this(uriSource, null)
		{
		}

		// Token: 0x060055C8 RID: 21960 RVA: 0x001A0B25 File Offset: 0x0019F125
		public BitmapImage(Uri uriSource, RequestCachePolicy uriCachePolicy) : base(true)
		{
			if (uriSource == null)
			{
				throw new ArgumentNullException("uriSource");
			}
			this.BeginInit();
			this.UriSource = uriSource;
			this.UriCachePolicy = uriCachePolicy;
			this.EndInit();
		}

		// Token: 0x060055C9 RID: 21961 RVA: 0x001A0B5C File Offset: 0x0019F15C
		public void BeginInit()
		{
			base.WritePreamble();
			this._bitmapInit.BeginInit();
		}

		// Token: 0x060055CA RID: 21962 RVA: 0x001A0B70 File Offset: 0x0019F170
		public void EndInit()
		{
			base.WritePreamble();
			this._bitmapInit.EndInit();
			if (this.UriSource == null && this.StreamSource == null)
			{
				throw new InvalidOperationException(SR.Get("Image_NeitherArgument", new object[]
				{
					"UriSource",
					"StreamSource"
				}));
			}
			if (this.UriSource != null && !this.UriSource.IsAbsoluteUri && this.CacheOption != BitmapCacheOption.OnLoad)
			{
				base.DelayCreation = true;
			}
			if (!base.DelayCreation && !base.CreationCompleted)
			{
				this.FinalizeCreation();
			}
		}

		// Token: 0x1700121B RID: 4635
		// (get) Token: 0x060055CB RID: 21963 RVA: 0x001A0C0B File Offset: 0x0019F20B
		// (set) Token: 0x060055CC RID: 21964 RVA: 0x001A0C19 File Offset: 0x0019F219
		public Uri BaseUri
		{
			get
			{
				base.ReadPreamble();
				return this._baseUri;
			}
			set
			{
				base.WritePreamble();
				if (!base.CreationCompleted && this._baseUri != value)
				{
					this._baseUri = value;
					base.WritePostscript();
				}
			}
		}

		// Token: 0x1700121C RID: 4636
		// (get) Token: 0x060055CD RID: 21965 RVA: 0x001A0C44 File Offset: 0x0019F244
		public override bool IsDownloading
		{
			get
			{
				base.ReadPreamble();
				return this._isDownloading;
			}
		}

		// Token: 0x1700121D RID: 4637
		// (get) Token: 0x060055CE RID: 21966 RVA: 0x001A0C52 File Offset: 0x0019F252
		public override ImageMetadata Metadata
		{
			get
			{
				throw new NotSupportedException(SR.Get("Image_MetadataNotSupported"));
			}
		}

		// Token: 0x060055CF RID: 21967 RVA: 0x001A0C64 File Offset: 0x0019F264
		internal override bool CanSerializeToString()
		{
			base.ReadPreamble();
			return this.UriSource != null && this.StreamSource == null && this.SourceRect.IsEmpty && this.DecodePixelWidth == 0 && this.DecodePixelHeight == 0 && this.Rotation == Rotation.Rotate0 && this.CreateOptions == BitmapCreateOptions.None && this.CacheOption == BitmapCacheOption.Default && this.UriCachePolicy == null;
		}

		// Token: 0x060055D0 RID: 21968 RVA: 0x001A0CD0 File Offset: 0x0019F2D0
		internal override string ConvertToString(string format, IFormatProvider provider)
		{
			base.ReadPreamble();
			if (!(this.UriSource != null))
			{
				return base.ConvertToString(format, provider);
			}
			if (this._baseUri != null)
			{
				return BindUriHelper.UriToString(new Uri(this._baseUri, this.UriSource));
			}
			return BindUriHelper.UriToString(this.UriSource);
		}

		// Token: 0x060055D1 RID: 21969 RVA: 0x001A0D2A File Offset: 0x0019F32A
		private void ClonePrequel(BitmapImage otherBitmapImage)
		{
			this.BeginInit();
			this._isDownloading = otherBitmapImage._isDownloading;
			this._decoder = otherBitmapImage._decoder;
			this._baseUri = otherBitmapImage._baseUri;
		}

		// Token: 0x060055D2 RID: 21970 RVA: 0x001A0D58 File Offset: 0x0019F358
		private void ClonePostscript(BitmapImage otherBitmapImage)
		{
			if (this._isDownloading)
			{
				this._decoder.DownloadProgress += this.OnDownloadProgress;
				this._decoder.DownloadCompleted += this.OnDownloadCompleted;
				this._decoder.DownloadFailed += this.OnDownloadFailed;
			}
			this.EndInit();
		}

		// Token: 0x060055D3 RID: 21971 RVA: 0x001A0DB8 File Offset: 0x0019F3B8
		private BitmapImage CheckCache(Uri uri)
		{
			if (uri != null)
			{
				WeakReference weakReference = ImagingCache.CheckImageCache(uri) as WeakReference;
				if (weakReference != null)
				{
					BitmapImage bitmapImage = weakReference.Target as BitmapImage;
					if (bitmapImage != null)
					{
						return bitmapImage;
					}
					ImagingCache.RemoveFromImageCache(uri);
				}
			}
			return null;
		}

		// Token: 0x060055D4 RID: 21972 RVA: 0x001A0DF5 File Offset: 0x0019F3F5
		private void InsertInCache(Uri uri)
		{
			if (uri != null)
			{
				ImagingCache.AddToImageCache(uri, new WeakReference(this));
			}
		}

		// Token: 0x060055D5 RID: 21973 RVA: 0x001A0E0C File Offset: 0x0019F40C
		internal override void FinalizeCreation()
		{
			this._bitmapInit.EnsureInitializedComplete();
			Uri uri = this.UriSource;
			if (this._baseUri != null)
			{
				uri = new Uri(this._baseUri, this.UriSource);
			}
			if ((this.CreateOptions & BitmapCreateOptions.IgnoreImageCache) != BitmapCreateOptions.None)
			{
				ImagingCache.RemoveFromImageCache(uri);
			}
			BitmapImage bitmapImage = this.CheckCache(uri);
			if (bitmapImage != null && bitmapImage.CheckAccess() && bitmapImage.SourceRect.Equals(this.SourceRect) && bitmapImage.DecodePixelWidth == this.DecodePixelWidth && bitmapImage.DecodePixelHeight == this.DecodePixelHeight && bitmapImage.Rotation == this.Rotation && (bitmapImage.CreateOptions & BitmapCreateOptions.IgnoreColorProfile) == (this.CreateOptions & BitmapCreateOptions.IgnoreColorProfile))
			{
				this._syncObject = bitmapImage.SyncObject;
				object syncObject = this._syncObject;
				lock (syncObject)
				{
					base.WicSourceHandle = bitmapImage.WicSourceHandle;
					base.IsSourceCached = bitmapImage.IsSourceCached;
					this._convertedDUCEPtr = bitmapImage._convertedDUCEPtr;
					this._cachedBitmapImage = bitmapImage;
				}
				this.UpdateCachedSettings();
				return;
			}
			BitmapDecoder bitmapDecoder = null;
			if (this._decoder == null)
			{
				bitmapDecoder = BitmapDecoder.CreateFromUriOrStream(this._baseUri, this.UriSource, this.StreamSource, this.CreateOptions & ~BitmapCreateOptions.DelayCreation, BitmapCacheOption.None, this._uriCachePolicy, false);
				if (bitmapDecoder.IsDownloading)
				{
					this._isDownloading = true;
					this._decoder = bitmapDecoder;
					bitmapDecoder.DownloadProgress += this.OnDownloadProgress;
					bitmapDecoder.DownloadCompleted += this.OnDownloadCompleted;
					bitmapDecoder.DownloadFailed += this.OnDownloadFailed;
				}
			}
			else
			{
				bitmapDecoder = this._decoder;
				this._decoder = null;
			}
			if (bitmapDecoder.Frames.Count == 0)
			{
				throw new ArgumentException(SR.Get("Image_NoDecodeFrames"));
			}
			BitmapFrame bitmapFrame = bitmapDecoder.Frames[0];
			BitmapSource bitmapSource = bitmapFrame;
			Int32Rect sourceRect = this.SourceRect;
			if (sourceRect.X == 0 && sourceRect.Y == 0 && sourceRect.Width == bitmapSource.PixelWidth && sourceRect.Height == bitmapSource.PixelHeight)
			{
				sourceRect = Int32Rect.Empty;
			}
			if (!sourceRect.IsEmpty)
			{
				CroppedBitmap croppedBitmap = new CroppedBitmap();
				croppedBitmap.BeginInit();
				croppedBitmap.Source = bitmapSource;
				croppedBitmap.SourceRect = sourceRect;
				croppedBitmap.EndInit();
				bitmapSource = croppedBitmap;
				if (this._isDownloading)
				{
					bitmapSource.UnregisterDownloadEventSource();
				}
			}
			int num = this.DecodePixelWidth;
			int num2 = this.DecodePixelHeight;
			if (num == 0 && num2 == 0)
			{
				num = bitmapSource.PixelWidth;
				num2 = bitmapSource.PixelHeight;
			}
			else if (num == 0)
			{
				num = bitmapSource.PixelWidth * num2 / bitmapSource.PixelHeight;
			}
			else if (num2 == 0)
			{
				num2 = bitmapSource.PixelHeight * num / bitmapSource.PixelWidth;
			}
			if (num != bitmapSource.PixelWidth || num2 != bitmapSource.PixelHeight || this.Rotation != Rotation.Rotate0)
			{
				TransformedBitmap transformedBitmap = new TransformedBitmap();
				transformedBitmap.BeginInit();
				transformedBitmap.Source = bitmapSource;
				TransformGroup transformGroup = new TransformGroup();
				if (num != bitmapSource.PixelWidth || num2 != bitmapSource.PixelHeight)
				{
					int pixelWidth = bitmapSource.PixelWidth;
					int pixelHeight = bitmapSource.PixelHeight;
					transformGroup.Children.Add(new ScaleTransform(1.0 * (double)num / (double)pixelWidth, 1.0 * (double)num2 / (double)pixelHeight));
				}
				if (this.Rotation != Rotation.Rotate0)
				{
					double angle = 0.0;
					switch (this.Rotation)
					{
					case Rotation.Rotate0:
						angle = 0.0;
						break;
					case Rotation.Rotate90:
						angle = 90.0;
						break;
					case Rotation.Rotate180:
						angle = 180.0;
						break;
					case Rotation.Rotate270:
						angle = 270.0;
						break;
					}
					transformGroup.Children.Add(new RotateTransform(angle));
				}
				transformedBitmap.Transform = transformGroup;
				transformedBitmap.EndInit();
				bitmapSource = transformedBitmap;
				if (this._isDownloading)
				{
					bitmapSource.UnregisterDownloadEventSource();
				}
			}
			if ((this.CreateOptions & BitmapCreateOptions.IgnoreColorProfile) == BitmapCreateOptions.None && bitmapFrame.ColorContexts != null && bitmapFrame.ColorContexts[0] != null && bitmapFrame.ColorContexts[0].IsValid && bitmapSource.Format.Format != PixelFormatEnum.Default)
			{
				PixelFormat closestDUCEFormat = BitmapSource.GetClosestDUCEFormat(bitmapSource.Format, bitmapSource.Palette);
				bool flag2 = bitmapSource.Format != closestDUCEFormat;
				ColorContext colorContext;
				try
				{
					colorContext = new ColorContext(closestDUCEFormat);
				}
				catch (NotSupportedException)
				{
					colorContext = null;
				}
				if (colorContext != null)
				{
					bool flag3 = false;
					bool flag4 = false;
					try
					{
						bitmapSource = new ColorConvertedBitmap(bitmapSource, bitmapFrame.ColorContexts[0], colorContext, closestDUCEFormat);
						if (this._isDownloading)
						{
							bitmapSource.UnregisterDownloadEventSource();
						}
						flag3 = true;
					}
					catch (NotSupportedException)
					{
					}
					catch (FileFormatException)
					{
						flag4 = true;
					}
					if (!flag3 && !flag4 && flag2)
					{
						bitmapSource = new ColorConvertedBitmap(new FormatConvertedBitmap(bitmapSource, closestDUCEFormat, bitmapSource.Palette, 0.0), bitmapFrame.ColorContexts[0], colorContext, closestDUCEFormat);
						if (this._isDownloading)
						{
							bitmapSource.UnregisterDownloadEventSource();
						}
					}
				}
			}
			if (this.CacheOption != BitmapCacheOption.None)
			{
				try
				{
					bitmapSource = new CachedBitmap(bitmapSource, this.CreateOptions & ~BitmapCreateOptions.DelayCreation, this.CacheOption);
					if (this._isDownloading)
					{
						bitmapSource.UnregisterDownloadEventSource();
					}
				}
				catch (Exception e)
				{
					base.RecoverFromDecodeFailure(e);
					base.CreationCompleted = true;
					return;
				}
			}
			if (bitmapDecoder != null && this.CacheOption == BitmapCacheOption.OnLoad)
			{
				bitmapDecoder.CloseStream();
			}
			else if (this.CacheOption != BitmapCacheOption.OnLoad)
			{
				this._finalSource = bitmapSource;
			}
			base.WicSourceHandle = bitmapSource.WicSourceHandle;
			base.IsSourceCached = bitmapSource.IsSourceCached;
			base.CreationCompleted = true;
			this.UpdateCachedSettings();
			if (!this.IsDownloading)
			{
				this.InsertInCache(uri);
			}
		}

		// Token: 0x060055D6 RID: 21974 RVA: 0x001A1408 File Offset: 0x0019FA08
		private void UriCachePolicyPropertyChangedHook(DependencyPropertyChangedEventArgs e)
		{
			if (!e.IsASubPropertyChange)
			{
				this._uriCachePolicy = (e.NewValue as RequestCachePolicy);
			}
		}

		// Token: 0x060055D7 RID: 21975 RVA: 0x001A1425 File Offset: 0x0019FA25
		private void UriSourcePropertyChangedHook(DependencyPropertyChangedEventArgs e)
		{
			if (!e.IsASubPropertyChange)
			{
				this._uriSource = (e.NewValue as Uri);
			}
		}

		// Token: 0x060055D8 RID: 21976 RVA: 0x001A1442 File Offset: 0x0019FA42
		private void StreamSourcePropertyChangedHook(DependencyPropertyChangedEventArgs e)
		{
			if (!e.IsASubPropertyChange)
			{
				this._streamSource = (e.NewValue as Stream);
			}
		}

		// Token: 0x060055D9 RID: 21977 RVA: 0x001A145F File Offset: 0x0019FA5F
		private void DecodePixelWidthPropertyChangedHook(DependencyPropertyChangedEventArgs e)
		{
			if (!e.IsASubPropertyChange)
			{
				this._decodePixelWidth = (int)e.NewValue;
			}
		}

		// Token: 0x060055DA RID: 21978 RVA: 0x001A147C File Offset: 0x0019FA7C
		private void DecodePixelHeightPropertyChangedHook(DependencyPropertyChangedEventArgs e)
		{
			if (!e.IsASubPropertyChange)
			{
				this._decodePixelHeight = (int)e.NewValue;
			}
		}

		// Token: 0x060055DB RID: 21979 RVA: 0x001A1499 File Offset: 0x0019FA99
		private void RotationPropertyChangedHook(DependencyPropertyChangedEventArgs e)
		{
			if (!e.IsASubPropertyChange)
			{
				this._rotation = (Rotation)e.NewValue;
			}
		}

		// Token: 0x060055DC RID: 21980 RVA: 0x001A14B6 File Offset: 0x0019FAB6
		private void SourceRectPropertyChangedHook(DependencyPropertyChangedEventArgs e)
		{
			if (!e.IsASubPropertyChange)
			{
				this._sourceRect = (Int32Rect)e.NewValue;
			}
		}

		// Token: 0x060055DD RID: 21981 RVA: 0x001A14D4 File Offset: 0x0019FAD4
		private void CreateOptionsPropertyChangedHook(DependencyPropertyChangedEventArgs e)
		{
			BitmapCreateOptions bitmapCreateOptions = (BitmapCreateOptions)e.NewValue;
			this._createOptions = bitmapCreateOptions;
			base.DelayCreation = ((bitmapCreateOptions & BitmapCreateOptions.DelayCreation) > BitmapCreateOptions.None);
		}

		// Token: 0x060055DE RID: 21982 RVA: 0x001A1501 File Offset: 0x0019FB01
		private void CacheOptionPropertyChangedHook(DependencyPropertyChangedEventArgs e)
		{
			if (!e.IsASubPropertyChange)
			{
				this._cacheOption = (BitmapCacheOption)e.NewValue;
			}
		}

		// Token: 0x060055DF RID: 21983 RVA: 0x001A1520 File Offset: 0x0019FB20
		private static object CoerceUriCachePolicy(DependencyObject d, object value)
		{
			BitmapImage bitmapImage = (BitmapImage)d;
			if (!bitmapImage._bitmapInit.IsInInit)
			{
				return bitmapImage._uriCachePolicy;
			}
			return value;
		}

		// Token: 0x060055E0 RID: 21984 RVA: 0x001A154C File Offset: 0x0019FB4C
		private static object CoerceUriSource(DependencyObject d, object value)
		{
			BitmapImage bitmapImage = (BitmapImage)d;
			if (!bitmapImage._bitmapInit.IsInInit)
			{
				return bitmapImage._uriSource;
			}
			return value;
		}

		// Token: 0x060055E1 RID: 21985 RVA: 0x001A1578 File Offset: 0x0019FB78
		private static object CoerceStreamSource(DependencyObject d, object value)
		{
			BitmapImage bitmapImage = (BitmapImage)d;
			if (!bitmapImage._bitmapInit.IsInInit)
			{
				return bitmapImage._streamSource;
			}
			return value;
		}

		// Token: 0x060055E2 RID: 21986 RVA: 0x001A15A4 File Offset: 0x0019FBA4
		private static object CoerceDecodePixelWidth(DependencyObject d, object value)
		{
			BitmapImage bitmapImage = (BitmapImage)d;
			if (!bitmapImage._bitmapInit.IsInInit)
			{
				return bitmapImage._decodePixelWidth;
			}
			return value;
		}

		// Token: 0x060055E3 RID: 21987 RVA: 0x001A15D4 File Offset: 0x0019FBD4
		private static object CoerceDecodePixelHeight(DependencyObject d, object value)
		{
			BitmapImage bitmapImage = (BitmapImage)d;
			if (!bitmapImage._bitmapInit.IsInInit)
			{
				return bitmapImage._decodePixelHeight;
			}
			return value;
		}

		// Token: 0x060055E4 RID: 21988 RVA: 0x001A1604 File Offset: 0x0019FC04
		private static object CoerceRotation(DependencyObject d, object value)
		{
			BitmapImage bitmapImage = (BitmapImage)d;
			if (!bitmapImage._bitmapInit.IsInInit)
			{
				return bitmapImage._rotation;
			}
			return value;
		}

		// Token: 0x060055E5 RID: 21989 RVA: 0x001A1634 File Offset: 0x0019FC34
		private static object CoerceSourceRect(DependencyObject d, object value)
		{
			BitmapImage bitmapImage = (BitmapImage)d;
			if (!bitmapImage._bitmapInit.IsInInit)
			{
				return bitmapImage._sourceRect;
			}
			return value;
		}

		// Token: 0x060055E6 RID: 21990 RVA: 0x001A1664 File Offset: 0x0019FC64
		private static object CoerceCreateOptions(DependencyObject d, object value)
		{
			BitmapImage bitmapImage = (BitmapImage)d;
			if (!bitmapImage._bitmapInit.IsInInit)
			{
				return bitmapImage._createOptions;
			}
			return value;
		}

		// Token: 0x060055E7 RID: 21991 RVA: 0x001A1694 File Offset: 0x0019FC94
		private static object CoerceCacheOption(DependencyObject d, object value)
		{
			BitmapImage bitmapImage = (BitmapImage)d;
			if (!bitmapImage._bitmapInit.IsInInit)
			{
				return bitmapImage._cacheOption;
			}
			return value;
		}

		// Token: 0x060055E8 RID: 21992 RVA: 0x001A16C4 File Offset: 0x0019FCC4
		private void OnDownloadCompleted(object sender, EventArgs e)
		{
			this._isDownloading = false;
			this._decoder.DownloadProgress -= this.OnDownloadProgress;
			this._decoder.DownloadCompleted -= this.OnDownloadCompleted;
			this._decoder.DownloadFailed -= this.OnDownloadFailed;
			if ((this.CreateOptions & BitmapCreateOptions.DelayCreation) != BitmapCreateOptions.None)
			{
				base.DelayCreation = true;
			}
			else
			{
				this.FinalizeCreation();
				this._needsUpdate = true;
				base.RegisterForAsyncUpdateResource();
				base.FireChanged();
			}
			this._downloadEvent.InvokeEvents(this, null);
		}

		// Token: 0x060055E9 RID: 21993 RVA: 0x00123AD9 File Offset: 0x001220D9
		private void OnDownloadProgress(object sender, DownloadProgressEventArgs e)
		{
			this._progressEvent.InvokeEvents(this, e);
		}

		// Token: 0x060055EA RID: 21994 RVA: 0x001A1758 File Offset: 0x0019FD58
		private void OnDownloadFailed(object sender, ExceptionEventArgs e)
		{
			this._isDownloading = false;
			this._decoder.DownloadProgress -= this.OnDownloadProgress;
			this._decoder.DownloadCompleted -= this.OnDownloadCompleted;
			this._decoder.DownloadFailed -= this.OnDownloadFailed;
			this._failedEvent.InvokeEvents(this, e);
		}

		// Token: 0x060055EB RID: 21995 RVA: 0x001A17BE File Offset: 0x0019FDBE
		public new BitmapImage Clone()
		{
			return (BitmapImage)base.Clone();
		}

		// Token: 0x060055EC RID: 21996 RVA: 0x001A17CB File Offset: 0x0019FDCB
		public new BitmapImage CloneCurrentValue()
		{
			return (BitmapImage)base.CloneCurrentValue();
		}

		// Token: 0x060055ED RID: 21997 RVA: 0x001A17D8 File Offset: 0x0019FDD8
		private static void UriCachePolicyPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			BitmapImage bitmapImage = (BitmapImage)d;
			bitmapImage.UriCachePolicyPropertyChangedHook(e);
			bitmapImage.PropertyChanged(BitmapImage.UriCachePolicyProperty);
		}

		// Token: 0x060055EE RID: 21998 RVA: 0x001A17F1 File Offset: 0x0019FDF1
		private static void UriSourcePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			BitmapImage bitmapImage = (BitmapImage)d;
			bitmapImage.UriSourcePropertyChangedHook(e);
			bitmapImage.PropertyChanged(BitmapImage.UriSourceProperty);
		}

		// Token: 0x060055EF RID: 21999 RVA: 0x001A180A File Offset: 0x0019FE0A
		private static void StreamSourcePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			BitmapImage bitmapImage = (BitmapImage)d;
			bitmapImage.StreamSourcePropertyChangedHook(e);
			bitmapImage.PropertyChanged(BitmapImage.StreamSourceProperty);
		}

		// Token: 0x060055F0 RID: 22000 RVA: 0x001A1823 File Offset: 0x0019FE23
		private static void DecodePixelWidthPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			BitmapImage bitmapImage = (BitmapImage)d;
			bitmapImage.DecodePixelWidthPropertyChangedHook(e);
			bitmapImage.PropertyChanged(BitmapImage.DecodePixelWidthProperty);
		}

		// Token: 0x060055F1 RID: 22001 RVA: 0x001A183C File Offset: 0x0019FE3C
		private static void DecodePixelHeightPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			BitmapImage bitmapImage = (BitmapImage)d;
			bitmapImage.DecodePixelHeightPropertyChangedHook(e);
			bitmapImage.PropertyChanged(BitmapImage.DecodePixelHeightProperty);
		}

		// Token: 0x060055F2 RID: 22002 RVA: 0x001A1855 File Offset: 0x0019FE55
		private static void RotationPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			BitmapImage bitmapImage = (BitmapImage)d;
			bitmapImage.RotationPropertyChangedHook(e);
			bitmapImage.PropertyChanged(BitmapImage.RotationProperty);
		}

		// Token: 0x060055F3 RID: 22003 RVA: 0x001A186E File Offset: 0x0019FE6E
		private static void SourceRectPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			BitmapImage bitmapImage = (BitmapImage)d;
			bitmapImage.SourceRectPropertyChangedHook(e);
			bitmapImage.PropertyChanged(BitmapImage.SourceRectProperty);
		}

		// Token: 0x060055F4 RID: 22004 RVA: 0x001A1887 File Offset: 0x0019FE87
		private static void CreateOptionsPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			BitmapImage bitmapImage = (BitmapImage)d;
			bitmapImage.CreateOptionsPropertyChangedHook(e);
			bitmapImage.PropertyChanged(BitmapImage.CreateOptionsProperty);
		}

		// Token: 0x060055F5 RID: 22005 RVA: 0x001A18A0 File Offset: 0x0019FEA0
		private static void CacheOptionPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			BitmapImage bitmapImage = (BitmapImage)d;
			bitmapImage.CacheOptionPropertyChangedHook(e);
			bitmapImage.PropertyChanged(BitmapImage.CacheOptionProperty);
		}

		// Token: 0x1700121E RID: 4638
		// (get) Token: 0x060055F6 RID: 22006 RVA: 0x001A18B9 File Offset: 0x0019FEB9
		// (set) Token: 0x060055F7 RID: 22007 RVA: 0x001A18CB File Offset: 0x0019FECB
		[TypeConverter(typeof(RequestCachePolicyConverter))]
		public RequestCachePolicy UriCachePolicy
		{
			get
			{
				return (RequestCachePolicy)base.GetValue(BitmapImage.UriCachePolicyProperty);
			}
			set
			{
				base.SetValueInternal(BitmapImage.UriCachePolicyProperty, value);
			}
		}

		// Token: 0x1700121F RID: 4639
		// (get) Token: 0x060055F8 RID: 22008 RVA: 0x001A18D9 File Offset: 0x0019FED9
		// (set) Token: 0x060055F9 RID: 22009 RVA: 0x001A18EB File Offset: 0x0019FEEB
		public Uri UriSource
		{
			get
			{
				return (Uri)base.GetValue(BitmapImage.UriSourceProperty);
			}
			set
			{
				base.SetValueInternal(BitmapImage.UriSourceProperty, value);
			}
		}

		// Token: 0x17001220 RID: 4640
		// (get) Token: 0x060055FA RID: 22010 RVA: 0x001A18F9 File Offset: 0x0019FEF9
		// (set) Token: 0x060055FB RID: 22011 RVA: 0x001A190B File Offset: 0x0019FF0B
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Stream StreamSource
		{
			get
			{
				return (Stream)base.GetValue(BitmapImage.StreamSourceProperty);
			}
			set
			{
				base.SetValueInternal(BitmapImage.StreamSourceProperty, value);
			}
		}

		// Token: 0x17001221 RID: 4641
		// (get) Token: 0x060055FC RID: 22012 RVA: 0x001A1919 File Offset: 0x0019FF19
		// (set) Token: 0x060055FD RID: 22013 RVA: 0x001A192B File Offset: 0x0019FF2B
		public int DecodePixelWidth
		{
			get
			{
				return (int)base.GetValue(BitmapImage.DecodePixelWidthProperty);
			}
			set
			{
				base.SetValueInternal(BitmapImage.DecodePixelWidthProperty, value);
			}
		}

		// Token: 0x17001222 RID: 4642
		// (get) Token: 0x060055FE RID: 22014 RVA: 0x001A193E File Offset: 0x0019FF3E
		// (set) Token: 0x060055FF RID: 22015 RVA: 0x001A1950 File Offset: 0x0019FF50
		public int DecodePixelHeight
		{
			get
			{
				return (int)base.GetValue(BitmapImage.DecodePixelHeightProperty);
			}
			set
			{
				base.SetValueInternal(BitmapImage.DecodePixelHeightProperty, value);
			}
		}

		// Token: 0x17001223 RID: 4643
		// (get) Token: 0x06005600 RID: 22016 RVA: 0x001A1963 File Offset: 0x0019FF63
		// (set) Token: 0x06005601 RID: 22017 RVA: 0x001A1975 File Offset: 0x0019FF75
		public Rotation Rotation
		{
			get
			{
				return (Rotation)base.GetValue(BitmapImage.RotationProperty);
			}
			set
			{
				base.SetValueInternal(BitmapImage.RotationProperty, value);
			}
		}

		// Token: 0x17001224 RID: 4644
		// (get) Token: 0x06005602 RID: 22018 RVA: 0x001A1988 File Offset: 0x0019FF88
		// (set) Token: 0x06005603 RID: 22019 RVA: 0x001A199A File Offset: 0x0019FF9A
		public Int32Rect SourceRect
		{
			get
			{
				return (Int32Rect)base.GetValue(BitmapImage.SourceRectProperty);
			}
			set
			{
				base.SetValueInternal(BitmapImage.SourceRectProperty, value);
			}
		}

		// Token: 0x17001225 RID: 4645
		// (get) Token: 0x06005604 RID: 22020 RVA: 0x001A19AD File Offset: 0x0019FFAD
		// (set) Token: 0x06005605 RID: 22021 RVA: 0x001A19BF File Offset: 0x0019FFBF
		public BitmapCreateOptions CreateOptions
		{
			get
			{
				return (BitmapCreateOptions)base.GetValue(BitmapImage.CreateOptionsProperty);
			}
			set
			{
				base.SetValueInternal(BitmapImage.CreateOptionsProperty, value);
			}
		}

		// Token: 0x17001226 RID: 4646
		// (get) Token: 0x06005606 RID: 22022 RVA: 0x001A19D2 File Offset: 0x0019FFD2
		// (set) Token: 0x06005607 RID: 22023 RVA: 0x001A19E4 File Offset: 0x0019FFE4
		public BitmapCacheOption CacheOption
		{
			get
			{
				return (BitmapCacheOption)base.GetValue(BitmapImage.CacheOptionProperty);
			}
			set
			{
				base.SetValueInternal(BitmapImage.CacheOptionProperty, value);
			}
		}

		// Token: 0x06005608 RID: 22024 RVA: 0x001A19F7 File Offset: 0x0019FFF7
		protected override Freezable CreateInstanceCore()
		{
			return new BitmapImage();
		}

		// Token: 0x06005609 RID: 22025 RVA: 0x001A1A00 File Offset: 0x001A0000
		protected override void CloneCore(Freezable source)
		{
			BitmapImage otherBitmapImage = (BitmapImage)source;
			this.ClonePrequel(otherBitmapImage);
			base.CloneCore(source);
			this.ClonePostscript(otherBitmapImage);
		}

		// Token: 0x0600560A RID: 22026 RVA: 0x001A1A2C File Offset: 0x001A002C
		protected override void CloneCurrentValueCore(Freezable source)
		{
			BitmapImage otherBitmapImage = (BitmapImage)source;
			this.ClonePrequel(otherBitmapImage);
			base.CloneCurrentValueCore(source);
			this.ClonePostscript(otherBitmapImage);
		}

		// Token: 0x0600560B RID: 22027 RVA: 0x001A1A58 File Offset: 0x001A0058
		protected override void GetAsFrozenCore(Freezable source)
		{
			BitmapImage otherBitmapImage = (BitmapImage)source;
			this.ClonePrequel(otherBitmapImage);
			base.GetAsFrozenCore(source);
			this.ClonePostscript(otherBitmapImage);
		}

		// Token: 0x0600560C RID: 22028 RVA: 0x001A1A84 File Offset: 0x001A0084
		protected override void GetCurrentValueAsFrozenCore(Freezable source)
		{
			BitmapImage otherBitmapImage = (BitmapImage)source;
			this.ClonePrequel(otherBitmapImage);
			base.GetCurrentValueAsFrozenCore(source);
			this.ClonePostscript(otherBitmapImage);
		}

		// Token: 0x0600560D RID: 22029 RVA: 0x001A1AB0 File Offset: 0x001A00B0
		static BitmapImage()
		{
			Type typeFromHandle = typeof(BitmapImage);
			BitmapImage.UriCachePolicyProperty = Animatable.RegisterProperty("UriCachePolicy", typeof(RequestCachePolicy), typeFromHandle, null, new PropertyChangedCallback(BitmapImage.UriCachePolicyPropertyChanged), null, false, new CoerceValueCallback(BitmapImage.CoerceUriCachePolicy));
			BitmapImage.UriSourceProperty = Animatable.RegisterProperty("UriSource", typeof(Uri), typeFromHandle, null, new PropertyChangedCallback(BitmapImage.UriSourcePropertyChanged), null, false, new CoerceValueCallback(BitmapImage.CoerceUriSource));
			BitmapImage.StreamSourceProperty = Animatable.RegisterProperty("StreamSource", typeof(Stream), typeFromHandle, null, new PropertyChangedCallback(BitmapImage.StreamSourcePropertyChanged), null, false, new CoerceValueCallback(BitmapImage.CoerceStreamSource));
			BitmapImage.DecodePixelWidthProperty = Animatable.RegisterProperty("DecodePixelWidth", typeof(int), typeFromHandle, 0, new PropertyChangedCallback(BitmapImage.DecodePixelWidthPropertyChanged), null, false, new CoerceValueCallback(BitmapImage.CoerceDecodePixelWidth));
			BitmapImage.DecodePixelHeightProperty = Animatable.RegisterProperty("DecodePixelHeight", typeof(int), typeFromHandle, 0, new PropertyChangedCallback(BitmapImage.DecodePixelHeightPropertyChanged), null, false, new CoerceValueCallback(BitmapImage.CoerceDecodePixelHeight));
			BitmapImage.RotationProperty = Animatable.RegisterProperty("Rotation", typeof(Rotation), typeFromHandle, Rotation.Rotate0, new PropertyChangedCallback(BitmapImage.RotationPropertyChanged), new ValidateValueCallback(ValidateEnums.IsRotationValid), false, new CoerceValueCallback(BitmapImage.CoerceRotation));
			BitmapImage.SourceRectProperty = Animatable.RegisterProperty("SourceRect", typeof(Int32Rect), typeFromHandle, Int32Rect.Empty, new PropertyChangedCallback(BitmapImage.SourceRectPropertyChanged), null, false, new CoerceValueCallback(BitmapImage.CoerceSourceRect));
			BitmapImage.CreateOptionsProperty = Animatable.RegisterProperty("CreateOptions", typeof(BitmapCreateOptions), typeFromHandle, BitmapCreateOptions.None, new PropertyChangedCallback(BitmapImage.CreateOptionsPropertyChanged), null, false, new CoerceValueCallback(BitmapImage.CoerceCreateOptions));
			BitmapImage.CacheOptionProperty = Animatable.RegisterProperty("CacheOption", typeof(BitmapCacheOption), typeFromHandle, BitmapCacheOption.Default, new PropertyChangedCallback(BitmapImage.CacheOptionPropertyChanged), null, false, new CoerceValueCallback(BitmapImage.CoerceCacheOption));
		}

		// Token: 0x04002FD6 RID: 12246
		private Uri _baseUri;

		// Token: 0x04002FD7 RID: 12247
		private bool _isDownloading;

		// Token: 0x04002FD8 RID: 12248
		private BitmapDecoder _decoder;

		// Token: 0x04002FD9 RID: 12249
		private RequestCachePolicy _uriCachePolicy;

		// Token: 0x04002FDA RID: 12250
		private Uri _uriSource;

		// Token: 0x04002FDB RID: 12251
		private Stream _streamSource;

		// Token: 0x04002FDC RID: 12252
		private int _decodePixelWidth;

		// Token: 0x04002FDD RID: 12253
		private int _decodePixelHeight;

		// Token: 0x04002FDE RID: 12254
		private Rotation _rotation;

		// Token: 0x04002FDF RID: 12255
		private Int32Rect _sourceRect;

		// Token: 0x04002FE0 RID: 12256
		private BitmapCreateOptions _createOptions;

		// Token: 0x04002FE1 RID: 12257
		private BitmapCacheOption _cacheOption;

		// Token: 0x04002FE2 RID: 12258
		private BitmapSource _finalSource;

		// Token: 0x04002FE3 RID: 12259
		private BitmapImage _cachedBitmapImage;

		// Token: 0x04002FE4 RID: 12260
		public static readonly DependencyProperty UriCachePolicyProperty;

		// Token: 0x04002FE5 RID: 12261
		public static readonly DependencyProperty UriSourceProperty;

		// Token: 0x04002FE6 RID: 12262
		public static readonly DependencyProperty StreamSourceProperty;

		// Token: 0x04002FE7 RID: 12263
		public static readonly DependencyProperty DecodePixelWidthProperty;

		// Token: 0x04002FE8 RID: 12264
		public static readonly DependencyProperty DecodePixelHeightProperty;

		// Token: 0x04002FE9 RID: 12265
		public static readonly DependencyProperty RotationProperty;

		// Token: 0x04002FEA RID: 12266
		public static readonly DependencyProperty SourceRectProperty;

		// Token: 0x04002FEB RID: 12267
		public static readonly DependencyProperty CreateOptionsProperty;

		// Token: 0x04002FEC RID: 12268
		public static readonly DependencyProperty CacheOptionProperty;

		// Token: 0x04002FED RID: 12269
		internal static RequestCachePolicy s_UriCachePolicy = null;

		// Token: 0x04002FEE RID: 12270
		internal static Uri s_UriSource = null;

		// Token: 0x04002FEF RID: 12271
		internal static Stream s_StreamSource = null;

		// Token: 0x04002FF0 RID: 12272
		internal const int c_DecodePixelWidth = 0;

		// Token: 0x04002FF1 RID: 12273
		internal const int c_DecodePixelHeight = 0;

		// Token: 0x04002FF2 RID: 12274
		internal const Rotation c_Rotation = Rotation.Rotate0;

		// Token: 0x04002FF3 RID: 12275
		internal static Int32Rect s_SourceRect = Int32Rect.Empty;

		// Token: 0x04002FF4 RID: 12276
		internal static BitmapCreateOptions s_CreateOptions = BitmapCreateOptions.None;

		// Token: 0x04002FF5 RID: 12277
		internal static BitmapCacheOption s_CacheOption = BitmapCacheOption.Default;
	}
}
