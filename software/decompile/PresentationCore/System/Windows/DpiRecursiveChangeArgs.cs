using System;

namespace System.Windows
{
	// Token: 0x02000441 RID: 1089
	internal class DpiRecursiveChangeArgs
	{
		// Token: 0x06002E9C RID: 11932 RVA: 0x001280D4 File Offset: 0x001266D4
		internal DpiRecursiveChangeArgs(DpiFlags dpiFlags, DpiScale oldDpiScale, DpiScale newDpiScale)
		{
			this.DpiScaleFlag1 = dpiFlags.DpiScaleFlag1;
			this.DpiScaleFlag2 = dpiFlags.DpiScaleFlag2;
			this.Index = dpiFlags.Index;
			this.OldDpiScale = oldDpiScale;
			this.NewDpiScale = newDpiScale;
		}

		// Token: 0x170008DA RID: 2266
		// (get) Token: 0x06002E9D RID: 11933 RVA: 0x0012810E File Offset: 0x0012670E
		// (set) Token: 0x06002E9E RID: 11934 RVA: 0x00128116 File Offset: 0x00126716
		internal bool DpiScaleFlag1 { get; set; }

		// Token: 0x170008DB RID: 2267
		// (get) Token: 0x06002E9F RID: 11935 RVA: 0x0012811F File Offset: 0x0012671F
		// (set) Token: 0x06002EA0 RID: 11936 RVA: 0x00128127 File Offset: 0x00126727
		internal bool DpiScaleFlag2 { get; set; }

		// Token: 0x170008DC RID: 2268
		// (get) Token: 0x06002EA1 RID: 11937 RVA: 0x00128130 File Offset: 0x00126730
		// (set) Token: 0x06002EA2 RID: 11938 RVA: 0x00128138 File Offset: 0x00126738
		internal int Index { get; set; }

		// Token: 0x170008DD RID: 2269
		// (get) Token: 0x06002EA3 RID: 11939 RVA: 0x00128141 File Offset: 0x00126741
		// (set) Token: 0x06002EA4 RID: 11940 RVA: 0x00128149 File Offset: 0x00126749
		internal DpiScale OldDpiScale { get; set; }

		// Token: 0x170008DE RID: 2270
		// (get) Token: 0x06002EA5 RID: 11941 RVA: 0x00128152 File Offset: 0x00126752
		// (set) Token: 0x06002EA6 RID: 11942 RVA: 0x0012815A File Offset: 0x0012675A
		internal DpiScale NewDpiScale { get; set; }
	}
}
