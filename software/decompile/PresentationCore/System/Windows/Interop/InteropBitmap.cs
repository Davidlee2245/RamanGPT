using System;
using System.Windows.Media;
using System.Windows.Media.Composition;
using System.Windows.Media.Imaging;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Win32.PresentationCore;

namespace System.Windows.Interop
{
	// Token: 0x020005AB RID: 1451
	public sealed class InteropBitmap : BitmapSource
	{
		// Token: 0x06003A26 RID: 14886 RVA: 0x0014F53F File Offset: 0x0014DB3F
		private InteropBitmap() : base(true)
		{
		}

		// Token: 0x06003A27 RID: 14887 RVA: 0x0014F554 File Offset: 0x0014DB54
		internal InteropBitmap(IntPtr hbitmap, IntPtr hpalette, Int32Rect sourceRect, BitmapSizeOptions sizeOptions, WICBitmapAlphaChannelOption alphaOptions) : base(true)
		{
			this._bitmapInit.BeginInit();
			using (FactoryMaker factoryMaker = new FactoryMaker())
			{
				HRESULT.Check(UnsafeNativeMethods.WICImagingFactory.CreateBitmapFromHBITMAP(factoryMaker.ImagingFactoryPtr, hbitmap, hpalette, alphaOptions, out this._unmanagedSource));
			}
			this._unmanagedSource.CalculateSize();
			this._sizeOptions = sizeOptions;
			this._sourceRect = sourceRect;
			this._syncObject = this._unmanagedSource;
			this._bitmapInit.EndInit();
			this.FinalizeCreation();
		}

		// Token: 0x06003A28 RID: 14888 RVA: 0x0014F5F4 File Offset: 0x0014DBF4
		internal InteropBitmap(IntPtr hicon, Int32Rect sourceRect, BitmapSizeOptions sizeOptions) : base(true)
		{
			this._bitmapInit.BeginInit();
			using (FactoryMaker factoryMaker = new FactoryMaker())
			{
				HRESULT.Check(UnsafeNativeMethods.WICImagingFactory.CreateBitmapFromHICON(factoryMaker.ImagingFactoryPtr, hicon, out this._unmanagedSource));
			}
			this._unmanagedSource.CalculateSize();
			this._sourceRect = sourceRect;
			this._sizeOptions = sizeOptions;
			this._syncObject = this._unmanagedSource;
			this._bitmapInit.EndInit();
			this.FinalizeCreation();
		}

		// Token: 0x06003A29 RID: 14889 RVA: 0x0014F690 File Offset: 0x0014DC90
		internal InteropBitmap(IntPtr section, int pixelWidth, int pixelHeight, PixelFormat format, int stride, int offset) : base(true)
		{
			this._bitmapInit.BeginInit();
			if (pixelWidth <= 0)
			{
				throw new ArgumentOutOfRangeException("pixelWidth", SR.Get("ParameterMustBeGreaterThanZero"));
			}
			if (pixelHeight <= 0)
			{
				throw new ArgumentOutOfRangeException("pixelHeight", SR.Get("ParameterMustBeGreaterThanZero"));
			}
			Guid guid = format.Guid;
			HRESULT.Check(UnsafeNativeMethods.WindowsCodecApi.CreateBitmapFromSection((uint)pixelWidth, (uint)pixelHeight, ref guid, section, (uint)stride, (uint)offset, out this._unmanagedSource));
			this._unmanagedSource.CalculateSize();
			this._sourceRect = Int32Rect.Empty;
			this._sizeOptions = null;
			this._syncObject = this._unmanagedSource;
			this._bitmapInit.EndInit();
			this.FinalizeCreation();
		}

		// Token: 0x06003A2A RID: 14890 RVA: 0x0014F747 File Offset: 0x0014DD47
		protected override Freezable CreateInstanceCore()
		{
			return new InteropBitmap();
		}

		// Token: 0x06003A2B RID: 14891 RVA: 0x0014F74E File Offset: 0x0014DD4E
		private void CopyCommon(InteropBitmap sourceBitmapSource)
		{
			base.Animatable_IsResourceInvalidationNecessary = false;
			this._unmanagedSource = sourceBitmapSource._unmanagedSource;
			this._sourceRect = sourceBitmapSource._sourceRect;
			this._sizeOptions = sourceBitmapSource._sizeOptions;
			this.InitFromWICSource(sourceBitmapSource.WicSourceHandle);
			base.Animatable_IsResourceInvalidationNecessary = true;
		}

		// Token: 0x06003A2C RID: 14892 RVA: 0x0014F790 File Offset: 0x0014DD90
		protected override void CloneCore(Freezable sourceFreezable)
		{
			InteropBitmap sourceBitmapSource = (InteropBitmap)sourceFreezable;
			base.CloneCore(sourceFreezable);
			this.CopyCommon(sourceBitmapSource);
		}

		// Token: 0x06003A2D RID: 14893 RVA: 0x0014F7B4 File Offset: 0x0014DDB4
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			InteropBitmap sourceBitmapSource = (InteropBitmap)sourceFreezable;
			base.CloneCurrentValueCore(sourceFreezable);
			this.CopyCommon(sourceBitmapSource);
		}

		// Token: 0x06003A2E RID: 14894 RVA: 0x0014F7D8 File Offset: 0x0014DDD8
		protected override void GetAsFrozenCore(Freezable sourceFreezable)
		{
			InteropBitmap sourceBitmapSource = (InteropBitmap)sourceFreezable;
			base.GetAsFrozenCore(sourceFreezable);
			this.CopyCommon(sourceBitmapSource);
		}

		// Token: 0x06003A2F RID: 14895 RVA: 0x0014F7FC File Offset: 0x0014DDFC
		protected override void GetCurrentValueAsFrozenCore(Freezable sourceFreezable)
		{
			InteropBitmap sourceBitmapSource = (InteropBitmap)sourceFreezable;
			base.GetCurrentValueAsFrozenCore(sourceFreezable);
			this.CopyCommon(sourceBitmapSource);
		}

		// Token: 0x06003A30 RID: 14896 RVA: 0x0014BA0C File Offset: 0x0014A00C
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

		// Token: 0x06003A31 RID: 14897 RVA: 0x0014F820 File Offset: 0x0014DE20
		public void Invalidate()
		{
			this.Invalidate(null);
		}

		// Token: 0x06003A32 RID: 14898 RVA: 0x0014F83C File Offset: 0x0014DE3C
		public unsafe void Invalidate(Int32Rect? dirtyRect)
		{
			if (dirtyRect != null)
			{
				dirtyRect.Value.ValidateForDirtyRect("dirtyRect", this._pixelWidth, this._pixelHeight);
				if (!dirtyRect.Value.HasArea)
				{
					return;
				}
			}
			base.WritePreamble();
			if (this._unmanagedSource != null)
			{
				if (base.UsableWithoutCache)
				{
					int i = 0;
					int channelCount = this._duceResource.GetChannelCount();
					while (i < channelCount)
					{
						DUCE.Channel channel = this._duceResource.GetChannel(i);
						DUCE.MILCMD_BITMAP_INVALIDATE milcmd_BITMAP_INVALIDATE;
						milcmd_BITMAP_INVALIDATE.Type = MILCMD.MilCmdBitmapInvalidate;
						milcmd_BITMAP_INVALIDATE.Handle = this._duceResource.GetHandle(channel);
						bool flag = dirtyRect != null;
						if (flag)
						{
							milcmd_BITMAP_INVALIDATE.DirtyRect.left = dirtyRect.Value.X;
							milcmd_BITMAP_INVALIDATE.DirtyRect.top = dirtyRect.Value.Y;
							milcmd_BITMAP_INVALIDATE.DirtyRect.right = dirtyRect.Value.X + dirtyRect.Value.Width;
							milcmd_BITMAP_INVALIDATE.DirtyRect.bottom = dirtyRect.Value.Y + dirtyRect.Value.Height;
						}
						milcmd_BITMAP_INVALIDATE.UseDirtyRect = (flag ? 1U : 0U);
						channel.SendCommand((byte*)(&milcmd_BITMAP_INVALIDATE), sizeof(DUCE.MILCMD_BITMAP_INVALIDATE));
						i++;
					}
				}
				else
				{
					this._needsUpdate = true;
					base.RegisterForAsyncUpdateResource();
				}
			}
			base.WritePostscript();
		}

		// Token: 0x06003A33 RID: 14899 RVA: 0x0014F9B8 File Offset: 0x0014DFB8
		internal override void FinalizeCreation()
		{
			BitmapSourceSafeMILHandle bitmapSourceSafeMILHandle = null;
			BitmapSourceSafeMILHandle bitmapSourceSafeMILHandle2 = null;
			BitmapSourceSafeMILHandle bitmapSourceSafeMILHandle3 = this._unmanagedSource;
			HRESULT.Check(UnsafeNativeMethods.WICBitmap.SetResolution(this._unmanagedSource, 96.0, 96.0));
			using (FactoryMaker factoryMaker = new FactoryMaker())
			{
				IntPtr imagingFactoryPtr = factoryMaker.ImagingFactoryPtr;
				if (!this._sourceRect.IsEmpty)
				{
					HRESULT.Check(UnsafeNativeMethods.WICImagingFactory.CreateBitmapClipper(imagingFactoryPtr, out bitmapSourceSafeMILHandle));
					object syncObject = this._syncObject;
					lock (syncObject)
					{
						HRESULT.Check(UnsafeNativeMethods.WICBitmapClipper.Initialize(bitmapSourceSafeMILHandle, bitmapSourceSafeMILHandle3, ref this._sourceRect));
					}
					bitmapSourceSafeMILHandle3 = bitmapSourceSafeMILHandle;
				}
				if (this._sizeOptions != null)
				{
					if (this._sizeOptions.DoesScale)
					{
						uint width;
						uint height;
						this._sizeOptions.GetScaledWidthAndHeight((uint)this._sizeOptions.PixelWidth, (uint)this._sizeOptions.PixelHeight, out width, out height);
						HRESULT.Check(UnsafeNativeMethods.WICImagingFactory.CreateBitmapScaler(imagingFactoryPtr, out bitmapSourceSafeMILHandle2));
						object syncObject = this._syncObject;
						lock (syncObject)
						{
							HRESULT.Check(UnsafeNativeMethods.WICBitmapScaler.Initialize(bitmapSourceSafeMILHandle2, bitmapSourceSafeMILHandle3, width, height, WICInterpolationMode.Fant));
							goto IL_15E;
						}
					}
					if (this._sizeOptions.Rotation != Rotation.Rotate0)
					{
						HRESULT.Check(UnsafeNativeMethods.WICImagingFactory.CreateBitmapFlipRotator(imagingFactoryPtr, out bitmapSourceSafeMILHandle2));
						object syncObject = this._syncObject;
						lock (syncObject)
						{
							HRESULT.Check(UnsafeNativeMethods.WICBitmapFlipRotator.Initialize(bitmapSourceSafeMILHandle2, bitmapSourceSafeMILHandle3, this._sizeOptions.WICTransformOptions));
						}
					}
					IL_15E:
					if (bitmapSourceSafeMILHandle2 != null)
					{
						bitmapSourceSafeMILHandle3 = bitmapSourceSafeMILHandle2;
					}
				}
				base.WicSourceHandle = bitmapSourceSafeMILHandle3;
				this._isSourceCached = true;
			}
			base.CreationCompleted = true;
			this.UpdateCachedSettings();
		}

		// Token: 0x0400263F RID: 9791
		private BitmapSourceSafeMILHandle _unmanagedSource;

		// Token: 0x04002640 RID: 9792
		private Int32Rect _sourceRect = Int32Rect.Empty;

		// Token: 0x04002641 RID: 9793
		private BitmapSizeOptions _sizeOptions;
	}
}
