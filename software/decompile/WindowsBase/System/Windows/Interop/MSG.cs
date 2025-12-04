using System;
using MS.Internal.WindowsBase;

namespace System.Windows.Interop
{
	// Token: 0x02000171 RID: 369
	[Serializable]
	public struct MSG
	{
		// Token: 0x06000E36 RID: 3638 RVA: 0x00053CD7 File Offset: 0x000522D7
		[FriendAccessAllowed]
		internal MSG(IntPtr hwnd, int message, IntPtr wParam, IntPtr lParam, int time, int pt_x, int pt_y)
		{
			this._hwnd = hwnd;
			this._message = message;
			this._wParam = wParam;
			this._lParam = lParam;
			this._time = time;
			this._pt_x = pt_x;
			this._pt_y = pt_y;
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06000E37 RID: 3639 RVA: 0x00053D0E File Offset: 0x0005230E
		// (set) Token: 0x06000E38 RID: 3640 RVA: 0x00053D16 File Offset: 0x00052316
		public IntPtr hwnd
		{
			get
			{
				return this._hwnd;
			}
			set
			{
				this._hwnd = value;
			}
		}

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06000E39 RID: 3641 RVA: 0x00053D1F File Offset: 0x0005231F
		// (set) Token: 0x06000E3A RID: 3642 RVA: 0x00053D27 File Offset: 0x00052327
		public int message
		{
			get
			{
				return this._message;
			}
			set
			{
				this._message = value;
			}
		}

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06000E3B RID: 3643 RVA: 0x00053D30 File Offset: 0x00052330
		// (set) Token: 0x06000E3C RID: 3644 RVA: 0x00053D38 File Offset: 0x00052338
		public IntPtr wParam
		{
			get
			{
				return this._wParam;
			}
			set
			{
				this._wParam = value;
			}
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06000E3D RID: 3645 RVA: 0x00053D41 File Offset: 0x00052341
		// (set) Token: 0x06000E3E RID: 3646 RVA: 0x00053D49 File Offset: 0x00052349
		public IntPtr lParam
		{
			get
			{
				return this._lParam;
			}
			set
			{
				this._lParam = value;
			}
		}

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06000E3F RID: 3647 RVA: 0x00053D52 File Offset: 0x00052352
		// (set) Token: 0x06000E40 RID: 3648 RVA: 0x00053D5A File Offset: 0x0005235A
		public int time
		{
			get
			{
				return this._time;
			}
			set
			{
				this._time = value;
			}
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x06000E41 RID: 3649 RVA: 0x00053D63 File Offset: 0x00052363
		// (set) Token: 0x06000E42 RID: 3650 RVA: 0x00053D6B File Offset: 0x0005236B
		public int pt_x
		{
			get
			{
				return this._pt_x;
			}
			set
			{
				this._pt_x = value;
			}
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06000E43 RID: 3651 RVA: 0x00053D74 File Offset: 0x00052374
		// (set) Token: 0x06000E44 RID: 3652 RVA: 0x00053D7C File Offset: 0x0005237C
		public int pt_y
		{
			get
			{
				return this._pt_y;
			}
			set
			{
				this._pt_y = value;
			}
		}

		// Token: 0x0400121A RID: 4634
		private IntPtr _hwnd;

		// Token: 0x0400121B RID: 4635
		private int _message;

		// Token: 0x0400121C RID: 4636
		private IntPtr _wParam;

		// Token: 0x0400121D RID: 4637
		private IntPtr _lParam;

		// Token: 0x0400121E RID: 4638
		private int _time;

		// Token: 0x0400121F RID: 4639
		private int _pt_x;

		// Token: 0x04001220 RID: 4640
		private int _pt_y;
	}
}
