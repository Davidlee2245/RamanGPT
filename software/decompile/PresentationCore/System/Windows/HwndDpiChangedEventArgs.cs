using System;
using System.ComponentModel;
using MS.Win32;

namespace System.Windows
{
	// Token: 0x0200043C RID: 1084
	public sealed class HwndDpiChangedEventArgs : HandledEventArgs
	{
		// Token: 0x06002E81 RID: 11905 RVA: 0x00127F48 File Offset: 0x00126548
		[Obsolete]
		internal HwndDpiChangedEventArgs(double oldDpiX, double oldDpiY, double newDpiX, double newDpiY, IntPtr lParam) : base(false)
		{
			this.OldDpi = new DpiScale(oldDpiX / 96.0, oldDpiY / 96.0);
			this.NewDpi = new DpiScale(newDpiX / 96.0, newDpiY / 96.0);
			NativeMethods.RECT rect = (NativeMethods.RECT)UnsafeNativeMethods.PtrToStructure(lParam, typeof(NativeMethods.RECT));
			this.SuggestedRect = new Rect((double)rect.left, (double)rect.top, (double)rect.Width, (double)rect.Height);
		}

		// Token: 0x06002E82 RID: 11906 RVA: 0x00127FDF File Offset: 0x001265DF
		internal HwndDpiChangedEventArgs(DpiScale oldDpi, DpiScale newDpi, Rect suggestedRect) : base(false)
		{
			this.OldDpi = oldDpi;
			this.NewDpi = newDpi;
			this.SuggestedRect = suggestedRect;
		}

		// Token: 0x170008D2 RID: 2258
		// (get) Token: 0x06002E83 RID: 11907 RVA: 0x00127FFD File Offset: 0x001265FD
		// (set) Token: 0x06002E84 RID: 11908 RVA: 0x00128005 File Offset: 0x00126605
		public DpiScale OldDpi { get; private set; }

		// Token: 0x170008D3 RID: 2259
		// (get) Token: 0x06002E85 RID: 11909 RVA: 0x0012800E File Offset: 0x0012660E
		// (set) Token: 0x06002E86 RID: 11910 RVA: 0x00128016 File Offset: 0x00126616
		public DpiScale NewDpi { get; private set; }

		// Token: 0x170008D4 RID: 2260
		// (get) Token: 0x06002E87 RID: 11911 RVA: 0x0012801F File Offset: 0x0012661F
		// (set) Token: 0x06002E88 RID: 11912 RVA: 0x00128027 File Offset: 0x00126627
		public Rect SuggestedRect { get; private set; }
	}
}
