using System;
using System.Windows.Media.Composition;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Win32.PresentationCore;

namespace System.Windows.Media.Imaging
{
	// Token: 0x02000897 RID: 2199
	public sealed class RenderTargetBitmap : BitmapSource
	{
		// Token: 0x060056E9 RID: 22249 RVA: 0x001A4368 File Offset: 0x001A2968
		public RenderTargetBitmap(int pixelWidth, int pixelHeight, double dpiX, double dpiY, PixelFormat pixelFormat) : base(true)
		{
			if (pixelFormat.Format == PixelFormatEnum.Default)
			{
				pixelFormat = PixelFormats.Pbgra32;
			}
			else if (pixelFormat.Format != PixelFormatEnum.Pbgra32)
			{
				throw new ArgumentException(SR.Get("Effect_PixelFormat", new object[]
				{
					pixelFormat
				}), "pixelFormat");
			}
			if (pixelWidth <= 0)
			{
				throw new ArgumentOutOfRangeException("pixelWidth", SR.Get("ParameterMustBeGreaterThanZero"));
			}
			if (pixelHeight <= 0)
			{
				throw new ArgumentOutOfRangeException("pixelHeight", SR.Get("ParameterMustBeGreaterThanZero"));
			}
			if (dpiX < 2.220446049250313E-16)
			{
				dpiX = 96.0;
			}
			if (dpiY < 2.220446049250313E-16)
			{
				dpiY = 96.0;
			}
			this._bitmapInit.BeginInit();
			this._pixelWidth = pixelWidth;
			this._pixelHeight = pixelHeight;
			this._dpiX = dpiX;
			this._dpiY = dpiY;
			this._format = pixelFormat;
			this._bitmapInit.EndInit();
			this.FinalizeCreation();
		}

		// Token: 0x060056EA RID: 22250 RVA: 0x0014B560 File Offset: 0x00149B60
		internal RenderTargetBitmap() : base(true)
		{
		}

		// Token: 0x060056EB RID: 22251 RVA: 0x001A4460 File Offset: 0x001A2A60
		protected override Freezable CreateInstanceCore()
		{
			return new RenderTargetBitmap();
		}

		// Token: 0x060056EC RID: 22252 RVA: 0x001A4468 File Offset: 0x001A2A68
		private void CopyCommon(RenderTargetBitmap sourceBitmap)
		{
			this._bitmapInit.BeginInit();
			this._pixelWidth = sourceBitmap._pixelWidth;
			this._pixelHeight = sourceBitmap._pixelHeight;
			this._dpiX = sourceBitmap._dpiX;
			this._dpiY = sourceBitmap._dpiY;
			this._format = sourceBitmap._format;
			using (FactoryMaker factoryMaker = new FactoryMaker())
			{
				BitmapSourceSafeMILHandle bitmapSourceSafeMILHandle = BitmapSource.CreateCachedBitmap(null, base.WicSourceHandle, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad, null);
				object syncObject = this._syncObject;
				lock (syncObject)
				{
					base.WicSourceHandle = bitmapSourceSafeMILHandle;
				}
				HRESULT.Check(UnsafeNativeMethods.MILFactory2.CreateBitmapRenderTargetForBitmap(factoryMaker.FactoryPtr, bitmapSourceSafeMILHandle, out this._renderTargetBitmap));
			}
			this._bitmapInit.EndInit();
		}

		// Token: 0x060056ED RID: 22253 RVA: 0x001A4540 File Offset: 0x001A2B40
		protected override void CloneCore(Freezable sourceFreezable)
		{
			RenderTargetBitmap sourceBitmap = (RenderTargetBitmap)sourceFreezable;
			base.CloneCore(sourceFreezable);
			this.CopyCommon(sourceBitmap);
		}

		// Token: 0x060056EE RID: 22254 RVA: 0x001A4564 File Offset: 0x001A2B64
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			RenderTargetBitmap sourceBitmap = (RenderTargetBitmap)sourceFreezable;
			base.CloneCurrentValueCore(sourceFreezable);
			this.CopyCommon(sourceBitmap);
		}

		// Token: 0x060056EF RID: 22255 RVA: 0x001A4588 File Offset: 0x001A2B88
		protected override void GetAsFrozenCore(Freezable sourceFreezable)
		{
			RenderTargetBitmap sourceBitmap = (RenderTargetBitmap)sourceFreezable;
			base.GetAsFrozenCore(sourceFreezable);
			this.CopyCommon(sourceBitmap);
		}

		// Token: 0x060056F0 RID: 22256 RVA: 0x001A45AC File Offset: 0x001A2BAC
		protected override void GetCurrentValueAsFrozenCore(Freezable sourceFreezable)
		{
			RenderTargetBitmap sourceBitmap = (RenderTargetBitmap)sourceFreezable;
			base.GetCurrentValueAsFrozenCore(sourceFreezable);
			this.CopyCommon(sourceBitmap);
		}

		// Token: 0x060056F1 RID: 22257 RVA: 0x001A45CE File Offset: 0x001A2BCE
		public void Render(Visual visual)
		{
			new BitmapVisualManager(this).Render(visual);
		}

		// Token: 0x060056F2 RID: 22258 RVA: 0x001A45DC File Offset: 0x001A2BDC
		public void Clear()
		{
			HRESULT.Check(MILRenderTargetBitmap.Clear(this._renderTargetBitmap));
			this.RenderTargetContentsChanged();
		}

		// Token: 0x17001251 RID: 4689
		// (get) Token: 0x060056F3 RID: 22259 RVA: 0x001A45F4 File Offset: 0x001A2BF4
		internal SafeMILHandle MILRenderTarget
		{
			get
			{
				return this._renderTargetBitmap;
			}
		}

		// Token: 0x060056F4 RID: 22260 RVA: 0x001A45FC File Offset: 0x001A2BFC
		internal void RenderTargetContentsChanged()
		{
			this._isSourceCached = false;
			if (this._convertedDUCEPtr != null)
			{
				this._convertedDUCEPtr.Close();
				this._convertedDUCEPtr = null;
			}
			base.RegisterForAsyncUpdateResource();
			base.FireChanged();
		}

		// Token: 0x060056F5 RID: 22261 RVA: 0x001A462C File Offset: 0x001A2C2C
		internal override void FinalizeCreation()
		{
			try
			{
				using (FactoryMaker factoryMaker = new FactoryMaker())
				{
					SafeMILHandle safeMILHandle = null;
					HRESULT.Check(UnsafeNativeMethods.MILFactory2.CreateBitmapRenderTarget(factoryMaker.FactoryPtr, (uint)this._pixelWidth, (uint)this._pixelHeight, this._format.Format, (float)this._dpiX, (float)this._dpiY, MILRTInitializationFlags.MIL_RT_INITIALIZE_DEFAULT, out safeMILHandle));
					BitmapSourceSafeMILHandle bitmapSourceSafeMILHandle = null;
					HRESULT.Check(MILRenderTargetBitmap.GetBitmap(safeMILHandle, out bitmapSourceSafeMILHandle));
					object syncObject = this._syncObject;
					lock (syncObject)
					{
						this._renderTargetBitmap = safeMILHandle;
						bitmapSourceSafeMILHandle.CalculateSize();
						base.WicSourceHandle = bitmapSourceSafeMILHandle;
						this._isSourceCached = false;
					}
				}
				base.CreationCompleted = true;
				this.UpdateCachedSettings();
			}
			catch
			{
				this._bitmapInit.Reset();
				throw;
			}
		}

		// Token: 0x0400302D RID: 12333
		private SafeMILHandle _renderTargetBitmap;
	}
}
