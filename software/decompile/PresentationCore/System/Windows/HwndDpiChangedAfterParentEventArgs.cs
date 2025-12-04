using System;
using System.ComponentModel;

namespace System.Windows
{
	// Token: 0x0200043D RID: 1085
	internal class HwndDpiChangedAfterParentEventArgs : HandledEventArgs
	{
		// Token: 0x06002E89 RID: 11913 RVA: 0x00128030 File Offset: 0x00126630
		internal HwndDpiChangedAfterParentEventArgs(DpiScale oldDpi, DpiScale newDpi, Rect suggestedRect) : base(false)
		{
			this.OldDpi = oldDpi;
			this.NewDpi = newDpi;
			this.SuggestedRect = suggestedRect;
		}

		// Token: 0x06002E8A RID: 11914 RVA: 0x0012804E File Offset: 0x0012664E
		internal HwndDpiChangedAfterParentEventArgs(HwndDpiChangedEventArgs e) : this(e.OldDpi, e.NewDpi, e.SuggestedRect)
		{
		}

		// Token: 0x170008D5 RID: 2261
		// (get) Token: 0x06002E8B RID: 11915 RVA: 0x00128068 File Offset: 0x00126668
		internal DpiScale OldDpi { get; }

		// Token: 0x170008D6 RID: 2262
		// (get) Token: 0x06002E8C RID: 11916 RVA: 0x00128070 File Offset: 0x00126670
		internal DpiScale NewDpi { get; }

		// Token: 0x170008D7 RID: 2263
		// (get) Token: 0x06002E8D RID: 11917 RVA: 0x00128078 File Offset: 0x00126678
		internal Rect SuggestedRect { get; }

		// Token: 0x06002E8E RID: 11918 RVA: 0x00128080 File Offset: 0x00126680
		public static explicit operator HwndDpiChangedEventArgs(HwndDpiChangedAfterParentEventArgs e)
		{
			return new HwndDpiChangedEventArgs(e.OldDpi, e.NewDpi, e.SuggestedRect);
		}
	}
}
