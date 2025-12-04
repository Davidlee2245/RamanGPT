using System;
using System.Collections.Generic;

namespace dnSpy.Menus
{
	// Token: 0x0200026C RID: 620
	internal sealed class MenuItemGroupMD
	{
		// Token: 0x06001671 RID: 5745 RVA: 0x00059524 File Offset: 0x00057724
		public MenuItemGroupMD(double order)
		{
			this.Order = order;
			this.Items = new List<MenuItemMD>();
		}

		// Token: 0x0400084F RID: 2127
		public readonly double Order;

		// Token: 0x04000850 RID: 2128
		public readonly List<MenuItemMD> Items;
	}
}
