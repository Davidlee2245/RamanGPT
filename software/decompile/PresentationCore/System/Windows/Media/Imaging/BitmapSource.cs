using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Media.Composition;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Win32.PresentationCore;

namespace System.Windows.Media.Imaging
{
	// Token: 0x02000423 RID: 1059
	[Localizability(LocalizationCategory.None, Readability = Readability.Unreadable)]
	public abstract class BitmapSource : ImageSource, DUCE.IResource
	{
		// Token: 0x06002D12 RID: 11538 RVA: 0x001229F5 File Offset: 0x00120FF5
		public static BitmapSource Create(int pixelWidth, int pixelHeight, double dpiX, double dpiY, PixelFormat pixelFormat, BitmapPalette palette, Array pixels, int stride)
		{
			return new CachedBitmap(pixelWidth, pixelHeight, dpiX, dpiY, pixelFormat, palette, pixels, stride);
		}

		// Token: 0x06002D13 RID: 11539 RVA: 0x00122A08 File Offset: 0x00121008
		public static BitmapSource Create(int pixelWidth, int pixelHeight, double dpiX, double dpiY, PixelFormat pixelFormat, BitmapPalette palette, IntPtr buffer, int bufferSize, int stride)
		{
			return new CachedBitmap(pixelWidth, pixelHeight, dpiX, dpiY, pixelFormat, palette, buffer, bufferSize, stride);
		}

		// Token: 0x06002D14 RID: 11540 RVA: 0x00122A28 File Offset: 0x00121028
		protected BitmapSource()
		{
			this._syncObject = this._bitmapInit;
			this._isSourceCached = false;
		}

		// Token: 0x06002D15 RID: 11541 RVA: 0x00122AB0 File Offset: 0x001210B0
		internal BitmapSource(bool useVirtuals)
		{
			this._useVirtuals = true;
			this._isSourceCached = false;
			this._syncObject = this._bitmapInit;
		}

		// Token: 0x06002D16 RID: 11542 RVA: 0x00122B3D File Offset: 0x0012113D
		public new BitmapSource Clone()
		{
			return (BitmapSource)base.Clone();
		}

		// Token: 0x06002D17 RID: 11543 RVA: 0x00122B4A File Offset: 0x0012114A
		public new BitmapSource CloneCurrentValue()
		{
			return (BitmapSource)base.CloneCurrentValue();
		}

		// Token: 0x17000896 RID: 2198
		// (get) Token: 0x06002D18 RID: 11544 RVA: 0x00122B57 File Offset: 0x00121157
		public virtual PixelFormat Format
		{
			get
			{
				base.ReadPreamble();
				this.EnsureShouldUseVirtuals();
				this._bitmapInit.EnsureInitializedComplete();
				this.CompleteDelayedCreation();
				return this._format;
			}
		}

		// Token: 0x17000897 RID: 2199
		// (get) Token: 0x06002D19 RID: 11545 RVA: 0x00122B7C File Offset: 0x0012117C
		public virtual int PixelWidth
		{
			get
			{
				base.ReadPreamble();
				this.EnsureShouldUseVirtuals();
				this._bitmapInit.EnsureInitializedComplete();
				this.CompleteDelayedCreation();
				return this._pixelWidth;
			}
		}

		// Token: 0x17000898 RID: 2200
		// (get) Token: 0x06002D1A RID: 11546 RVA: 0x00122BA1 File Offset: 0x001211A1
		public virtual int PixelHeight
		{
			get
			{
				base.ReadPreamble();
				this.EnsureShouldUseVirtuals();
				this._bitmapInit.EnsureInitializedComplete();
				this.CompleteDelayedCreation();
				return this._pixelHeight;
			}
		}

		// Token: 0x17000899 RID: 2201
		// (get) Token: 0x06002D1B RID: 11547 RVA: 0x00122BC6 File Offset: 0x001211C6
		public virtual double DpiX
		{
			get
			{
				base.ReadPreamble();
				this.EnsureShouldUseVirtuals();
				this._bitmapInit.EnsureInitializedComplete();
				this.CompleteDelayedCreation();
				return this._dpiX;
			}
		}

		// Token: 0x1700089A RID: 2202
		// (get) Token: 0x06002D1C RID: 11548 RVA: 0x00122BEB File Offset: 0x001211EB
		public virtual double DpiY
		{
			get
			{
				base.ReadPreamble();
				this.EnsureShouldUseVirtuals();
				this._bitmapInit.EnsureInitializedComplete();
				this.CompleteDelayedCreation();
				return this._dpiY;
			}
		}

		// Token: 0x1700089B RID: 2203
		// (get) Token: 0x06002D1D RID: 11549 RVA: 0x00122C10 File Offset: 0x00121210
		public virtual BitmapPalette Palette
		{
			get
			{
				base.ReadPreamble();
				this.EnsureShouldUseVirtuals();
				this._bitmapInit.EnsureInitializedComplete();
				this.CompleteDelayedCreation();
				if (this._palette == null && this._format.Palettized)
				{
					this._palette = BitmapPalette.CreateFromBitmapSource(this);
				}
				return this._palette;
			}
		}

		// Token: 0x1700089C RID: 2204
		// (get) Token: 0x06002D1E RID: 11550 RVA: 0x0010BFFC File Offset: 0x0010A5FC
		public virtual bool IsDownloading
		{
			get
			{
				base.ReadPreamble();
				return false;
			}
		}

		// Token: 0x1400017C RID: 380
		// (add) Token: 0x06002D1F RID: 11551 RVA: 0x00122C61 File Offset: 0x00121261
		// (remove) Token: 0x06002D20 RID: 11552 RVA: 0x00122C75 File Offset: 0x00121275
		public virtual event EventHandler DownloadCompleted
		{
			add
			{
				base.WritePreamble();
				this._downloadEvent.AddEvent(value);
			}
			remove
			{
				base.WritePreamble();
				this._downloadEvent.RemoveEvent(value);
			}
		}

		// Token: 0x1400017D RID: 381
		// (add) Token: 0x06002D21 RID: 11553 RVA: 0x00122C89 File Offset: 0x00121289
		// (remove) Token: 0x06002D22 RID: 11554 RVA: 0x00122C9D File Offset: 0x0012129D
		public virtual event EventHandler<DownloadProgressEventArgs> DownloadProgress
		{
			add
			{
				base.WritePreamble();
				this._progressEvent.AddEvent(value);
			}
			remove
			{
				base.WritePreamble();
				this._progressEvent.RemoveEvent(value);
			}
		}

		// Token: 0x1400017E RID: 382
		// (add) Token: 0x06002D23 RID: 11555 RVA: 0x00122CB1 File Offset: 0x001212B1
		// (remove) Token: 0x06002D24 RID: 11556 RVA: 0x00122CC5 File Offset: 0x001212C5
		public virtual event EventHandler<ExceptionEventArgs> DownloadFailed
		{
			add
			{
				base.WritePreamble();
				this._failedEvent.AddEvent(value);
			}
			remove
			{
				base.WritePreamble();
				this._failedEvent.RemoveEvent(value);
			}
		}

		// Token: 0x1400017F RID: 383
		// (add) Token: 0x06002D25 RID: 11557 RVA: 0x00122CD9 File Offset: 0x001212D9
		// (remove) Token: 0x06002D26 RID: 11558 RVA: 0x00122CF3 File Offset: 0x001212F3
		public virtual event EventHandler<ExceptionEventArgs> DecodeFailed
		{
			add
			{
				base.WritePreamble();
				this.EnsureShouldUseVirtuals();
				this._decodeFailedEvent.AddEvent(value);
			}
			remove
			{
				base.WritePreamble();
				this.EnsureShouldUseVirtuals();
				this._decodeFailedEvent.RemoveEvent(value);
			}
		}

		// Token: 0x06002D27 RID: 11559 RVA: 0x00122D0D File Offset: 0x0012130D
		public virtual void CopyPixels(Int32Rect sourceRect, Array pixels, int stride, int offset)
		{
			this.EnsureShouldUseVirtuals();
			this.CheckIfSiteOfOrigin();
			this.CriticalCopyPixels(sourceRect, pixels, stride, offset);
		}

		// Token: 0x06002D28 RID: 11560 RVA: 0x00122D28 File Offset: 0x00121328
		public virtual void CopyPixels(Array pixels, int stride, int offset)
		{
			Int32Rect empty = Int32Rect.Empty;
			this.EnsureShouldUseVirtuals();
			this.CheckIfSiteOfOrigin();
			this.CopyPixels(empty, pixels, stride, offset);
		}

		// Token: 0x06002D29 RID: 11561 RVA: 0x00122D51 File Offset: 0x00121351
		public virtual void CopyPixels(Int32Rect sourceRect, IntPtr buffer, int bufferSize, int stride)
		{
			base.ReadPreamble();
			this.EnsureShouldUseVirtuals();
			this._bitmapInit.EnsureInitializedComplete();
			this.CompleteDelayedCreation();
			this.CheckIfSiteOfOrigin();
			this.CriticalCopyPixels(sourceRect, buffer, bufferSize, stride);
		}

		// Token: 0x1700089D RID: 2205
		// (get) Token: 0x06002D2A RID: 11562 RVA: 0x00122D81 File Offset: 0x00121381
		public override double Width
		{
			get
			{
				base.ReadPreamble();
				return this.GetWidthInternal();
			}
		}

		// Token: 0x1700089E RID: 2206
		// (get) Token: 0x06002D2B RID: 11563 RVA: 0x00122D8F File Offset: 0x0012138F
		public override double Height
		{
			get
			{
				base.ReadPreamble();
				return this.GetHeightInternal();
			}
		}

		// Token: 0x1700089F RID: 2207
		// (get) Token: 0x06002D2C RID: 11564 RVA: 0x00122D9D File Offset: 0x0012139D
		public override ImageMetadata Metadata
		{
			get
			{
				base.ReadPreamble();
				return null;
			}
		}

		// Token: 0x06002D2D RID: 11565 RVA: 0x00122DA6 File Offset: 0x001213A6
		private double GetWidthInternal()
		{
			return ImageSource.PixelsToDIPs(this.DpiX, this.PixelWidth);
		}

		// Token: 0x06002D2E RID: 11566 RVA: 0x00122DB9 File Offset: 0x001213B9
		private double GetHeightInternal()
		{
			return ImageSource.PixelsToDIPs(this.DpiY, this.PixelHeight);
		}

		// Token: 0x170008A0 RID: 2208
		// (get) Token: 0x06002D2F RID: 11567 RVA: 0x00122DCC File Offset: 0x001213CC
		internal override Size Size
		{
			get
			{
				base.ReadPreamble();
				return new Size(Math.Max(0.0, this.GetWidthInternal()), Math.Max(0.0, this.GetHeightInternal()));
			}
		}

		// Token: 0x170008A1 RID: 2209
		// (get) Token: 0x06002D30 RID: 11568 RVA: 0x00122E01 File Offset: 0x00121401
		// (set) Token: 0x06002D31 RID: 11569 RVA: 0x00122E09 File Offset: 0x00121409
		internal bool DelayCreation
		{
			get
			{
				return this._delayCreation;
			}
			set
			{
				this._delayCreation = value;
				if (this._delayCreation)
				{
					this.CreationCompleted = false;
				}
			}
		}

		// Token: 0x170008A2 RID: 2210
		// (get) Token: 0x06002D32 RID: 11570 RVA: 0x00122E21 File Offset: 0x00121421
		// (set) Token: 0x06002D33 RID: 11571 RVA: 0x00122E29 File Offset: 0x00121429
		internal bool CreationCompleted
		{
			get
			{
				return this._creationComplete;
			}
			set
			{
				this._creationComplete = value;
			}
		}

		// Token: 0x06002D34 RID: 11572 RVA: 0x00122E34 File Offset: 0x00121434
		internal void CompleteDelayedCreation()
		{
			if (this.DelayCreation)
			{
				object syncObject = this._syncObject;
				lock (syncObject)
				{
					if (this.DelayCreation)
					{
						this.EnsureShouldUseVirtuals();
						this.DelayCreation = false;
						try
						{
							this.FinalizeCreation();
						}
						catch
						{
							this.DelayCreation = true;
							throw;
						}
						this.CreationCompleted = true;
					}
				}
			}
		}

		// Token: 0x06002D35 RID: 11573 RVA: 0x00088FFD File Offset: 0x000875FD
		internal virtual void FinalizeCreation()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002D36 RID: 11574 RVA: 0x00122EB0 File Offset: 0x001214B0
		private void EnsureShouldUseVirtuals()
		{
			if (!this._useVirtuals)
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170008A3 RID: 2211
		// (get) Token: 0x06002D37 RID: 11575 RVA: 0x00122EC0 File Offset: 0x001214C0
		internal object SyncObject
		{
			get
			{
				return this._syncObject;
			}
		}

		// Token: 0x170008A4 RID: 2212
		// (get) Token: 0x06002D38 RID: 11576 RVA: 0x00122EC8 File Offset: 0x001214C8
		// (set) Token: 0x06002D39 RID: 11577 RVA: 0x00122ED0 File Offset: 0x001214D0
		internal bool IsSourceCached
		{
			get
			{
				return this._isSourceCached;
			}
			set
			{
				this._isSourceCached = value;
			}
		}

		// Token: 0x170008A5 RID: 2213
		// (get) Token: 0x06002D3A RID: 11578 RVA: 0x00122EDC File Offset: 0x001214DC
		// (set) Token: 0x06002D3B RID: 11579 RVA: 0x00122F2C File Offset: 0x0012152C
		internal BitmapSourceSafeMILHandle WicSourceHandle
		{
			get
			{
				this.CompleteDelayedCreation();
				if (this._wicSource == null || this._wicSource.IsInvalid)
				{
					BitmapSource.ManagedBitmapSource o = new BitmapSource.ManagedBitmapSource(this);
					this._wicSource = new BitmapSourceSafeMILHandle(Marshal.GetComInterfaceForObject(o, typeof(BitmapSource.IWICBitmapSource)));
				}
				return this._wicSource;
			}
			set
			{
				if (value != null)
				{
					IntPtr zero = IntPtr.Zero;
					Guid iid_IWICBitmapSource = MILGuidData.IID_IWICBitmapSource;
					HRESULT.Check(UnsafeNativeMethods.MILUnknown.QueryInterface(value, ref iid_IWICBitmapSource, out zero));
					this._wicSource = new BitmapSourceSafeMILHandle(zero, value);
					this.UpdateCachedSettings();
					return;
				}
				this._wicSource = null;
			}
		}

		// Token: 0x06002D3C RID: 11580 RVA: 0x00122F74 File Offset: 0x00121574
		internal virtual void UpdateCachedSettings()
		{
			this.EnsureShouldUseVirtuals();
			object syncObject = this._syncObject;
			uint pixelWidth;
			uint pixelHeight;
			lock (syncObject)
			{
				this._format = PixelFormat.GetPixelFormat(this._wicSource);
				HRESULT.Check(UnsafeNativeMethods.WICBitmapSource.GetSize(this._wicSource, out pixelWidth, out pixelHeight));
				HRESULT.Check(UnsafeNativeMethods.WICBitmapSource.GetResolution(this._wicSource, out this._dpiX, out this._dpiY));
			}
			this._pixelWidth = (int)pixelWidth;
			this._pixelHeight = (int)pixelHeight;
		}

		// Token: 0x06002D3D RID: 11581 RVA: 0x00123004 File Offset: 0x00121604
		[FriendAccessAllowed]
		internal unsafe void CriticalCopyPixels(Int32Rect sourceRect, Array pixels, int stride, int offset)
		{
			base.ReadPreamble();
			this._bitmapInit.EnsureInitializedComplete();
			this.CompleteDelayedCreation();
			if (pixels == null)
			{
				throw new ArgumentNullException("pixels");
			}
			if (pixels.Rank != 1)
			{
				throw new ArgumentException(SR.Get("Collection_BadRank"), "pixels");
			}
			if (offset < 0)
			{
				HRESULT.Check(-2147024362);
			}
			int num = -1;
			if (pixels is byte[])
			{
				num = 1;
			}
			else if (pixels is short[] || pixels is ushort[])
			{
				num = 2;
			}
			else if (pixels is int[] || pixels is uint[] || pixels is float[])
			{
				num = 4;
			}
			else if (pixels is double[])
			{
				num = 8;
			}
			if (num == -1)
			{
				throw new ArgumentException(SR.Get("Image_InvalidArrayForPixel"));
			}
			int bufferSize = checked(num * (pixels.Length - offset));
			if (pixels is byte[])
			{
				fixed (byte* ptr = &((byte[])pixels)[offset])
				{
					void* value = (void*)ptr;
					this.CriticalCopyPixels(sourceRect, (IntPtr)value, bufferSize, stride);
				}
				return;
			}
			if (pixels is short[])
			{
				fixed (short* ptr2 = &((short[])pixels)[offset])
				{
					void* value2 = (void*)ptr2;
					this.CriticalCopyPixels(sourceRect, (IntPtr)value2, bufferSize, stride);
				}
				return;
			}
			if (pixels is ushort[])
			{
				fixed (ushort* ptr3 = &((ushort[])pixels)[offset])
				{
					void* value3 = (void*)ptr3;
					this.CriticalCopyPixels(sourceRect, (IntPtr)value3, bufferSize, stride);
				}
				return;
			}
			if (pixels is int[])
			{
				fixed (int* ptr4 = &((int[])pixels)[offset])
				{
					void* value4 = (void*)ptr4;
					this.CriticalCopyPixels(sourceRect, (IntPtr)value4, bufferSize, stride);
				}
				return;
			}
			if (pixels is uint[])
			{
				fixed (uint* ptr5 = &((uint[])pixels)[offset])
				{
					void* value5 = (void*)ptr5;
					this.CriticalCopyPixels(sourceRect, (IntPtr)value5, bufferSize, stride);
				}
				return;
			}
			if (pixels is float[])
			{
				fixed (float* ptr6 = &((float[])pixels)[offset])
				{
					void* value6 = (void*)ptr6;
					this.CriticalCopyPixels(sourceRect, (IntPtr)value6, bufferSize, stride);
				}
				return;
			}
			if (pixels is double[])
			{
				fixed (double* ptr7 = &((double[])pixels)[offset])
				{
					void* value7 = (void*)ptr7;
					this.CriticalCopyPixels(sourceRect, (IntPtr)value7, bufferSize, stride);
				}
			}
		}

		// Token: 0x06002D3E RID: 11582 RVA: 0x0012321C File Offset: 0x0012181C
		internal void CriticalCopyPixels(Int32Rect sourceRect, IntPtr buffer, int bufferSize, int stride)
		{
			if (buffer == IntPtr.Zero)
			{
				throw new ArgumentNullException("buffer");
			}
			if (stride <= 0)
			{
				throw new ArgumentOutOfRangeException("stride", SR.Get("ParameterMustBeGreaterThanZero"));
			}
			if (sourceRect.Width <= 0)
			{
				sourceRect.Width = this.PixelWidth;
			}
			if (sourceRect.Height <= 0)
			{
				sourceRect.Height = this.PixelHeight;
			}
			if (sourceRect.Width > this.PixelWidth)
			{
				throw new ArgumentOutOfRangeException("sourceRect.Width", SR.Get("ParameterCannotBeGreaterThan", new object[]
				{
					this.PixelWidth
				}));
			}
			if (sourceRect.Height > this.PixelHeight)
			{
				throw new ArgumentOutOfRangeException("sourceRect.Height", SR.Get("ParameterCannotBeGreaterThan", new object[]
				{
					this.PixelHeight
				}));
			}
			checked
			{
				int num = (sourceRect.Width * this.Format.BitsPerPixel + 7) / 8;
				if (stride < num)
				{
					throw new ArgumentOutOfRangeException("stride", SR.Get("ParameterCannotBeLessThan", new object[]
					{
						num
					}));
				}
				int num2 = stride * (sourceRect.Height - 1) + num;
				if (bufferSize < num2)
				{
					throw new ArgumentOutOfRangeException("buffer", SR.Get("ParameterCannotBeLessThan", new object[]
					{
						num2
					}));
				}
				object syncObject = this._syncObject;
				lock (syncObject)
				{
					HRESULT.Check(UnsafeNativeMethods.WICBitmapSource.CopyPixels(this.WicSourceHandle, ref sourceRect, (uint)stride, (uint)bufferSize, buffer));
				}
			}
		}

		// Token: 0x06002D3F RID: 11583 RVA: 0x001233BC File Offset: 0x001219BC
		protected void CheckIfSiteOfOrigin()
		{
			if (this.CanSerializeToString())
			{
				this.ConvertToString(null, null);
			}
		}

		// Token: 0x06002D40 RID: 11584 RVA: 0x001233CF File Offset: 0x001219CF
		internal override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			base.UpdateResource(channel, skipOnChannelCheck);
			this.UpdateBitmapSourceResource(channel, skipOnChannelCheck);
		}

		// Token: 0x170008A6 RID: 2214
		// (get) Token: 0x06002D41 RID: 11585 RVA: 0x001233E4 File Offset: 0x001219E4
		internal unsafe virtual BitmapSourceSafeMILHandle DUCECompatiblePtr
		{
			get
			{
				BitmapSourceSafeMILHandle bitmapSourceSafeMILHandle = this.WicSourceHandle;
				BitmapSourceSafeMILHandle bitmapSourceSafeMILHandle2 = null;
				if (this._convertedDUCEPtr == null || this._convertedDUCEPtr.IsInvalid)
				{
					if (this.UsableWithoutCache)
					{
						Int32Rect int32Rect = new Int32Rect(0, 0, 1, 1);
						int num = (this.Format.BitsPerPixel + 7) / 8;
						byte[] array = new byte[num];
						try
						{
							try
							{
								fixed (byte* ptr = &array[0])
								{
									void* value = (void*)ptr;
									HRESULT.Check(UnsafeNativeMethods.WICBitmapSource.CopyPixels(bitmapSourceSafeMILHandle, ref int32Rect, (uint)num, (uint)num, (IntPtr)value));
								}
							}
							finally
							{
								byte* ptr = null;
							}
							goto IL_14E;
						}
						catch (Exception e)
						{
							this.RecoverFromDecodeFailure(e);
							bitmapSourceSafeMILHandle = this.WicSourceHandle;
							goto IL_14E;
						}
					}
					BitmapSourceSafeMILHandle bitmapSourceSafeMILHandle3 = null;
					using (FactoryMaker factoryMaker = new FactoryMaker())
					{
						try
						{
							if (!this.HasCompatibleFormat)
							{
								Guid guid = BitmapSource.GetClosestDUCEFormat(this.Format, this.Palette).Guid;
								HRESULT.Check(UnsafeNativeMethods.WICImagingFactory.CreateFormatConverter(factoryMaker.ImagingFactoryPtr, out bitmapSourceSafeMILHandle3));
								HRESULT.Check(UnsafeNativeMethods.WICFormatConverter.Initialize(bitmapSourceSafeMILHandle3, bitmapSourceSafeMILHandle, ref guid, DitherType.DitherTypeNone, new SafeMILHandle(IntPtr.Zero), 0.0, WICPaletteType.WICPaletteTypeCustom));
								bitmapSourceSafeMILHandle = bitmapSourceSafeMILHandle3;
							}
							try
							{
								HRESULT.Check(UnsafeNativeMethods.WICImagingFactory.CreateBitmapFromSource(factoryMaker.ImagingFactoryPtr, bitmapSourceSafeMILHandle, WICBitmapCreateCacheOptions.WICBitmapCacheOnLoad, out bitmapSourceSafeMILHandle));
							}
							catch (Exception e2)
							{
								this.RecoverFromDecodeFailure(e2);
								bitmapSourceSafeMILHandle = this.WicSourceHandle;
							}
							this._isSourceCached = true;
						}
						finally
						{
							if (bitmapSourceSafeMILHandle3 != null)
							{
								bitmapSourceSafeMILHandle3.Close();
							}
						}
					}
					IL_14E:
					HRESULT.Check(UnsafeNativeMethods.MilCoreApi.CreateCWICWrapperBitmap(bitmapSourceSafeMILHandle, out bitmapSourceSafeMILHandle2));
					UnsafeNativeMethods.MILUnknown.AddRef(bitmapSourceSafeMILHandle2);
					this._convertedDUCEPtr = new BitmapSourceSafeMILHandle(bitmapSourceSafeMILHandle2.DangerousGetHandle(), bitmapSourceSafeMILHandle);
				}
				return this._convertedDUCEPtr;
			}
		}

		// Token: 0x06002D42 RID: 11586 RVA: 0x001235AC File Offset: 0x00121BAC
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_BITMAPSOURCE))
			{
				this.UpdateResource(channel, true);
			}
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06002D43 RID: 11587 RVA: 0x001235D4 File Offset: 0x00121BD4
		DUCE.ResourceHandle DUCE.IResource.AddRefOnChannel(DUCE.Channel channel)
		{
			DUCE.ResourceHandle result;
			using (CompositionEngineLock.Acquire())
			{
				result = this.AddRefOnChannelCore(channel);
			}
			return result;
		}

		// Token: 0x06002D44 RID: 11588 RVA: 0x00123610 File Offset: 0x00121C10
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x06002D45 RID: 11589 RVA: 0x0012361D File Offset: 0x00121C1D
		int DUCE.IResource.GetChannelCount()
		{
			return this.GetChannelCountCore();
		}

		// Token: 0x06002D46 RID: 11590 RVA: 0x00123625 File Offset: 0x00121C25
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x06002D47 RID: 11591 RVA: 0x00123633 File Offset: 0x00121C33
		DUCE.Channel DUCE.IResource.GetChannel(int index)
		{
			return this.GetChannelCore(index);
		}

		// Token: 0x06002D48 RID: 11592 RVA: 0x0012363C File Offset: 0x00121C3C
		internal virtual void UpdateBitmapSourceResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (this._needsUpdate)
			{
				this._convertedDUCEPtr = null;
				this._needsUpdate = false;
			}
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				object syncObject = this._syncObject;
				lock (syncObject)
				{
					channel.SendCommandBitmapSource(this._duceResource.GetHandle(channel), this.DUCECompatiblePtr);
				}
			}
		}

		// Token: 0x06002D49 RID: 11593 RVA: 0x001236B8 File Offset: 0x00121CB8
		internal void RecoverFromDecodeFailure(Exception e)
		{
			byte[] pixels = new byte[4];
			this.WicSourceHandle = BitmapSource.Create(1, 1, 96.0, 96.0, PixelFormats.Pbgra32, null, pixels, 4).WicSourceHandle;
			this.IsSourceCached = true;
			this.OnDecodeFailed(this, new ExceptionEventArgs(e));
		}

		// Token: 0x06002D4A RID: 11594 RVA: 0x0012370C File Offset: 0x00121D0C
		internal override void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			this._duceResource.ReleaseOnChannel(channel);
		}

		// Token: 0x06002D4B RID: 11595 RVA: 0x0012371C File Offset: 0x00121D1C
		void DUCE.IResource.ReleaseOnChannel(DUCE.Channel channel)
		{
			using (CompositionEngineLock.Acquire())
			{
				this.ReleaseOnChannelCore(channel);
			}
		}

		// Token: 0x06002D4C RID: 11596 RVA: 0x00123758 File Offset: 0x00121D58
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06002D4D RID: 11597 RVA: 0x00123768 File Offset: 0x00121D68
		DUCE.ResourceHandle DUCE.IResource.GetHandle(DUCE.Channel channel)
		{
			DUCE.ResourceHandle handleCore;
			using (CompositionEngineLock.Acquire())
			{
				handleCore = this.GetHandleCore(channel);
			}
			return handleCore;
		}

		// Token: 0x06002D4E RID: 11598 RVA: 0x001237A4 File Offset: 0x00121DA4
		internal static PixelFormat GetClosestDUCEFormat(PixelFormat format, BitmapPalette palette)
		{
			int num = Array.IndexOf<PixelFormat>(BitmapSource.s_supportedDUCEFormats, format);
			if (num != -1)
			{
				return BitmapSource.s_supportedDUCEFormats[num];
			}
			int internalBitsPerPixel = format.InternalBitsPerPixel;
			if (internalBitsPerPixel == 1)
			{
				return PixelFormats.Indexed1;
			}
			if (internalBitsPerPixel == 2)
			{
				return PixelFormats.Indexed2;
			}
			if (internalBitsPerPixel <= 4)
			{
				return PixelFormats.Indexed4;
			}
			if (internalBitsPerPixel <= 8)
			{
				return PixelFormats.Indexed8;
			}
			if (internalBitsPerPixel <= 16 && format.Format != PixelFormatEnum.Gray16)
			{
				return PixelFormats.Bgr555;
			}
			if (format.HasAlpha || BitmapPalette.DoesPaletteHaveAlpha(palette))
			{
				return PixelFormats.Pbgra32;
			}
			return PixelFormats.Bgr32;
		}

		// Token: 0x06002D4F RID: 11599 RVA: 0x00123830 File Offset: 0x00121E30
		internal static BitmapSourceSafeMILHandle CreateCachedBitmap(BitmapFrame frame, BitmapSourceSafeMILHandle wicSource, BitmapCreateOptions createOptions, BitmapCacheOption cacheOption, BitmapPalette palette)
		{
			BitmapSourceSafeMILHandle pIBitmapSource = null;
			BitmapSourceSafeMILHandle bitmapSourceSafeMILHandle = null;
			if (cacheOption == BitmapCacheOption.None)
			{
				return wicSource;
			}
			using (FactoryMaker factoryMaker = new FactoryMaker())
			{
				IntPtr imagingFactoryPtr = factoryMaker.ImagingFactoryPtr;
				bool flag = false;
				PixelFormat pixelFormat = PixelFormats.Pbgra32;
				WICBitmapCreateCacheOptions options = WICBitmapCreateCacheOptions.WICBitmapCacheOnLoad;
				if (cacheOption == BitmapCacheOption.Default)
				{
					options = WICBitmapCreateCacheOptions.WICBitmapCacheOnDemand;
				}
				pixelFormat = PixelFormat.GetPixelFormat(wicSource);
				PixelFormat pixelFormat2 = pixelFormat;
				if ((createOptions & BitmapCreateOptions.PreservePixelFormat) == BitmapCreateOptions.None)
				{
					if (!BitmapSource.IsCompatibleFormat(pixelFormat))
					{
						flag = true;
					}
					pixelFormat2 = BitmapSource.GetClosestDUCEFormat(pixelFormat, palette);
				}
				if (frame != null && (createOptions & BitmapCreateOptions.IgnoreColorProfile) == BitmapCreateOptions.None && frame.ColorContexts != null && frame.ColorContexts[0] != null && frame.ColorContexts[0].IsValid && !frame._isColorCorrected && PixelFormat.GetPixelFormat(wicSource).Format != PixelFormatEnum.Default)
				{
					ColorContext colorContext;
					try
					{
						colorContext = new ColorContext(pixelFormat2);
					}
					catch (NotSupportedException)
					{
						colorContext = null;
					}
					if (colorContext != null)
					{
						bool flag2 = false;
						bool flag3 = false;
						try
						{
							wicSource = new ColorConvertedBitmap(frame, frame.ColorContexts[0], colorContext, pixelFormat2).WicSourceHandle;
							frame._isColorCorrected = true;
							flag2 = true;
							flag = false;
						}
						catch (NotSupportedException)
						{
						}
						catch (FileFormatException)
						{
							flag3 = true;
						}
						if (!flag2 && flag && !flag3)
						{
							flag = false;
							wicSource = new ColorConvertedBitmap(new FormatConvertedBitmap(frame, pixelFormat2, null, 0.0), frame.ColorContexts[0], colorContext, pixelFormat2).WicSourceHandle;
							frame._isColorCorrected = true;
							flag = false;
						}
					}
				}
				if (flag)
				{
					Guid guid = pixelFormat2.Guid;
					HRESULT.Check(UnsafeNativeMethods.WICCodec.WICConvertBitmapSource(ref guid, wicSource, out pIBitmapSource));
					HRESULT.Check(UnsafeNativeMethods.WICImagingFactory.CreateBitmapFromSource(imagingFactoryPtr, pIBitmapSource, options, out bitmapSourceSafeMILHandle));
				}
				else
				{
					HRESULT.Check(UnsafeNativeMethods.WICImagingFactory.CreateBitmapFromSource(imagingFactoryPtr, wicSource, options, out bitmapSourceSafeMILHandle));
				}
				bitmapSourceSafeMILHandle.CalculateSize();
			}
			return bitmapSourceSafeMILHandle;
		}

		// Token: 0x06002D50 RID: 11600 RVA: 0x00123A4C File Offset: 0x0012204C
		private void OnDecodeFailed(object sender, ExceptionEventArgs e)
		{
			this._decodeFailedEvent.InvokeEvents(this, e);
		}

		// Token: 0x06002D51 RID: 11601 RVA: 0x00123A5C File Offset: 0x0012205C
		private void OnSourceDownloadCompleted(object sender, EventArgs e)
		{
			if (this._weakBitmapSourceEventSink != null)
			{
				this.CleanUpWeakEventSink();
				if (this._bitmapInit.IsInitAtLeastOnce && this.IsValidForFinalizeCreation(false))
				{
					try
					{
						this.FinalizeCreation();
						this._needsUpdate = true;
					}
					catch
					{
					}
					this._downloadEvent.InvokeEvents(this, e);
				}
			}
		}

		// Token: 0x06002D52 RID: 11602 RVA: 0x00123ABC File Offset: 0x001220BC
		private void OnSourceDownloadFailed(object sender, ExceptionEventArgs e)
		{
			if (this._weakBitmapSourceEventSink != null)
			{
				this.CleanUpWeakEventSink();
				this._failedEvent.InvokeEvents(this, e);
			}
		}

		// Token: 0x06002D53 RID: 11603 RVA: 0x00123AD9 File Offset: 0x001220D9
		private void OnSourceDownloadProgress(object sender, DownloadProgressEventArgs e)
		{
			this._progressEvent.InvokeEvents(this, e);
		}

		// Token: 0x06002D54 RID: 11604 RVA: 0x00123AE8 File Offset: 0x001220E8
		private void CleanUpWeakEventSink()
		{
			this._weakBitmapSourceEventSink.EventSource = null;
			this._weakBitmapSourceEventSink = null;
		}

		// Token: 0x06002D55 RID: 11605 RVA: 0x00123AFD File Offset: 0x001220FD
		internal void RegisterDownloadEventSource(BitmapSource eventSource)
		{
			if (this._weakBitmapSourceEventSink == null)
			{
				this._weakBitmapSourceEventSink = new BitmapSource.WeakBitmapSourceEventSink(this);
			}
			this._weakBitmapSourceEventSink.EventSource = eventSource;
		}

		// Token: 0x06002D56 RID: 11606 RVA: 0x00123B1F File Offset: 0x0012211F
		internal void UnregisterDownloadEventSource()
		{
			if (this._weakBitmapSourceEventSink != null)
			{
				this.CleanUpWeakEventSink();
			}
		}

		// Token: 0x06002D57 RID: 11607 RVA: 0x00087B3A File Offset: 0x0008613A
		internal virtual bool IsValidForFinalizeCreation(bool throwIfInvalid)
		{
			return true;
		}

		// Token: 0x170008A7 RID: 2215
		// (get) Token: 0x06002D58 RID: 11608 RVA: 0x00087B3A File Offset: 0x0008613A
		internal virtual bool ShouldCloneEventDelegates
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06002D59 RID: 11609 RVA: 0x00123B2F File Offset: 0x0012212F
		protected override bool FreezeCore(bool isChecking)
		{
			return base.FreezeCore(isChecking) && !this.IsDownloading;
		}

		// Token: 0x06002D5A RID: 11610 RVA: 0x00123B48 File Offset: 0x00122148
		private void CopyCommon(BitmapSource sourceBitmap)
		{
			this._useVirtuals = sourceBitmap._useVirtuals;
			this._delayCreation = sourceBitmap.DelayCreation;
			this._creationComplete = sourceBitmap.CreationCompleted;
			this.WicSourceHandle = sourceBitmap.WicSourceHandle;
			this._syncObject = sourceBitmap.SyncObject;
			this.IsSourceCached = sourceBitmap.IsSourceCached;
			if (this.ShouldCloneEventDelegates)
			{
				if (sourceBitmap._downloadEvent != null)
				{
					this._downloadEvent = sourceBitmap._downloadEvent.Clone();
				}
				if (sourceBitmap._progressEvent != null)
				{
					this._progressEvent = sourceBitmap._progressEvent.Clone();
				}
				if (sourceBitmap._failedEvent != null)
				{
					this._failedEvent = sourceBitmap._failedEvent.Clone();
				}
				if (sourceBitmap._decodeFailedEvent != null)
				{
					this._decodeFailedEvent = sourceBitmap._decodeFailedEvent.Clone();
				}
			}
			this._format = sourceBitmap.Format;
			this._pixelWidth = sourceBitmap.PixelWidth;
			this._pixelHeight = sourceBitmap.PixelHeight;
			this._dpiX = sourceBitmap.DpiX;
			this._dpiY = sourceBitmap.DpiY;
			this._palette = sourceBitmap.Palette;
			if (this._weakBitmapSourceEventSink != null && sourceBitmap._weakBitmapSourceEventSink != null)
			{
				sourceBitmap._weakBitmapSourceEventSink.DetachSourceDownloadHandlers(this._weakBitmapSourceEventSink.EventSource);
			}
		}

		// Token: 0x06002D5B RID: 11611 RVA: 0x00123C78 File Offset: 0x00122278
		protected override void CloneCore(Freezable sourceFreezable)
		{
			BitmapSource sourceBitmap = (BitmapSource)sourceFreezable;
			base.CloneCore(sourceFreezable);
			this.CopyCommon(sourceBitmap);
		}

		// Token: 0x06002D5C RID: 11612 RVA: 0x00123C9C File Offset: 0x0012229C
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			BitmapSource sourceBitmap = (BitmapSource)sourceFreezable;
			base.CloneCurrentValueCore(sourceFreezable);
			this.CopyCommon(sourceBitmap);
		}

		// Token: 0x06002D5D RID: 11613 RVA: 0x00123CC0 File Offset: 0x001222C0
		protected override void GetAsFrozenCore(Freezable sourceFreezable)
		{
			BitmapSource sourceBitmap = (BitmapSource)sourceFreezable;
			base.GetAsFrozenCore(sourceFreezable);
			this.CopyCommon(sourceBitmap);
		}

		// Token: 0x06002D5E RID: 11614 RVA: 0x00123CE4 File Offset: 0x001222E4
		protected override void GetCurrentValueAsFrozenCore(Freezable sourceFreezable)
		{
			BitmapSource sourceBitmap = (BitmapSource)sourceFreezable;
			base.GetCurrentValueAsFrozenCore(sourceFreezable);
			this.CopyCommon(sourceBitmap);
		}

		// Token: 0x170008A8 RID: 2216
		// (get) Token: 0x06002D5F RID: 11615 RVA: 0x00123D06 File Offset: 0x00122306
		internal bool UsableWithoutCache
		{
			get
			{
				return this.HasCompatibleFormat && this._isSourceCached;
			}
		}

		// Token: 0x170008A9 RID: 2217
		// (get) Token: 0x06002D60 RID: 11616 RVA: 0x00123D18 File Offset: 0x00122318
		internal bool HasCompatibleFormat
		{
			get
			{
				return BitmapSource.IsCompatibleFormat(this.Format);
			}
		}

		// Token: 0x06002D61 RID: 11617 RVA: 0x00123D25 File Offset: 0x00122325
		internal static bool IsCompatibleFormat(PixelFormat format)
		{
			return Array.IndexOf<PixelFormat>(BitmapSource.s_supportedDUCEFormats, format) != -1;
		}

		// Token: 0x04001E5C RID: 7772
		private bool _delayCreation;

		// Token: 0x04001E5D RID: 7773
		private bool _creationComplete;

		// Token: 0x04001E5E RID: 7774
		private bool _useVirtuals;

		// Token: 0x04001E5F RID: 7775
		internal BitmapInitialize _bitmapInit = new BitmapInitialize();

		// Token: 0x04001E60 RID: 7776
		internal BitmapSourceSafeMILHandle _wicSource;

		// Token: 0x04001E61 RID: 7777
		internal BitmapSourceSafeMILHandle _convertedDUCEPtr;

		// Token: 0x04001E62 RID: 7778
		internal object _syncObject;

		// Token: 0x04001E63 RID: 7779
		internal bool _isSourceCached;

		// Token: 0x04001E64 RID: 7780
		internal bool _needsUpdate;

		// Token: 0x04001E65 RID: 7781
		internal bool _isColorCorrected;

		// Token: 0x04001E66 RID: 7782
		internal UniqueEventHelper _downloadEvent = new UniqueEventHelper();

		// Token: 0x04001E67 RID: 7783
		internal UniqueEventHelper<DownloadProgressEventArgs> _progressEvent = new UniqueEventHelper<DownloadProgressEventArgs>();

		// Token: 0x04001E68 RID: 7784
		internal UniqueEventHelper<ExceptionEventArgs> _failedEvent = new UniqueEventHelper<ExceptionEventArgs>();

		// Token: 0x04001E69 RID: 7785
		internal UniqueEventHelper<ExceptionEventArgs> _decodeFailedEvent = new UniqueEventHelper<ExceptionEventArgs>();

		// Token: 0x04001E6A RID: 7786
		internal PixelFormat _format = PixelFormats.Default;

		// Token: 0x04001E6B RID: 7787
		internal int _pixelWidth;

		// Token: 0x04001E6C RID: 7788
		internal int _pixelHeight;

		// Token: 0x04001E6D RID: 7789
		internal double _dpiX = 96.0;

		// Token: 0x04001E6E RID: 7790
		internal double _dpiY = 96.0;

		// Token: 0x04001E6F RID: 7791
		internal BitmapPalette _palette;

		// Token: 0x04001E70 RID: 7792
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x04001E71 RID: 7793
		private static readonly PixelFormat[] s_supportedDUCEFormats = new PixelFormat[]
		{
			PixelFormats.Indexed1,
			PixelFormats.BlackWhite,
			PixelFormats.Indexed2,
			PixelFormats.Gray2,
			PixelFormats.Indexed4,
			PixelFormats.Gray4,
			PixelFormats.Indexed8,
			PixelFormats.Gray8,
			PixelFormats.Bgr555,
			PixelFormats.Bgr565,
			PixelFormats.Bgr32,
			PixelFormats.Bgra32,
			PixelFormats.Pbgra32
		};

		// Token: 0x04001E72 RID: 7794
		private BitmapSource.WeakBitmapSourceEventSink _weakBitmapSourceEventSink;

		// Token: 0x02000893 RID: 2195
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("00000120-a8f2-4877-ba0a-fd2b6645fb94")]
		[ComImport]
		internal interface IWICBitmapSource
		{
			// Token: 0x060056D2 RID: 22226
			[PreserveSig]
			int GetSize(out int puiWidth, out int puiHeight);

			// Token: 0x060056D3 RID: 22227
			[PreserveSig]
			int GetPixelFormat(out Guid guidFormat);

			// Token: 0x060056D4 RID: 22228
			[PreserveSig]
			int GetResolution(out double pDpiX, out double pDpiY);

			// Token: 0x060056D5 RID: 22229
			[PreserveSig]
			int GetPalette(IntPtr pIPalette);

			// Token: 0x060056D6 RID: 22230
			[PreserveSig]
			int CopyPixels(IntPtr prc, int cbStride, int cbPixels, IntPtr pvPixels);
		}

		// Token: 0x02000894 RID: 2196
		[ClassInterface(ClassInterfaceType.None)]
		internal class ManagedBitmapSource : BitmapSource.IWICBitmapSource
		{
			// Token: 0x060056D7 RID: 22231 RVA: 0x001A3E10 File Offset: 0x001A2410
			public ManagedBitmapSource(BitmapSource bitmapSource)
			{
				if (bitmapSource == null)
				{
					throw new ArgumentNullException("bitmapSource");
				}
				this._bitmapSource = new WeakReference<BitmapSource>(bitmapSource);
			}

			// Token: 0x060056D8 RID: 22232 RVA: 0x001A3E34 File Offset: 0x001A2434
			int BitmapSource.IWICBitmapSource.GetSize(out int puiWidth, out int puiHeight)
			{
				BitmapSource bitmapSource;
				if (this._bitmapSource.TryGetTarget(out bitmapSource))
				{
					puiWidth = bitmapSource.PixelWidth;
					puiHeight = bitmapSource.PixelHeight;
					return 0;
				}
				puiWidth = 0;
				puiHeight = 0;
				return -2147467259;
			}

			// Token: 0x060056D9 RID: 22233 RVA: 0x001A3E70 File Offset: 0x001A2470
			int BitmapSource.IWICBitmapSource.GetPixelFormat(out Guid guidFormat)
			{
				BitmapSource bitmapSource;
				if (this._bitmapSource.TryGetTarget(out bitmapSource))
				{
					guidFormat = bitmapSource.Format.Guid;
					return 0;
				}
				guidFormat = Guid.Empty;
				return -2147467259;
			}

			// Token: 0x060056DA RID: 22234 RVA: 0x001A3EB4 File Offset: 0x001A24B4
			int BitmapSource.IWICBitmapSource.GetResolution(out double pDpiX, out double pDpiY)
			{
				BitmapSource bitmapSource;
				if (this._bitmapSource.TryGetTarget(out bitmapSource))
				{
					pDpiX = bitmapSource.DpiX;
					pDpiY = bitmapSource.DpiY;
					return 0;
				}
				pDpiX = 0.0;
				pDpiY = 0.0;
				return -2147467259;
			}

			// Token: 0x060056DB RID: 22235 RVA: 0x001A3F00 File Offset: 0x001A2500
			int BitmapSource.IWICBitmapSource.GetPalette(IntPtr pIPalette)
			{
				BitmapSource bitmapSource;
				if (!this._bitmapSource.TryGetTarget(out bitmapSource))
				{
					return -2147467259;
				}
				BitmapPalette palette = bitmapSource.Palette;
				if (palette == null || palette.InternalPalette == null || palette.InternalPalette.IsInvalid)
				{
					return -2003292347;
				}
				HRESULT.Check(UnsafeNativeMethods.WICPalette.InitializeFromPalette(pIPalette, palette.InternalPalette));
				return 0;
			}

			// Token: 0x060056DC RID: 22236 RVA: 0x001A3F5C File Offset: 0x001A255C
			int BitmapSource.IWICBitmapSource.CopyPixels(IntPtr prc, int cbStride, int cbPixels, IntPtr pvPixels)
			{
				if (cbStride < 0)
				{
					return -2147024809;
				}
				if (pvPixels == IntPtr.Zero)
				{
					return -2147024809;
				}
				BitmapSource bitmapSource;
				if (!this._bitmapSource.TryGetTarget(out bitmapSource))
				{
					return -2147467259;
				}
				Int32Rect sourceRect;
				if (prc == IntPtr.Zero)
				{
					sourceRect = new Int32Rect(0, 0, bitmapSource.PixelWidth, bitmapSource.PixelHeight);
				}
				else
				{
					sourceRect = (Int32Rect)Marshal.PtrToStructure(prc, typeof(Int32Rect));
				}
				int height = sourceRect.Height;
				int width = sourceRect.Width;
				if (sourceRect.Width < 1 || sourceRect.Height < 1)
				{
					return -2147024809;
				}
				PixelFormat format = bitmapSource.Format;
				if (format.Format == PixelFormatEnum.Default || format.Format == PixelFormatEnum.Default)
				{
					return -2003292288;
				}
				int num;
				byte[] array;
				long num2;
				checked
				{
					num = (width * format.InternalBitsPerPixel + 7) / 8;
					if (cbPixels < (height - 1) * cbStride + num)
					{
						return -2003292276;
					}
					array = new byte[height * num];
					bitmapSource.CopyPixels(sourceRect, array, num, 0);
					num2 = pvPixels.ToInt64();
				}
				for (int i = 0; i < height; i++)
				{
					Marshal.Copy(array, i * num, new IntPtr(num2), num);
					num2 += (long)cbStride;
				}
				return 0;
			}

			// Token: 0x0400302A RID: 12330
			private WeakReference<BitmapSource> _bitmapSource;
		}

		// Token: 0x02000895 RID: 2197
		private class WeakBitmapSourceEventSink : WeakReference
		{
			// Token: 0x060056DD RID: 22237 RVA: 0x001A4090 File Offset: 0x001A2690
			public WeakBitmapSourceEventSink(BitmapSource bitmapSource) : base(bitmapSource)
			{
			}

			// Token: 0x060056DE RID: 22238 RVA: 0x001A409C File Offset: 0x001A269C
			public void OnSourceDownloadCompleted(object sender, EventArgs e)
			{
				BitmapSource bitmapSource = this.Target as BitmapSource;
				if (bitmapSource != null)
				{
					bitmapSource.OnSourceDownloadCompleted(bitmapSource, e);
					return;
				}
				this.DetachSourceDownloadHandlers(this.EventSource);
			}

			// Token: 0x060056DF RID: 22239 RVA: 0x001A40D0 File Offset: 0x001A26D0
			public void OnSourceDownloadFailed(object sender, ExceptionEventArgs e)
			{
				BitmapSource bitmapSource = this.Target as BitmapSource;
				if (bitmapSource != null)
				{
					bitmapSource.OnSourceDownloadFailed(bitmapSource, e);
					return;
				}
				this.DetachSourceDownloadHandlers(this.EventSource);
			}

			// Token: 0x060056E0 RID: 22240 RVA: 0x001A4104 File Offset: 0x001A2704
			public void OnSourceDownloadProgress(object sender, DownloadProgressEventArgs e)
			{
				BitmapSource bitmapSource = this.Target as BitmapSource;
				if (bitmapSource != null)
				{
					bitmapSource.OnSourceDownloadProgress(bitmapSource, e);
					return;
				}
				this.DetachSourceDownloadHandlers(this.EventSource);
			}

			// Token: 0x060056E1 RID: 22241 RVA: 0x001A4135 File Offset: 0x001A2735
			public void DetachSourceDownloadHandlers(BitmapSource source)
			{
				if (!source.IsFrozen)
				{
					source.DownloadCompleted -= this.OnSourceDownloadCompleted;
					source.DownloadFailed -= this.OnSourceDownloadFailed;
					source.DownloadProgress -= this.OnSourceDownloadProgress;
				}
			}

			// Token: 0x060056E2 RID: 22242 RVA: 0x001A4178 File Offset: 0x001A2778
			public void AttachSourceDownloadHandlers()
			{
				if (!this._eventSource.IsFrozen)
				{
					this._eventSource.DownloadCompleted += this.OnSourceDownloadCompleted;
					this._eventSource.DownloadFailed += this.OnSourceDownloadFailed;
					this._eventSource.DownloadProgress += this.OnSourceDownloadProgress;
				}
			}

			// Token: 0x17001250 RID: 4688
			// (get) Token: 0x060056E3 RID: 22243 RVA: 0x001A41D7 File Offset: 0x001A27D7
			// (set) Token: 0x060056E4 RID: 22244 RVA: 0x001A41DF File Offset: 0x001A27DF
			public BitmapSource EventSource
			{
				get
				{
					return this._eventSource;
				}
				set
				{
					if (this._eventSource != null)
					{
						this.DetachSourceDownloadHandlers(this._eventSource);
					}
					this._eventSource = value;
					if (this._eventSource != null)
					{
						this.AttachSourceDownloadHandlers();
					}
				}
			}

			// Token: 0x0400302B RID: 12331
			private BitmapSource _eventSource;
		}
	}
}
