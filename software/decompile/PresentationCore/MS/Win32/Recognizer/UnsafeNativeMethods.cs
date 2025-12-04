using System;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Ink;

namespace MS.Win32.Recognizer
{
	// Token: 0x0200004E RID: 78
	internal static class UnsafeNativeMethods
	{
		// Token: 0x060000EF RID: 239
		[DllImport("mshwgst.dll")]
		internal static extern int CreateRecognizer([In] ref Guid clsid, out RecognizerSafeHandle hRec);

		// Token: 0x060000F0 RID: 240
		[DllImport("mshwgst.dll")]
		internal static extern int DestroyRecognizer([In] IntPtr hRec);

		// Token: 0x060000F1 RID: 241
		[DllImport("mshwgst.dll")]
		internal static extern int CreateContext([In] RecognizerSafeHandle hRec, out ContextSafeHandle hRecContext);

		// Token: 0x060000F2 RID: 242
		[DllImport("mshwgst.dll")]
		internal static extern int DestroyContext([In] IntPtr hRecContext);

		// Token: 0x060000F3 RID: 243
		[DllImport("mshwgst.dll")]
		internal static extern int AddStroke([In] ContextSafeHandle hRecContext, [In] ref PACKET_DESCRIPTION packetDesc, [In] uint cbPackets, [In] IntPtr pByte, [MarshalAs(UnmanagedType.LPStruct)] [In] NativeMethods.XFORM xForm);

		// Token: 0x060000F4 RID: 244
		[DllImport("mshwgst.dll")]
		internal static extern int SetEnabledUnicodeRanges([In] ContextSafeHandle hRecContext, [In] uint cRangs, [In] CHARACTER_RANGE[] charRanges);

		// Token: 0x060000F5 RID: 245
		[DllImport("mshwgst.dll")]
		internal static extern int EndInkInput([In] ContextSafeHandle hRecContext);

		// Token: 0x060000F6 RID: 246
		[DllImport("mshwgst.dll")]
		internal static extern int Process([In] ContextSafeHandle hRecContext, out bool partialProcessing);

		// Token: 0x060000F7 RID: 247
		[DllImport("mshwgst.dll")]
		internal static extern int GetAlternateList([In] ContextSafeHandle hRecContext, [In] [Out] ref RECO_RANGE recoRange, [In] [Out] ref uint cAlts, [In] [Out] IntPtr[] recAtls, [In] ALT_BREAKS breaks);

		// Token: 0x060000F8 RID: 248
		[DllImport("mshwgst.dll")]
		internal static extern int DestroyAlternate([In] IntPtr hRecAtls);

		// Token: 0x060000F9 RID: 249
		[DllImport("mshwgst.dll", CharSet = CharSet.Unicode)]
		internal static extern int GetString([In] IntPtr hRecAtls, out RECO_RANGE recoRange, [In] [Out] ref uint size, [In] [Out] StringBuilder recoString);

		// Token: 0x060000FA RID: 250
		[DllImport("mshwgst.dll")]
		internal static extern int GetConfidenceLevel([In] IntPtr hRecAtls, out RECO_RANGE recoRange, out RecognitionConfidence confidenceLevel);

		// Token: 0x060000FB RID: 251
		[DllImport("mshwgst.dll")]
		internal static extern int ResetContext([In] ContextSafeHandle hRecContext);

		// Token: 0x060000FC RID: 252
		[DllImport("mshwgst.dll")]
		internal static extern int GetLatticePtr([In] ContextSafeHandle hRecContext, [In] ref IntPtr pRecoLattice);
	}
}
