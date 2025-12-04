using System;

namespace System.Windows
{
	// Token: 0x020000E0 RID: 224
	public struct DpiScale
	{
		// Token: 0x06000934 RID: 2356 RVA: 0x0009B2EC File Offset: 0x000998EC
		public DpiScale(double dpiScaleX, double dpiScaleY)
		{
			this._dpiScaleX = dpiScaleX;
			this._dpiScaleY = dpiScaleY;
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000935 RID: 2357 RVA: 0x0009B2FC File Offset: 0x000998FC
		public double DpiScaleX
		{
			get
			{
				return this._dpiScaleX;
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000936 RID: 2358 RVA: 0x0009B304 File Offset: 0x00099904
		public double DpiScaleY
		{
			get
			{
				return this._dpiScaleY;
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000937 RID: 2359 RVA: 0x0009B304 File Offset: 0x00099904
		public double PixelsPerDip
		{
			get
			{
				return this._dpiScaleY;
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000938 RID: 2360 RVA: 0x0009B30C File Offset: 0x0009990C
		public double PixelsPerInchX
		{
			get
			{
				return 96.0 * this._dpiScaleX;
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000939 RID: 2361 RVA: 0x0009B31E File Offset: 0x0009991E
		public double PixelsPerInchY
		{
			get
			{
				return 96.0 * this._dpiScaleY;
			}
		}

		// Token: 0x04000685 RID: 1669
		private readonly double _dpiScaleX;

		// Token: 0x04000686 RID: 1670
		private readonly double _dpiScaleY;
	}
}
