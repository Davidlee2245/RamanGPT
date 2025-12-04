using System;
using System.Collections.Generic;

namespace dnSpy.ToolBars
{
	// Token: 0x0200001B RID: 27
	internal sealed class ToolBarItemGroupMD
	{
		// Token: 0x06000105 RID: 261 RVA: 0x000044F5 File Offset: 0x000026F5
		public ToolBarItemGroupMD(double order)
		{
			this.Order = order;
			this.Items = new List<ToolBarItemMD>();
		}

		// Token: 0x04000037 RID: 55
		public readonly double Order;

		// Token: 0x04000038 RID: 56
		public readonly List<ToolBarItemMD> Items;
	}
}
