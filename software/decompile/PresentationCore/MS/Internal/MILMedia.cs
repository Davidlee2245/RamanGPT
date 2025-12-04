using System;
using System.Runtime.InteropServices;
using System.Windows.Media;

namespace MS.Internal
{
	// Token: 0x0200009E RID: 158
	internal static class MILMedia
	{
		// Token: 0x060001A3 RID: 419
		[DllImport("wpfgfx_cor3.dll", EntryPoint = "MILMediaOpen")]
		internal static extern int Open(SafeMediaHandle THIS_PTR, [MarshalAs(UnmanagedType.BStr)] [In] string src);

		// Token: 0x060001A4 RID: 420
		[DllImport("wpfgfx_cor3.dll", EntryPoint = "MILMediaStop")]
		internal static extern int Stop(SafeMediaHandle THIS_PTR);

		// Token: 0x060001A5 RID: 421
		[DllImport("wpfgfx_cor3.dll", EntryPoint = "MILMediaClose")]
		internal static extern int Close(SafeMediaHandle THIS_PTR);

		// Token: 0x060001A6 RID: 422
		[DllImport("wpfgfx_cor3.dll", EntryPoint = "MILMediaGetPosition")]
		internal static extern int GetPosition(SafeMediaHandle THIS_PTR, ref long pllTime);

		// Token: 0x060001A7 RID: 423
		[DllImport("wpfgfx_cor3.dll", EntryPoint = "MILMediaSetPosition")]
		internal static extern int SetPosition(SafeMediaHandle THIS_PTR, long llTime);

		// Token: 0x060001A8 RID: 424
		[DllImport("wpfgfx_cor3.dll", EntryPoint = "MILMediaSetVolume")]
		internal static extern int SetVolume(SafeMediaHandle THIS_PTR, double dblVolume);

		// Token: 0x060001A9 RID: 425
		[DllImport("wpfgfx_cor3.dll", EntryPoint = "MILMediaSetBalance")]
		internal static extern int SetBalance(SafeMediaHandle THIS_PTR, double dblBalance);

		// Token: 0x060001AA RID: 426
		[DllImport("wpfgfx_cor3.dll", EntryPoint = "MILMediaSetIsScrubbingEnabled")]
		internal static extern int SetIsScrubbingEnabled(SafeMediaHandle THIS_PTR, bool isScrubbingEnabled);

		// Token: 0x060001AB RID: 427
		[DllImport("wpfgfx_cor3.dll", EntryPoint = "MILMediaIsBuffering")]
		internal static extern int IsBuffering(SafeMediaHandle THIS_PTR, ref bool pIsBuffering);

		// Token: 0x060001AC RID: 428
		[DllImport("wpfgfx_cor3.dll", EntryPoint = "MILMediaCanPause")]
		internal static extern int CanPause(SafeMediaHandle THIS_PTR, ref bool pCanPause);

		// Token: 0x060001AD RID: 429
		[DllImport("wpfgfx_cor3.dll", EntryPoint = "MILMediaGetDownloadProgress")]
		internal static extern int GetDownloadProgress(SafeMediaHandle THIS_PTR, ref double pProgress);

		// Token: 0x060001AE RID: 430
		[DllImport("wpfgfx_cor3.dll", EntryPoint = "MILMediaGetBufferingProgress")]
		internal static extern int GetBufferingProgress(SafeMediaHandle THIS_PTR, ref double pProgress);

		// Token: 0x060001AF RID: 431
		[DllImport("wpfgfx_cor3.dll", EntryPoint = "MILMediaSetRate")]
		internal static extern int SetRate(SafeMediaHandle THIS_PTR, double dblRate);

		// Token: 0x060001B0 RID: 432
		[DllImport("wpfgfx_cor3.dll", EntryPoint = "MILMediaHasVideo")]
		internal static extern int HasVideo(SafeMediaHandle THIS_PTR, ref bool pfHasVideo);

		// Token: 0x060001B1 RID: 433
		[DllImport("wpfgfx_cor3.dll", EntryPoint = "MILMediaHasAudio")]
		internal static extern int HasAudio(SafeMediaHandle THIS_PTR, ref bool pfHasAudio);

		// Token: 0x060001B2 RID: 434
		[DllImport("wpfgfx_cor3.dll", EntryPoint = "MILMediaGetNaturalHeight")]
		internal static extern int GetNaturalHeight(SafeMediaHandle THIS_PTR, ref uint puiHeight);

		// Token: 0x060001B3 RID: 435
		[DllImport("wpfgfx_cor3.dll", EntryPoint = "MILMediaGetNaturalWidth")]
		internal static extern int GetNaturalWidth(SafeMediaHandle THIS_PTR, ref uint puiWidth);

		// Token: 0x060001B4 RID: 436
		[DllImport("wpfgfx_cor3.dll", EntryPoint = "MILMediaGetMediaLength")]
		internal static extern int GetMediaLength(SafeMediaHandle THIS_PTR, ref long pllLength);

		// Token: 0x060001B5 RID: 437
		[DllImport("wpfgfx_cor3.dll", EntryPoint = "MILMediaNeedUIFrameUpdate")]
		internal static extern int NeedUIFrameUpdate(SafeMediaHandle THIS_PTR);

		// Token: 0x060001B6 RID: 438
		[DllImport("wpfgfx_cor3.dll", EntryPoint = "MILMediaShutdown")]
		internal static extern int Shutdown(IntPtr THIS_PTR);

		// Token: 0x060001B7 RID: 439
		[DllImport("wpfgfx_cor3.dll", EntryPoint = "MILMediaProcessExitHandler")]
		internal static extern int ProcessExitHandler(SafeMediaHandle THIS_PTR);
	}
}
