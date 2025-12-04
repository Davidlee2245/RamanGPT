using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Resources;
using dnSpy.Images;

namespace dnSpy.Menus
{
	// Token: 0x0200026F RID: 623
	[Export]
	[Export(typeof(IMenuService))]
	internal sealed class MenuService : IMenuService
	{
		// Token: 0x06001677 RID: 5751 RVA: 0x00059585 File Offset: 0x00057785
		[ImportingConstructor]
		private MenuService([ImportMany] IEnumerable<Lazy<IMenu, IMenuMetadata>> mefMenus, [ImportMany] IEnumerable<Lazy<IMenuItem, IMenuItemMetadata>> mefMenuItems)
		{
			this.guidToGroups = null;
			this.mefMenus = mefMenus;
			this.mefMenuItems = mefMenuItems;
		}

		// Token: 0x06001678 RID: 5752 RVA: 0x000595AE File Offset: 0x000577AE
		public IContextMenuProvider InitializeContextMenu(FrameworkElement elem, Guid guid, IGuidObjectsProvider provider, IContextMenuInitializer initCtxMenu, Guid? ctxMenuGuid)
		{
			return new ContextMenuProvider(this, elem, guid, provider, initCtxMenu, ctxMenuGuid);
		}

		// Token: 0x06001679 RID: 5753 RVA: 0x000595C0 File Offset: 0x000577C0
		public IContextMenuProvider InitializeContextMenu(FrameworkElement elem, string guid, IGuidObjectsProvider provider, IContextMenuInitializer initCtxMenu, string ctxMenuGuid)
		{
			return this.InitializeContextMenu(elem, new Guid(guid), provider, initCtxMenu, (ctxMenuGuid == null) ? null : new Guid?(new Guid(ctxMenuGuid)));
		}

		// Token: 0x0600167A RID: 5754 RVA: 0x000595F8 File Offset: 0x000577F8
		private void InitializeMenuItemObjects()
		{
			if (this.guidToGroups != null)
			{
				return;
			}
			this.InitializeMenus();
			this.InitializeMenuItems();
		}

		// Token: 0x0600167B RID: 5755 RVA: 0x00059610 File Offset: 0x00057810
		private void InitializeMenus()
		{
			this.guidToMenu = new Dictionary<Guid, List<MenuMD>>();
			foreach (Lazy<IMenu, IMenuMetadata> item in this.mefMenus)
			{
				Guid ownerGuid;
				Guid guid;
				if (Guid.TryParse(item.Metadata.OwnerGuid ?? "3D87660F-DA21-48B9-9022-C76F0E588E1F", out ownerGuid) && Guid.TryParse(item.Metadata.Guid, out guid) && !string.IsNullOrEmpty(item.Metadata.Header))
				{
					List<MenuMD> list;
					if (!this.guidToMenu.TryGetValue(ownerGuid, out list))
					{
						this.guidToMenu.Add(ownerGuid, list = new List<MenuMD>());
					}
					list.Add(new MenuMD(item));
				}
			}
			foreach (List<MenuMD> list2 in this.guidToMenu.Values)
			{
				HashSet<Guid> hash = new HashSet<Guid>();
				List<MenuMD> origList = new List<MenuMD>(list2);
				list2.Clear();
				foreach (MenuMD menu in origList)
				{
					Guid guid2 = new Guid(menu.Metadata.Guid);
					if (!hash.Contains(guid2))
					{
						hash.Add(guid2);
						list2.Add(menu);
					}
				}
				list2.Sort((MenuMD a, MenuMD b) => a.Metadata.Order.CompareTo(b.Metadata.Order));
			}
		}

		// Token: 0x0600167C RID: 5756 RVA: 0x000597CC File Offset: 0x000579CC
		private void InitializeMenuItems()
		{
			Dictionary<Guid, Dictionary<string, MenuItemGroupMD>> dict = new Dictionary<Guid, Dictionary<string, MenuItemGroupMD>>();
			foreach (Lazy<IMenuItem, IMenuItemMetadata> item in this.mefMenuItems)
			{
				Guid ownerGuid;
				if (Guid.TryParse(item.Metadata.OwnerGuid ?? "CB53CCAF-9EE3-411E-A03A-561E7D8470EC", out ownerGuid))
				{
					string guidString = item.Metadata.Guid;
					Guid guid;
					double groupOrder;
					string groupName;
					if ((guidString == null || Guid.TryParse(guidString, out guid)) && !string.IsNullOrEmpty(item.Metadata.Group) && MenuService.ParseGroup(item.Metadata.Group, out groupOrder, out groupName))
					{
						Dictionary<string, MenuItemGroupMD> groupDict;
						if (!dict.TryGetValue(ownerGuid, out groupDict))
						{
							dict.Add(ownerGuid, groupDict = new Dictionary<string, MenuItemGroupMD>());
						}
						MenuItemGroupMD mdGroup;
						if (!groupDict.TryGetValue(groupName, out mdGroup))
						{
							groupDict.Add(groupName, mdGroup = new MenuItemGroupMD(groupOrder));
						}
						mdGroup.Items.Add(new MenuItemMD(item));
					}
				}
			}
			this.guidToGroups = new Dictionary<Guid, List<MenuItemGroupMD>>();
			foreach (KeyValuePair<Guid, Dictionary<string, MenuItemGroupMD>> kv in dict)
			{
				List<MenuItemGroupMD> groups = new List<MenuItemGroupMD>(from a in kv.Value
				select a.Value into a
				orderby a.Order
				select a);
				foreach (MenuItemGroupMD menuItemGroupMD in groups)
				{
					menuItemGroupMD.Items.Sort((MenuItemMD a, MenuItemMD b) => a.Metadata.Order.CompareTo(b.Metadata.Order));
				}
				this.guidToGroups.Add(kv.Key, groups);
			}
		}

		// Token: 0x0600167D RID: 5757 RVA: 0x000599E4 File Offset: 0x00057BE4
		internal static bool ParseGroup(string s, out double order, out string name)
		{
			order = 0.0;
			name = string.Empty;
			int index = s.IndexOf(',');
			if (index < 0)
			{
				return false;
			}
			if (!double.TryParse(s.Substring(0, index), out order))
			{
				return false;
			}
			name = s.Substring(index + 1).Trim();
			return name != string.Empty;
		}

		// Token: 0x0600167E RID: 5758 RVA: 0x00059A40 File Offset: 0x00057C40
		internal bool? ShowContextMenu(object evArgs, FrameworkElement ctxMenuElem, Guid topLevelMenuGuid, Guid ownerMenuGuid, GuidObject creatorObject, IGuidObjectsProvider provider, IContextMenuInitializer initCtxMenu, bool openedFromKeyboard)
		{
			this.InitializeMenuItemObjects();
			if (this.prevEventArgs.Target == evArgs)
			{
				return null;
			}
			MenuItemContext ctx = new MenuItemContext(topLevelMenuGuid, openedFromKeyboard, creatorObject, (provider != null) ? provider.GetGuidObjects(new GuidObjectsProviderArgs(creatorObject, openedFromKeyboard)) : null);
			List<MenuItemGroupMD> groups;
			if (!this.guidToGroups.TryGetValue(ownerMenuGuid, out groups))
			{
				return new bool?(false);
			}
			ContextMenu menu = new ContextMenu();
			MenuService.BindBackgroundBrush(menu, true);
			double defaultZoom = 1.0;
			DsImage.SetZoom(menu, defaultZoom);
			MetroWindow metroWindow = Window.GetWindow(ctxMenuElem) as MetroWindow;
			if (metroWindow != null)
			{
				metroWindow.SetScaleTransform(menu, defaultZoom);
			}
			List<object> allItems = this.CreateMenuItems(ctx, groups, null, null, true);
			if (allItems.Count == 0)
			{
				return new bool?(false);
			}
			foreach (object i in allItems)
			{
				menu.Items.Add(i);
			}
			menu.Closed += delegate(object s, RoutedEventArgs e)
			{
				ctx.Dispose();
				ctxMenuElem.ContextMenu = new ContextMenu();
			};
			if (initCtxMenu != null)
			{
				initCtxMenu.Initialize(ctx, menu);
			}
			ctxMenuElem.ContextMenu = menu;
			this.prevEventArgs.Target = evArgs;
			return new bool?(true);
		}

		// Token: 0x0600167F RID: 5759 RVA: 0x00059BA4 File Offset: 0x00057DA4
		private static void BindBackgroundBrush(Control elem, bool isCtxMenu)
		{
			elem.SetResourceReference(DsImage.BackgroundBrushProperty, isCtxMenu ? "ContextMenuRectangleFill" : "ToolBarIconVerticalBackground");
		}

		// Token: 0x06001680 RID: 5760 RVA: 0x00059BC0 File Offset: 0x00057DC0
		private List<object> CreateMenuItems(MenuItemContext ctx, List<MenuItemGroupMD> groups, IInputElement commandTarget, MenuItem firstMenuItem, bool isCtxMenu)
		{
			List<object> allItems = new List<object>();
			List<MenuItemMD> items = new List<MenuItemMD>();
			bool needSeparator = false;
			foreach (MenuItemGroupMD menuItemGroupMD in groups)
			{
				items.Clear();
				foreach (MenuItemMD item in menuItemGroupMD.Items)
				{
					if (item.MenuItem.IsVisible(ctx))
					{
						items.Add(item);
					}
				}
				if (items.Count != 0)
				{
					if (needSeparator)
					{
						allItems.Add(new Separator());
					}
					needSeparator = true;
					foreach (MenuItemMD item2 in items)
					{
						IMenuItemProvider itemProvider = item2.MenuItem as IMenuItemProvider;
						if (itemProvider != null)
						{
							using (IEnumerator<CreatedMenuItem> enumerator3 = itemProvider.Create(ctx).GetEnumerator())
							{
								while (enumerator3.MoveNext())
								{
									CreatedMenuItem createdItem = enumerator3.Current;
									MenuItem menuItem = this.Create(createdItem.MenuItem, createdItem.Metadata, ctx, commandTarget, firstMenuItem, isCtxMenu);
									firstMenuItem = null;
									allItems.Add(menuItem);
								}
								continue;
							}
						}
						MenuItem menuItem2 = this.Create(item2.MenuItem, item2.Metadata, ctx, commandTarget, firstMenuItem, isCtxMenu);
						firstMenuItem = null;
						allItems.Add(menuItem2);
					}
				}
			}
			return allItems;
		}

		// Token: 0x06001681 RID: 5761 RVA: 0x00059D9C File Offset: 0x00057F9C
		private MenuItem Create(IMenuItem item, IMenuItemMetadata metadata, MenuItemContext ctx, IInputElement commandTarget, MenuItem menuItem, bool isCtxMenu)
		{
			MenuService.<>c__DisplayClass15_0 CS$<>8__locals1 = new MenuService.<>c__DisplayClass15_0();
			CS$<>8__locals1.menuItem = menuItem;
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ctx = ctx;
			CS$<>8__locals1.commandTarget = commandTarget;
			CS$<>8__locals1.isCtxMenu = isCtxMenu;
			CS$<>8__locals1.item = item;
			if (CS$<>8__locals1.menuItem == null)
			{
				CS$<>8__locals1.menuItem = new MenuItem();
			}
			CS$<>8__locals1.menuItem.CommandTarget = CS$<>8__locals1.commandTarget;
			string header = ResourceHelper.GetStringOrNull(CS$<>8__locals1.item, metadata.Header);
			string inputGestureText = ResourceHelper.GetStringOrNull(CS$<>8__locals1.item, metadata.InputGestureText);
			CS$<>8__locals1.iconImgRef = ImageReferenceHelper.GetImageReference(CS$<>8__locals1.item, metadata.Icon);
			header = (CS$<>8__locals1.item.GetHeader(CS$<>8__locals1.ctx) ?? header);
			inputGestureText = (CS$<>8__locals1.item.GetInputGestureText(CS$<>8__locals1.ctx) ?? inputGestureText);
			MenuService.<>c__DisplayClass15_0 CS$<>8__locals2 = CS$<>8__locals1;
			ImageReference? icon = CS$<>8__locals1.item.GetIcon(CS$<>8__locals1.ctx);
			CS$<>8__locals2.iconImgRef = ((icon != null) ? icon : CS$<>8__locals1.iconImgRef);
			CS$<>8__locals1.menuItem.IsChecked = CS$<>8__locals1.item.IsChecked(CS$<>8__locals1.ctx);
			CS$<>8__locals1.menuItem.Header = header;
			CS$<>8__locals1.menuItem.InputGestureText = inputGestureText;
			ICommandHolder cmdHolder = CS$<>8__locals1.item as ICommandHolder;
			CS$<>8__locals1.lastIsEnabledCallValue = false;
			if (CS$<>8__locals1.iconImgRef != null)
			{
				if (cmdHolder == null)
				{
					CS$<>8__locals1.lastIsEnabledCallValue = CS$<>8__locals1.item.IsEnabled(CS$<>8__locals1.ctx);
				}
				else
				{
					RoutedCommand routedCommand = cmdHolder.Command as RoutedCommand;
					CS$<>8__locals1.lastIsEnabledCallValue = (CS$<>8__locals1.commandTarget == null || routedCommand == null || routedCommand.CanExecute(CS$<>8__locals1.ctx, CS$<>8__locals1.commandTarget));
				}
				MenuService.Add16x16Image(CS$<>8__locals1.menuItem, CS$<>8__locals1.iconImgRef.Value, new bool?(CS$<>8__locals1.lastIsEnabledCallValue));
			}
			if (metadata.Guid != null)
			{
				Guid itemGuid = Guid.Parse(metadata.Guid);
				if (this.guidToGroups.ContainsKey(itemGuid))
				{
					CS$<>8__locals1.menuItem.Items.Add(new MenuItem());
					CS$<>8__locals1.menuItem.SubmenuOpened += delegate(object s, RoutedEventArgs e)
					{
						if (e.Source == CS$<>8__locals1.menuItem)
						{
							CS$<>8__locals1.<>4__this.InitializeSubMenu(CS$<>8__locals1.menuItem, CS$<>8__locals1.ctx, itemGuid, CS$<>8__locals1.commandTarget, CS$<>8__locals1.isCtxMenu);
						}
					};
					CS$<>8__locals1.menuItem.SubmenuClosed += delegate(object s, RoutedEventArgs e)
					{
						if (e.Source == CS$<>8__locals1.menuItem)
						{
							CS$<>8__locals1.menuItem.Items.Clear();
							CS$<>8__locals1.menuItem.Items.Add(new MenuItem());
						}
					};
				}
			}
			CS$<>8__locals1.ctx.OnDisposed += delegate(object _, EventArgs __)
			{
				CS$<>8__locals1.menuItem = null;
				CS$<>8__locals1.ctx = null;
				CS$<>8__locals1.commandTarget = null;
				CS$<>8__locals1.item = null;
				CS$<>8__locals1.iconImgRef = null;
			};
			MenuItem menuItem2 = CS$<>8__locals1.menuItem;
			ICommand command2;
			if (cmdHolder == null)
			{
				ICommand command = new RelayCommand(delegate(object a)
				{
					MenuItemContext ctx2 = CS$<>8__locals1.ctx;
					if (ctx2 != null && !ctx2.IsDisposed)
					{
						CS$<>8__locals1.item.Execute(CS$<>8__locals1.ctx);
						MenuItemContext ctx3 = CS$<>8__locals1.ctx;
						if (ctx3 == null)
						{
							return;
						}
						ctx3.Dispose();
					}
				}, delegate(object a)
				{
					MenuItemContext ctx2 = CS$<>8__locals1.ctx;
					if (ctx2 == null || ctx2.IsDisposed)
					{
						return false;
					}
					bool b = CS$<>8__locals1.item.IsEnabled(CS$<>8__locals1.ctx);
					if (CS$<>8__locals1.lastIsEnabledCallValue != b && CS$<>8__locals1.iconImgRef != null)
					{
						MenuService.Add16x16Image(CS$<>8__locals1.menuItem, CS$<>8__locals1.iconImgRef.Value, new bool?(CS$<>8__locals1.lastIsEnabledCallValue = b));
					}
					return b;
				});
				command2 = command;
			}
			else
			{
				command2 = cmdHolder.Command;
			}
			menuItem2.Command = command2;
			return CS$<>8__locals1.menuItem;
		}

		// Token: 0x06001682 RID: 5762 RVA: 0x0005A04C File Offset: 0x0005824C
		private static void Add16x16Image(MenuItem menuItem, ImageReference imageReference, bool? enable = null)
		{
			DsImage image = new DsImage
			{
				ImageReference = imageReference
			};
			menuItem.Icon = image;
			bool? flag = enable;
			bool flag2 = false;
			if (flag.GetValueOrDefault() == flag2 & flag != null)
			{
				image.Opacity = 0.3;
			}
		}

		// Token: 0x06001683 RID: 5763 RVA: 0x0005A094 File Offset: 0x00058294
		private void Reinitialize(MenuItem menuItem)
		{
			if (menuItem.Items.Count == 1)
			{
				MenuItem first = menuItem.Items[0] as MenuItem;
				if (first != null && first.Header == null)
				{
					return;
				}
			}
			menuItem.Items.Clear();
			menuItem.Items.Add(new MenuItem());
		}

		// Token: 0x06001684 RID: 5764 RVA: 0x0005A0E8 File Offset: 0x000582E8
		private void InitializeSubMenu(MenuItem menuItem, MenuItemContext ctx, Guid ownerMenuGuid, IInputElement commandTarget, bool isCtxMenu)
		{
			this.Reinitialize(menuItem);
			List<MenuItemGroupMD> groups;
			if (this.guidToGroups.TryGetValue(ownerMenuGuid, out groups))
			{
				MenuService.BindBackgroundBrush(menuItem, isCtxMenu);
				MenuItem firstMenuItem = (menuItem.Items.Count == 1) ? (menuItem.Items[0] as MenuItem) : null;
				foreach (object i in this.CreateMenuItems(ctx, groups, commandTarget, firstMenuItem, isCtxMenu))
				{
					if (firstMenuItem != i)
					{
						menuItem.Items.Add(i);
					}
				}
			}
		}

		// Token: 0x06001685 RID: 5765 RVA: 0x0005A190 File Offset: 0x00058390
		private MenuItemContext InitializeMainSubMenu(MenuItem menuItem, MenuMD md, IInputElement commandTarget)
		{
			this.Reinitialize(menuItem);
			Guid guid = new Guid(md.Metadata.Guid);
			List<MenuItemGroupMD> groups;
			if (this.guidToGroups.TryGetValue(guid, out groups))
			{
				MenuService.BindBackgroundBrush(menuItem, false);
				MenuItemContext ctx = new MenuItemContext(guid, true, new GuidObject(guid, null), null);
				MenuItem firstMenuItem = (menuItem.Items.Count == 1) ? (menuItem.Items[0] as MenuItem) : null;
				foreach (object i in this.CreateMenuItems(ctx, groups, commandTarget, firstMenuItem, false))
				{
					if (firstMenuItem != i)
					{
						menuItem.Items.Add(i);
					}
				}
				return ctx;
			}
			return null;
		}

		// Token: 0x06001686 RID: 5766 RVA: 0x0005A260 File Offset: 0x00058460
		public Menu CreateMenu(Guid menuGuid, IInputElement commandTarget)
		{
			this.InitializeMenuItemObjects();
			Menu menu = new Menu();
			List<MenuMD> list;
			if (!this.guidToMenu.TryGetValue(menuGuid, out list))
			{
				return menu;
			}
			foreach (MenuMD md in list)
			{
				Guid guid = new Guid(md.Metadata.Guid);
				List<MenuItemGroupMD> itemGroups;
				if (this.guidToGroups.TryGetValue(guid, out itemGroups))
				{
					MenuItem topMenuItem = new MenuItem
					{
						Header = ResourceHelper.GetStringOrNull(md.Menu, md.Metadata.Header)
					};
					topMenuItem.Items.Add(new MenuItem());
					MenuMD mdTmp = md;
					MenuItemContext ctxTmp = null;
					topMenuItem.SubmenuOpened += delegate(object s, RoutedEventArgs e)
					{
						if (e.Source == topMenuItem)
						{
							MenuItemContext ctxTmp = ctxTmp;
							if (ctxTmp != null)
							{
								ctxTmp.Dispose();
							}
							ctxTmp = this.InitializeMainSubMenu(topMenuItem, mdTmp, commandTarget);
						}
					};
					topMenuItem.SubmenuClosed += delegate(object s, RoutedEventArgs e)
					{
						if (e.Source == topMenuItem)
						{
							MenuItemContext ctxTmp = ctxTmp;
							if (ctxTmp != null)
							{
								ctxTmp.Dispose();
							}
							ctxTmp = null;
							topMenuItem.Items.Clear();
							topMenuItem.Items.Add(new MenuItem());
						}
					};
					menu.Items.Add(topMenuItem);
				}
			}
			return menu;
		}

		// Token: 0x04000853 RID: 2131
		private readonly IEnumerable<Lazy<IMenu, IMenuMetadata>> mefMenus;

		// Token: 0x04000854 RID: 2132
		private Dictionary<Guid, List<MenuMD>> guidToMenu;

		// Token: 0x04000855 RID: 2133
		private readonly IEnumerable<Lazy<IMenuItem, IMenuItemMetadata>> mefMenuItems;

		// Token: 0x04000856 RID: 2134
		private Dictionary<Guid, List<MenuItemGroupMD>> guidToGroups;

		// Token: 0x04000857 RID: 2135
		private WeakReference prevEventArgs = new WeakReference(null);
	}
}
