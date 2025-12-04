using System;
using dnSpy.Contracts.Menus;

namespace dnSpy.Menus
{
	// Token: 0x0200026B RID: 619
	internal sealed class MenuItemMD
	{
		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x0600166E RID: 5742 RVA: 0x000594FB File Offset: 0x000576FB
		public IMenuItem MenuItem
		{
			get
			{
				return this.lazy.Value;
			}
		}

		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x0600166F RID: 5743 RVA: 0x00059508 File Offset: 0x00057708
		public IMenuItemMetadata Metadata
		{
			get
			{
				return this.lazy.Metadata;
			}
		}

		// Token: 0x06001670 RID: 5744 RVA: 0x00059515 File Offset: 0x00057715
		public MenuItemMD(Lazy<IMenuItem, IMenuItemMetadata> lazy)
		{
			this.lazy = lazy;
		}

		// Token: 0x0400084E RID: 2126
		private readonly Lazy<IMenuItem, IMenuItemMetadata> lazy;
	}
}
