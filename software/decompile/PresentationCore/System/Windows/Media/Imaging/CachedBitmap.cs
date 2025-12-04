using System;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Win32.PresentationCore;

namespace System.Windows.Media.Imaging
{
	// Token: 0x0200058A RID: 1418
	public sealed class CachedBitmap : BitmapSource
	{
		// Token: 0x060038E0 RID: 14560 RVA: 0x0014B464 File Offset: 0x00149A64
		public CachedBitmap(BitmapSource source, BitmapCreateOptions createOptions, BitmapCacheOption cacheOption) : base(true)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			this.BeginInit();
			this._source = source;
			base.RegisterDownloadEventSource(this._source);
			this._createOptions = createOptions;
			this._cacheOption = cacheOption;
			this._syncObject = source.SyncObject;
			this.EndInit();
		}

		// Token: 0x060038E1 RID: 14561 RVA: 0x0014B4C0 File Offset: 0x00149AC0
		internal CachedBitmap(int pixelWidth, int pixelHeight, double dpiX, double dpiY, PixelFormat pixelFormat, BitmapPalette palette, IntPtr buffer, int bufferSize, int stride) : base(true)
		{
			this.InitFromMemoryPtr(pixelWidth, pixelHeight, dpiX, dpiY, pixelFormat, palette, buffer, bufferSize, stride);
		}

		// Token: 0x060038E2 RID: 14562 RVA: 0x0014B4EC File Offset: 0x00149AEC
		internal CachedBitmap(BitmapSourceSafeMILHandle bitmap) : base(true)
		{
			if (bitmap == null)
			{
				throw new ArgumentNullException("bitmap");
			}
			this._bitmapInit.BeginInit();
			this._source = null;
			this._createOptions = BitmapCreateOptions.None;
			this._cacheOption = BitmapCacheOption.OnLoad;
			bitmap.CalculateSize();
			base.WicSourceHandle = bitmap;
			this._syncObject = base.WicSourceHandle;
			base.IsSourceCached = true;
			base.CreationCompleted = true;
			this._bitmapInit.EndInit();
		}

		// Token: 0x060038E3 RID: 14563 RVA: 0x0014B560 File Offset: 0x00149B60
		private CachedBitmap() : base(true)
		{
		}

		// Token: 0x060038E4 RID: 14564 RVA: 0x0014B56C File Offset: 0x00149B6C
		internal unsafe CachedBitmap(int pixelWidth, int pixelHeight, double dpiX, double dpiY, PixelFormat pixelFormat, BitmapPalette palette, Array pixels, int stride) : base(true)
		{
			if (pixels == null)
			{
				throw new ArgumentNullException("pixels");
			}
			if (pixels.Rank != 1)
			{
				throw new ArgumentException(SR.Get("Collection_BadRank"), "pixels");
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
			int bufferSize = num * pixels.Length;
			if (pixels is byte[])
			{
				byte[] array;
				void* value;
				if ((array = (byte[])pixels) == null || array.Length == 0)
				{
					value = null;
				}
				else
				{
					value = (void*)(&array[0]);
				}
				this.InitFromMemoryPtr(pixelWidth, pixelHeight, dpiX, dpiY, pixelFormat, palette, (IntPtr)value, bufferSize, stride);
				array = null;
				return;
			}
			if (pixels is short[])
			{
				short[] array2;
				void* value2;
				if ((array2 = (short[])pixels) == null || array2.Length == 0)
				{
					value2 = null;
				}
				else
				{
					value2 = (void*)(&array2[0]);
				}
				this.InitFromMemoryPtr(pixelWidth, pixelHeight, dpiX, dpiY, pixelFormat, palette, (IntPtr)value2, bufferSize, stride);
				array2 = null;
				return;
			}
			if (pixels is ushort[])
			{
				ushort[] array3;
				void* value3;
				if ((array3 = (ushort[])pixels) == null || array3.Length == 0)
				{
					value3 = null;
				}
				else
				{
					value3 = (void*)(&array3[0]);
				}
				this.InitFromMemoryPtr(pixelWidth, pixelHeight, dpiX, dpiY, pixelFormat, palette, (IntPtr)value3, bufferSize, stride);
				array3 = null;
				return;
			}
			if (pixels is int[])
			{
				int[] array4;
				void* value4;
				if ((array4 = (int[])pixels) == null || array4.Length == 0)
				{
					value4 = null;
				}
				else
				{
					value4 = (void*)(&array4[0]);
				}
				this.InitFromMemoryPtr(pixelWidth, pixelHeight, dpiX, dpiY, pixelFormat, palette, (IntPtr)value4, bufferSize, stride);
				array4 = null;
				return;
			}
			if (pixels is uint[])
			{
				uint[] array5;
				void* value5;
				if ((array5 = (uint[])pixels) == null || array5.Length == 0)
				{
					value5 = null;
				}
				else
				{
					value5 = (void*)(&array5[0]);
				}
				this.InitFromMemoryPtr(pixelWidth, pixelHeight, dpiX, dpiY, pixelFormat, palette, (IntPtr)value5, bufferSize, stride);
				array5 = null;
				return;
			}
			if (pixels is float[])
			{
				float[] array6;
				void* value6;
				if ((array6 = (float[])pixels) == null || array6.Length == 0)
				{
					value6 = null;
				}
				else
				{
					value6 = (void*)(&array6[0]);
				}
				this.InitFromMemoryPtr(pixelWidth, pixelHeight, dpiX, dpiY, pixelFormat, palette, (IntPtr)value6, bufferSize, stride);
				array6 = null;
				return;
			}
			if (pixels is double[])
			{
				double[] array7;
				void* value7;
				if ((array7 = (double[])pixels) == null || array7.Length == 0)
				{
					value7 = null;
				}
				else
				{
					value7 = (void*)(&array7[0]);
				}
				this.InitFromMemoryPtr(pixelWidth, pixelHeight, dpiX, dpiY, pixelFormat, palette, (IntPtr)value7, bufferSize, stride);
				array7 = null;
			}
		}

		// Token: 0x060038E5 RID: 14565 RVA: 0x0014B814 File Offset: 0x00149E14
		private void CopyCommon(CachedBitmap sourceBitmap)
		{
			base.Animatable_IsResourceInvalidationNecessary = false;
			if (sourceBitmap._source != null)
			{
				this.BeginInit();
				this._syncObject = sourceBitmap._syncObject;
				this._source = sourceBitmap._source;
				base.RegisterDownloadEventSource(this._source);
				this._createOptions = sourceBitmap._createOptions;
				this._cacheOption = sourceBitmap._cacheOption;
				if (this._cacheOption == BitmapCacheOption.Default)
				{
					this._cacheOption = BitmapCacheOption.OnLoad;
				}
				this.EndInit();
			}
			else
			{
				this.InitFromWICSource(sourceBitmap.WicSourceHandle);
			}
			base.Animatable_IsResourceInvalidationNecessary = true;
		}

		// Token: 0x060038E6 RID: 14566 RVA: 0x0014B89C File Offset: 0x00149E9C
		private void BeginInit()
		{
			this._bitmapInit.BeginInit();
		}

		// Token: 0x060038E7 RID: 14567 RVA: 0x0014B8A9 File Offset: 0x00149EA9
		private void EndInit()
		{
			this._bitmapInit.EndInit();
			if (!base.DelayCreation)
			{
				this.FinalizeCreation();
			}
		}

		// Token: 0x060038E8 RID: 14568 RVA: 0x0014B8C4 File Offset: 0x00149EC4
		internal override void FinalizeCreation()
		{
			object syncObject = this._syncObject;
			lock (syncObject)
			{
				base.WicSourceHandle = BitmapSource.CreateCachedBitmap(this._source as BitmapFrame, this._source.WicSourceHandle, this._createOptions, this._cacheOption, this._source.Palette);
			}
			base.IsSourceCached = (this._cacheOption != BitmapCacheOption.None);
			base.CreationCompleted = true;
			this.UpdateCachedSettings();
		}

		// Token: 0x060038E9 RID: 14569 RVA: 0x0014B958 File Offset: 0x00149F58
		public new CachedBitmap Clone()
		{
			return (CachedBitmap)base.Clone();
		}

		// Token: 0x060038EA RID: 14570 RVA: 0x0014B965 File Offset: 0x00149F65
		public new CachedBitmap CloneCurrentValue()
		{
			return (CachedBitmap)base.CloneCurrentValue();
		}

		// Token: 0x060038EB RID: 14571 RVA: 0x0014B972 File Offset: 0x00149F72
		protected override Freezable CreateInstanceCore()
		{
			return new CachedBitmap();
		}

		// Token: 0x060038EC RID: 14572 RVA: 0x0014B97C File Offset: 0x00149F7C
		protected override void CloneCore(Freezable sourceFreezable)
		{
			CachedBitmap sourceBitmap = (CachedBitmap)sourceFreezable;
			base.CloneCore(sourceFreezable);
			this.CopyCommon(sourceBitmap);
		}

		// Token: 0x060038ED RID: 14573 RVA: 0x0014B9A0 File Offset: 0x00149FA0
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			CachedBitmap sourceBitmap = (CachedBitmap)sourceFreezable;
			base.CloneCurrentValueCore(sourceFreezable);
			this.CopyCommon(sourceBitmap);
		}

		// Token: 0x060038EE RID: 14574 RVA: 0x0014B9C4 File Offset: 0x00149FC4
		protected override void GetAsFrozenCore(Freezable sourceFreezable)
		{
			CachedBitmap sourceBitmap = (CachedBitmap)sourceFreezable;
			base.GetAsFrozenCore(sourceFreezable);
			this.CopyCommon(sourceBitmap);
		}

		// Token: 0x060038EF RID: 14575 RVA: 0x0014B9E8 File Offset: 0x00149FE8
		protected override void GetCurrentValueAsFrozenCore(Freezable sourceFreezable)
		{
			CachedBitmap sourceBitmap = (CachedBitmap)sourceFreezable;
			base.GetCurrentValueAsFrozenCore(sourceFreezable);
			this.CopyCommon(sourceBitmap);
		}

		// Token: 0x060038F0 RID: 14576 RVA: 0x0014BA0C File Offset: 0x0014A00C
		private void InitFromWICSource(SafeMILHandle wicSource)
		{
			this._bitmapInit.BeginInit();
			BitmapSourceSafeMILHandle bitmapSourceSafeMILHandle = null;
			object syncObject = this._syncObject;
			lock (syncObject)
			{
				using (FactoryMaker factoryMaker = new FactoryMaker())
				{
					HRESULT.Check(UnsafeNativeMethods.WICImagingFactory.CreateBitmapFromSource(factoryMaker.ImagingFactoryPtr, wicSource, WICBitmapCreateCacheOptions.WICBitmapCacheOnLoad, out bitmapSourceSafeMILHandle));
				}
				bitmapSourceSafeMILHandle.CalculateSize();
			}
			base.WicSourceHandle = bitmapSourceSafeMILHandle;
			this._isSourceCached = true;
			this._bitmapInit.EndInit();
			this.UpdateCachedSettings();
		}

		// Token: 0x060038F1 RID: 14577 RVA: 0x0014BAAC File Offset: 0x0014A0AC
		private void InitFromMemoryPtr(int pixelWidth, int pixelHeight, double dpiX, double dpiY, PixelFormat pixelFormat, BitmapPalette palette, IntPtr buffer, int bufferSize, int stride)
		{
			if (pixelFormat.Palettized && palette == null)
			{
				throw new InvalidOperationException(SR.Get("Image_IndexedPixelFormatRequiresPalette"));
			}
			if (pixelFormat.Format == PixelFormatEnum.Default && pixelFormat.Guid == WICPixelFormatGUIDs.WICPixelFormatDontCare)
			{
				throw new ArgumentException(SR.Get("Effect_PixelFormat", new object[]
				{
					pixelFormat
				}), "pixelFormat");
			}
			this._bitmapInit.BeginInit();
			try
			{
				Guid guid = pixelFormat.Guid;
				BitmapSourceSafeMILHandle bitmapSourceSafeMILHandle;
				using (FactoryMaker factoryMaker = new FactoryMaker())
				{
					HRESULT.Check(UnsafeNativeMethods.WICImagingFactory.CreateBitmapFromMemory(factoryMaker.ImagingFactoryPtr, (uint)pixelWidth, (uint)pixelHeight, ref guid, (uint)stride, (uint)bufferSize, buffer, out bitmapSourceSafeMILHandle));
					bitmapSourceSafeMILHandle.CalculateSize();
				}
				HRESULT.Check(UnsafeNativeMethods.WICBitmap.SetResolution(bitmapSourceSafeMILHandle, dpiX, dpiY));
				if (pixelFormat.Palettized)
				{
					HRESULT.Check(UnsafeNativeMethods.WICBitmap.SetPalette(bitmapSourceSafeMILHandle, palette.InternalPalette));
				}
				base.WicSourceHandle = bitmapSourceSafeMILHandle;
				this._isSourceCached = true;
			}
			catch
			{
				this._bitmapInit.Reset();
				throw;
			}
			this._createOptions = BitmapCreateOptions.PreservePixelFormat;
			this._cacheOption = BitmapCacheOption.OnLoad;
			this._syncObject = base.WicSourceHandle;
			this._bitmapInit.EndInit();
			this.UpdateCachedSettings();
		}

		// Token: 0x040024CE RID: 9422
		private BitmapSource _source;

		// Token: 0x040024CF RID: 9423
		private BitmapCreateOptions _createOptions;

		// Token: 0x040024D0 RID: 9424
		private BitmapCacheOption _cacheOption;
	}
}
