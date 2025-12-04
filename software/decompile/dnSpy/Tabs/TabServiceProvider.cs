using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.Tabs;

namespace dnSpy.Tabs
{
	// Token: 0x020001DE RID: 478
	[Export(typeof(ITabServiceProvider))]
	internal sealed class TabServiceProvider : ITabServiceProvider
	{
		// Token: 0x0600108C RID: 4236 RVA: 0x00049999 File Offset: 0x00047B99
		[ImportingConstructor]
		private TabServiceProvider(IMenuService menuService, IWpfFocusService wpfFocusService)
		{
			this.menuService = menuService;
			this.wpfFocusService = wpfFocusService;
		}

		// Token: 0x0600108D RID: 4237 RVA: 0x000499AF File Offset: 0x00047BAF
		public ITabService Create()
		{
			return new TabService(this.menuService, this.wpfFocusService);
		}

		// Token: 0x040006EA RID: 1770
		private readonly IMenuService menuService;

		// Token: 0x040006EB RID: 1771
		private readonly IWpfFocusService wpfFocusService;
	}
}
