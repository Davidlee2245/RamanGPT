using System;
using System.Windows.Media.Composition;
using System.Windows.Threading;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Win32.PresentationCore;

namespace System.Windows.Media.Imaging
{
	// Token: 0x02000896 RID: 2198
	internal class BitmapVisualManager : DispatcherObject
	{
		// Token: 0x060056E5 RID: 22245 RVA: 0x00088418 File Offset: 0x00086A18
		private BitmapVisualManager()
		{
		}

		// Token: 0x060056E6 RID: 22246 RVA: 0x001A420A File Offset: 0x001A280A
		public BitmapVisualManager(RenderTargetBitmap bitmapTarget)
		{
			if (bitmapTarget == null)
			{
				throw new ArgumentNullException("bitmapTarget");
			}
			if (bitmapTarget.IsFrozen)
			{
				throw new ArgumentException(SR.Get("Image_CantBeFrozen", null));
			}
			this._bitmapTarget = bitmapTarget;
		}

		// Token: 0x060056E7 RID: 22247 RVA: 0x001A4240 File Offset: 0x001A2840
		public void Render(Visual visual)
		{
			this.Render(visual, Matrix.Identity, Rect.Empty);
		}

		// Token: 0x060056E8 RID: 22248 RVA: 0x001A4254 File Offset: 0x001A2854
		internal void Render(Visual visual, Matrix worldTransform, Rect windowClip)
		{
			if (visual == null)
			{
				throw new ArgumentNullException("visual");
			}
			if (this._bitmapTarget.IsFrozen)
			{
				throw new ArgumentException(SR.Get("Image_CantBeFrozen"));
			}
			int pixelWidth = this._bitmapTarget.PixelWidth;
			int pixelHeight = this._bitmapTarget.PixelHeight;
			double num = this._bitmapTarget.DpiX;
			double num2 = this._bitmapTarget.DpiY;
			if (pixelWidth <= 0 || pixelHeight <= 0)
			{
				return;
			}
			if (num <= 0.0 || num2 <= 0.0)
			{
				num = 96.0;
				num2 = 96.0;
			}
			SafeMILHandle milrenderTarget = this._bitmapTarget.MILRenderTarget;
			IntPtr zero = IntPtr.Zero;
			try
			{
				MediaContext currentMediaContext = MediaContext.CurrentMediaContext;
				DUCE.Channel channel = currentMediaContext.AllocateSyncChannel();
				Guid iid_IMILRenderTargetBitmap = MILGuidData.IID_IMILRenderTargetBitmap;
				HRESULT.Check(UnsafeNativeMethods.MILUnknown.QueryInterface(milrenderTarget, ref iid_IMILRenderTargetBitmap, out zero));
				Renderer.Render(zero, channel, visual, pixelWidth, pixelHeight, num, num2, worldTransform, windowClip);
				currentMediaContext.ReleaseSyncChannel(channel);
			}
			finally
			{
				UnsafeNativeMethods.MILUnknown.ReleaseInterface(ref zero);
			}
			this._bitmapTarget.RenderTargetContentsChanged();
		}

		// Token: 0x0400302C RID: 12332
		private RenderTargetBitmap _bitmapTarget;
	}
}
