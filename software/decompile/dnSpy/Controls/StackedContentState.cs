using System;
using System.Collections.Generic;
using System.Windows;

namespace dnSpy.Controls
{
	// Token: 0x020006C4 RID: 1732
	internal sealed class StackedContentState
	{
		// Token: 0x17000E41 RID: 3649
		// (get) Token: 0x0600346D RID: 13421 RVA: 0x000D21E8 File Offset: 0x000D03E8
		public List<GridLength> RowsCols { get; }

		// Token: 0x17000E42 RID: 3650
		// (get) Token: 0x0600346E RID: 13422 RVA: 0x000D21F0 File Offset: 0x000D03F0
		// (set) Token: 0x0600346F RID: 13423 RVA: 0x000D21F8 File Offset: 0x000D03F8
		public bool IsHorizontal { get; set; }

		// Token: 0x06003470 RID: 13424 RVA: 0x000D2201 File Offset: 0x000D0401
		public StackedContentState()
		{
			this.RowsCols = new List<GridLength>();
		}
	}
}
