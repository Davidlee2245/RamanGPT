using System;
using System.Runtime.InteropServices;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MS.Internal
{
	// Token: 0x0200009D RID: 157
	internal static class MILRenderTargetBitmap
	{
		// Token: 0x060001A1 RID: 417
		[DllImport("wpfgfx_cor3.dll", EntryPoint = "MILRenderTargetBitmapGetBitmap")]
		internal static extern int GetBitmap(SafeMILHandle THIS_PTR, out BitmapSourceSafeMILHandle ppIBitmap);

		// Token: 0x060001A2 RID: 418
		[DllImport("wpfgfx_cor3.dll", EntryPoint = "MILRenderTargetBitmapClear")]
		internal static extern int Clear(SafeMILHandle THIS_PTR);
	}
}
