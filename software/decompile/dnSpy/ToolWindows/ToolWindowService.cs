using System;
using System.Collections.Generic;
using System.Windows;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.Tabs;
using dnSpy.Contracts.ToolWindows;

namespace dnSpy.ToolWindows
{
	// Token: 0x02000014 RID: 20
	internal sealed class ToolWindowService : IToolWindowService
	{
		// Token: 0x060000EE RID: 238 RVA: 0x00004314 File Offset: 0x00002514
		public ToolWindowService(ITabService tabService)
		{
			this.tabService = tabService;
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00004324 File Offset: 0x00002524
		public IToolWindowGroupService Create(ToolWindowGroupServiceOptions options)
		{
			TabGroupServiceOptions newOptions = this.Convert(options);
			ToolWindowService.InitializeContextMenuHelper ctxMenuHelper = new ToolWindowService.InitializeContextMenuHelper(newOptions.TabGroupGuid);
			if (newOptions.TabGroupGuid != Guid.Empty)
			{
				newOptions.InitializeContextMenu = new Func<IMenuService, ITabGroup, FrameworkElement, IContextMenuProvider>(ctxMenuHelper.InitializeContextMenu);
			}
			ToolWindowGroupService mgr = new ToolWindowGroupService(this.tabService.Create(newOptions));
			ctxMenuHelper.ToolWindowGroupService = mgr;
			return mgr;
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00004384 File Offset: 0x00002584
		private TabGroupServiceOptions Convert(ToolWindowGroupServiceOptions options)
		{
			if (options == null)
			{
				options = new ToolWindowGroupServiceOptions();
			}
			return new TabGroupServiceOptions
			{
				TabControlStyle = (options.TabControlStyle ?? "ToolWindowGroupTabControlStyle"),
				TabItemStyle = (options.TabItemStyle ?? "ToolWindowGroupTabItemStyle"),
				TabGroupGuid = options.ToolWindowGroupGuid
			};
		}

		// Token: 0x0400002D RID: 45
		private readonly ITabService tabService;

		// Token: 0x0200076D RID: 1901
		private sealed class InitializeContextMenuHelper
		{
			// Token: 0x17000FB7 RID: 4023
			// (get) Token: 0x06003965 RID: 14693 RVA: 0x000DE2EA File Offset: 0x000DC4EA
			// (set) Token: 0x06003966 RID: 14694 RVA: 0x000DE2F2 File Offset: 0x000DC4F2
			public ToolWindowGroupService ToolWindowGroupService { get; set; }

			// Token: 0x06003967 RID: 14695 RVA: 0x000DE2FB File Offset: 0x000DC4FB
			public InitializeContextMenuHelper(Guid tabGroupGuid)
			{
				this.tabGroupGuid = tabGroupGuid;
			}

			// Token: 0x06003968 RID: 14696 RVA: 0x000DE30C File Offset: 0x000DC50C
			public IContextMenuProvider InitializeContextMenu(IMenuService menuService, ITabGroup tabGroup, FrameworkElement elem)
			{
				return menuService.InitializeContextMenu(elem, this.tabGroupGuid, new ToolWindowService.InitializeContextMenuHelper.GuidObjectsProvider(this, tabGroup), null, null);
			}

			// Token: 0x040015FA RID: 5626
			private readonly Guid tabGroupGuid;

			// Token: 0x02000C67 RID: 3175
			private sealed class GuidObjectsProvider : IGuidObjectsProvider
			{
				// Token: 0x06004C9B RID: 19611 RVA: 0x0011432A File Offset: 0x0011252A
				public GuidObjectsProvider(ToolWindowService.InitializeContextMenuHelper owner, ITabGroup tabGroup)
				{
					this.owner = owner;
					this.tabGroup = tabGroup;
				}

				// Token: 0x06004C9C RID: 19612 RVA: 0x00114340 File Offset: 0x00112540
				public IEnumerable<GuidObject> GetGuidObjects(GuidObjectsProviderArgs args)
				{
					if (this.owner.ToolWindowGroupService != null)
					{
						IToolWindowGroup twg = this.owner.ToolWindowGroupService.GetToolWindowGroup(this.tabGroup);
						if (twg != null)
						{
							yield return new GuidObject(MenuConstants.GUIDOBJ_TOOLWINDOWGROUP_GUID, twg);
						}
					}
					yield break;
				}

				// Token: 0x040023F0 RID: 9200
				private readonly ToolWindowService.InitializeContextMenuHelper owner;

				// Token: 0x040023F1 RID: 9201
				private readonly ITabGroup tabGroup;
			}
		}
	}
}
