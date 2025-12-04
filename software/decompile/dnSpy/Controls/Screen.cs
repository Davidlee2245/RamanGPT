using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace dnSpy.Controls
{
	// Token: 0x020006BF RID: 1727
	internal readonly struct Screen
	{
		// Token: 0x17000E34 RID: 3636
		// (get) Token: 0x06003445 RID: 13381 RVA: 0x000D1426 File Offset: 0x000CF626
		public bool IsValid { get; }

		// Token: 0x17000E35 RID: 3637
		// (get) Token: 0x06003446 RID: 13382 RVA: 0x000D142E File Offset: 0x000CF62E
		public bool IsPrimary
		{
			get
			{
				return (this.info.dwFlags & 1U) > 0U;
			}
		}

		// Token: 0x17000E36 RID: 3638
		// (get) Token: 0x06003447 RID: 13383 RVA: 0x000D1440 File Offset: 0x000CF640
		public Rect DisplayRect
		{
			get
			{
				return new Rect((double)this.info.rcMonitor.left, (double)this.info.rcMonitor.top, (double)(this.info.rcMonitor.right - this.info.rcMonitor.left), (double)(this.info.rcMonitor.bottom - this.info.rcMonitor.top));
			}
		}

		// Token: 0x17000E37 RID: 3639
		// (get) Token: 0x06003448 RID: 13384 RVA: 0x000D14B8 File Offset: 0x000CF6B8
		public Rect WorkRect
		{
			get
			{
				return new Rect((double)this.info.rcWork.left, (double)this.info.rcWork.top, (double)(this.info.rcWork.right - this.info.rcWork.left), (double)(this.info.rcWork.bottom - this.info.rcWork.top));
			}
		}

		// Token: 0x17000E38 RID: 3640
		// (get) Token: 0x06003449 RID: 13385 RVA: 0x000D1530 File Offset: 0x000CF730
		public string DeviceName
		{
			get
			{
				return this.info.szDevice ?? string.Empty;
			}
		}

		// Token: 0x0600344A RID: 13386
		[DllImport("user32")]
		private static extern IntPtr MonitorFromWindow(IntPtr hwnd, uint dwFlags);

		// Token: 0x0600344B RID: 13387
		[DllImport("user32", CharSet = CharSet.Auto)]
		private static extern bool GetMonitorInfo(IntPtr hMonitor, ref Screen.MONITORINFOEX lpmi);

		// Token: 0x0600344C RID: 13388 RVA: 0x000D1548 File Offset: 0x000CF748
		public Screen(DependencyObject o)
		{
			WindowInteropHelper helper = Screen.GetHelper(o);
			this.IsValid = 0;
			this.info = default(Screen.MONITORINFOEX);
			if (helper != null)
			{
				IntPtr hMonitor = Screen.MonitorFromWindow(helper.Handle, 2U);
				this.info.cbSize = 104;
				if (!Screen.GetMonitorInfo(hMonitor, ref this.info))
				{
					this.info = default(Screen.MONITORINFOEX);
					return;
				}
				this.IsValid = 1;
			}
		}

		// Token: 0x0600344D RID: 13389 RVA: 0x000D15AC File Offset: 0x000CF7AC
		private static WindowInteropHelper GetHelper(DependencyObject o)
		{
			if (o == null)
			{
				return null;
			}
			Window win = Window.GetWindow(o);
			if (win == null)
			{
				return null;
			}
			WindowInteropHelper helper = new WindowInteropHelper(win);
			if (helper.Handle == IntPtr.Zero)
			{
				helper.EnsureHandle();
			}
			if (helper.Handle == IntPtr.Zero)
			{
				return null;
			}
			return helper;
		}

		// Token: 0x0400144C RID: 5196
		private const int MONITOR_DEFAULTTONULL = 0;

		// Token: 0x0400144D RID: 5197
		private const int MONITOR_DEFAULTTOPRIMARY = 1;

		// Token: 0x0400144E RID: 5198
		private const int MONITOR_DEFAULTTONEAREST = 2;

		// Token: 0x0400144F RID: 5199
		private const uint MONITORINFOF_PRIMARY = 1U;

		// Token: 0x04001450 RID: 5200
		private readonly Screen.MONITORINFOEX info;

		// Token: 0x02000C0B RID: 3083
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		private struct MONITORINFOEX
		{
			// Token: 0x0400230F RID: 8975
			public int cbSize;

			// Token: 0x04002310 RID: 8976
			public Screen.RECT rcMonitor;

			// Token: 0x04002311 RID: 8977
			public Screen.RECT rcWork;

			// Token: 0x04002312 RID: 8978
			public uint dwFlags;

			// Token: 0x04002313 RID: 8979
			private const int CCHDEVICENAME = 32;

			// Token: 0x04002314 RID: 8980
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
			public string szDevice;

			// Token: 0x04002315 RID: 8981
			public const int SIZE = 104;
		}

		// Token: 0x02000C0C RID: 3084
		private struct RECT
		{
			// Token: 0x04002316 RID: 8982
			public int left;

			// Token: 0x04002317 RID: 8983
			public int top;

			// Token: 0x04002318 RID: 8984
			public int right;

			// Token: 0x04002319 RID: 8985
			public int bottom;
		}
	}
}
