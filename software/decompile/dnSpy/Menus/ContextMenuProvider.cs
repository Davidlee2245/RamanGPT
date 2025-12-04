using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.Utilities;

namespace dnSpy.Menus
{
	// Token: 0x02000269 RID: 617
	internal sealed class ContextMenuProvider : IContextMenuProvider
	{
		// Token: 0x0600165D RID: 5725 RVA: 0x000590E8 File Offset: 0x000572E8
		public ContextMenuProvider(MenuService menuService, FrameworkElement elem, Guid guid, IGuidObjectsProvider provider, IContextMenuInitializer initCtxMenu, Guid? ctxMenuGuid)
		{
			this.menuService = menuService;
			this.element = elem;
			this.guid = guid;
			this.provider = provider;
			this.initCtxMenu = initCtxMenu;
			this.ctxMenuGuid = (ctxMenuGuid ?? new Guid("CB53CCAF-9EE3-411E-A03A-561E7D8470EC"));
			elem.ContextMenu = new ContextMenu();
			elem.ContextMenuOpening += this.FrameworkElement_ContextMenuOpening;
		}

		// Token: 0x0600165E RID: 5726 RVA: 0x00059164 File Offset: 0x00057364
		private bool IsIgnored(object sender, ContextMenuEventArgs e)
		{
			if (!(this.element is ListBox))
			{
				return false;
			}
			for (DependencyObject o = e.OriginalSource as DependencyObject; o != null; o = UIUtilities.GetParent(o))
			{
				if (o == this.element)
				{
					return false;
				}
				if (o is ScrollBar)
				{
					return true;
				}
			}
			e.Handled = true;
			return true;
		}

		// Token: 0x0600165F RID: 5727 RVA: 0x000591B8 File Offset: 0x000573B8
		private void FrameworkElement_ContextMenuOpening(object sender, ContextMenuEventArgs e)
		{
			if (this.IsIgnored(sender, e))
			{
				return;
			}
			bool? b = this.menuService.ShowContextMenu(e, this.element, this.ctxMenuGuid, this.ctxMenuGuid, new GuidObject(this.guid, this.element), this.provider, this.initCtxMenu, e.CursorLeft == -1.0 && e.CursorTop == -1.0);
			if (b == null)
			{
				return;
			}
			if (!b.Value)
			{
				e.Handled = true;
			}
		}

		// Token: 0x06001660 RID: 5728 RVA: 0x0005924C File Offset: 0x0005744C
		public void Show(FrameworkElement elem)
		{
			bool? flag = this.menuService.ShowContextMenu(0, elem, this.ctxMenuGuid, this.ctxMenuGuid, new GuidObject(this.guid, this.element), this.provider, this.initCtxMenu, false);
			bool flag2 = true;
			if (flag.GetValueOrDefault() == flag2 & flag != null)
			{
				elem.ContextMenu.Placement = PlacementMode.Bottom;
				elem.ContextMenu.PlacementTarget = elem;
				elem.ContextMenu.IsOpen = true;
			}
		}

		// Token: 0x04000841 RID: 2113
		private readonly MenuService menuService;

		// Token: 0x04000842 RID: 2114
		private readonly FrameworkElement element;

		// Token: 0x04000843 RID: 2115
		private readonly Guid guid;

		// Token: 0x04000844 RID: 2116
		private readonly IGuidObjectsProvider provider;

		// Token: 0x04000845 RID: 2117
		private readonly IContextMenuInitializer initCtxMenu;

		// Token: 0x04000846 RID: 2118
		private readonly Guid ctxMenuGuid;
	}
}
