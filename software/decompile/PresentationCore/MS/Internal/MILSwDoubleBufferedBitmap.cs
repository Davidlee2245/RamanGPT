using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MS.Internal
{
	// Token: 0x0200009F RID: 159
	internal static class MILSwDoubleBufferedBitmap
	{
		// Token: 0x060001B8 RID: 440
		[DllImport("wpfgfx_cor3.dll", EntryPoint = "MILSwDoubleBufferedBitmapCreate")]
		internal static extern int Create(uint width, uint height, double dpiX, double dpiY, ref Guid pixelFormatGuid, SafeMILHandle pPalette, out SafeMILHandle ppSwDoubleBufferedBitmap);

		// Token: 0x060001B9 RID: 441
		[DllImport("wpfgfx_cor3.dll", EntryPoint = "MILSwDoubleBufferedBitmapGetBackBuffer", PreserveSig = false)]
		internal static extern void GetBackBuffer(SafeMILHandle THIS_PTR, out BitmapSourceSafeMILHandle pBackBuffer, out uint pBackBufferSize);

		// Token: 0x060001BA RID: 442
		[DllImport("wpfgfx_cor3.dll", EntryPoint = "MILSwDoubleBufferedBitmapAddDirtyRect", PreserveSig = false)]
		internal static extern void AddDirtyRect(SafeMILHandle THIS_PTR, ref Int32Rect dirtyRect);

		// Token: 0x060001BB RID: 443
		[DllImport("wpfgfx_cor3.dll", EntryPoint = "MILSwDoubleBufferedBitmapProtectBackBuffer")]
		internal static extern int ProtectBackBuffer(SafeMILHandle THIS_PTR);
	}
}
