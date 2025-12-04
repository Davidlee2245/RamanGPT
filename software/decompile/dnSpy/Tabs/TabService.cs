using System;
using System.Collections.Generic;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.Tabs;

namespace dnSpy.Tabs
{
	// Token: 0x020001DD RID: 477
	internal sealed class TabService : ITabService
	{
		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06001085 RID: 4229 RVA: 0x00049878 File Offset: 0x00047A78
		public IEnumerable<ITabGroupService> TabGroupServices
		{
			get
			{
				return this.tabGroupServices;
			}
		}

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06001086 RID: 4230 RVA: 0x00049880 File Offset: 0x00047A80
		public ITabGroupService ActiveTabGroupService
		{
			get
			{
				if (this.selectedIndex >= 0)
				{
					return this.tabGroupServices[this.selectedIndex];
				}
				return null;
			}
		}

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06001087 RID: 4231 RVA: 0x0004989E File Offset: 0x00047A9E
		public int SelectedIndex
		{
			get
			{
				return this.selectedIndex;
			}
		}

		// Token: 0x06001088 RID: 4232 RVA: 0x000498A6 File Offset: 0x00047AA6
		public TabService(IMenuService menuService, IWpfFocusService wpfFocusService)
		{
			this.menuService = menuService;
			this.wpfFocusService = wpfFocusService;
			this.tabGroupServices = new List<TabGroupService>();
			this.selectedIndex = -1;
		}

		// Token: 0x06001089 RID: 4233 RVA: 0x000498D0 File Offset: 0x00047AD0
		public ITabGroupService Create(TabGroupServiceOptions options)
		{
			TabGroupService mgr = new TabGroupService(this, this.menuService, this.wpfFocusService, options);
			this.tabGroupServices.Add(mgr);
			if (this.selectedIndex < 0)
			{
				this.selectedIndex = 0;
			}
			return mgr;
		}

		// Token: 0x0600108A RID: 4234 RVA: 0x00049910 File Offset: 0x00047B10
		public void Remove(ITabGroupService mgr)
		{
			if (mgr == null)
			{
				throw new ArgumentNullException("mgr");
			}
			int index = this.tabGroupServices.IndexOf((TabGroupService)mgr);
			if (index >= 0)
			{
				this.tabGroupServices.RemoveAt(index);
				if (this.selectedIndex >= this.tabGroupServices.Count)
				{
					this.selectedIndex = this.tabGroupServices.Count - 1;
				}
			}
		}

		// Token: 0x0600108B RID: 4235 RVA: 0x00049974 File Offset: 0x00047B74
		internal void SetActive(TabGroupService tabGroupService)
		{
			int index = this.tabGroupServices.IndexOf(tabGroupService);
			if (index >= 0)
			{
				this.selectedIndex = index;
			}
		}

		// Token: 0x040006E6 RID: 1766
		private readonly List<TabGroupService> tabGroupServices;

		// Token: 0x040006E7 RID: 1767
		private int selectedIndex;

		// Token: 0x040006E8 RID: 1768
		private readonly IMenuService menuService;

		// Token: 0x040006E9 RID: 1769
		private readonly IWpfFocusService wpfFocusService;
	}
}
