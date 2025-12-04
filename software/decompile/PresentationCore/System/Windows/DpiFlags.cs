using System;

namespace System.Windows
{
	// Token: 0x020000E8 RID: 232
	internal class DpiFlags
	{
		// Token: 0x06000973 RID: 2419 RVA: 0x0009BBA6 File Offset: 0x0009A1A6
		internal DpiFlags(bool dpiScaleFlag1, bool dpiScaleFlag2, int index)
		{
			this.DpiScaleFlag1 = dpiScaleFlag1;
			this.DpiScaleFlag2 = dpiScaleFlag2;
			this.Index = index;
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000974 RID: 2420 RVA: 0x0009BBC3 File Offset: 0x0009A1C3
		// (set) Token: 0x06000975 RID: 2421 RVA: 0x0009BBCB File Offset: 0x0009A1CB
		internal bool DpiScaleFlag1 { get; set; }

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000976 RID: 2422 RVA: 0x0009BBD4 File Offset: 0x0009A1D4
		// (set) Token: 0x06000977 RID: 2423 RVA: 0x0009BBDC File Offset: 0x0009A1DC
		internal bool DpiScaleFlag2 { get; set; }

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000978 RID: 2424 RVA: 0x0009BBE5 File Offset: 0x0009A1E5
		// (set) Token: 0x06000979 RID: 2425 RVA: 0x0009BBED File Offset: 0x0009A1ED
		internal int Index { get; set; }
	}
}
