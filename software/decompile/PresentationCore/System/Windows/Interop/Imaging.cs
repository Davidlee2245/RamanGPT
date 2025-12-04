using System;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using MS.Internal;

namespace System.Windows.Interop
{
	// Token: 0x0200042E RID: 1070
	public static class Imaging
	{
		// Token: 0x06002E1D RID: 11805 RVA: 0x00126ADD File Offset: 0x001250DD
		public static BitmapSource CreateBitmapSourceFromHBitmap(IntPtr bitmap, IntPtr palette, Int32Rect sourceRect, BitmapSizeOptions sizeOptions)
		{
			return Imaging.CriticalCreateBitmapSourceFromHBitmap(bitmap, palette, sourceRect, sizeOptions, WICBitmapAlphaChannelOption.WICBitmapUseAlpha);
		}

		// Token: 0x06002E1E RID: 11806 RVA: 0x00126AE9 File Offset: 0x001250E9
		internal static BitmapSource CriticalCreateBitmapSourceFromHBitmap(IntPtr bitmap, IntPtr palette, Int32Rect sourceRect, BitmapSizeOptions sizeOptions, WICBitmapAlphaChannelOption alphaOptions)
		{
			if (bitmap == IntPtr.Zero)
			{
				throw new ArgumentNullException("bitmap");
			}
			return new InteropBitmap(bitmap, palette, sourceRect, sizeOptions, alphaOptions);
		}

		// Token: 0x06002E1F RID: 11807 RVA: 0x00126B0E File Offset: 0x0012510E
		public static BitmapSource CreateBitmapSourceFromHIcon(IntPtr icon, Int32Rect sourceRect, BitmapSizeOptions sizeOptions)
		{
			if (icon == IntPtr.Zero)
			{
				throw new ArgumentNullException("icon");
			}
			return new InteropBitmap(icon, sourceRect, sizeOptions);
		}

		// Token: 0x06002E20 RID: 11808 RVA: 0x00126B30 File Offset: 0x00125130
		public static BitmapSource CreateBitmapSourceFromMemorySection(IntPtr section, int pixelWidth, int pixelHeight, PixelFormat format, int stride, int offset)
		{
			if (section == IntPtr.Zero)
			{
				throw new ArgumentNullException("section");
			}
			return new InteropBitmap(section, pixelWidth, pixelHeight, format, stride, offset);
		}
	}
}
