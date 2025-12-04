using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.Text.Classification;
using dnSpy.Contracts.Utilities;
using dnSpy.Documents.Tabs.Dialogs;
using dnSpy.Properties;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005DC RID: 1500
	[ExportMenuItem(OwnerGuid = "5904BD1D-1EF3-424F-B531-FE6BCF2FC9D4", Group = "1000000,0BBFA4E5-3C54-41E9-BC74-69ADDC09CECC", Order = 0.0)]
	internal sealed class AllTabsMenuItemCommand : MenuTabGroupCommand, IMenuItemProvider
	{
		// Token: 0x06002E53 RID: 11859 RVA: 0x000BBA12 File Offset: 0x000B9C12
		[ImportingConstructor]
		private AllTabsMenuItemCommand(IDocumentTabService documentTabService, ISaveService saveService, ITabsVMSettings tabsVMSettings, IAppWindow appWindow, IClassificationFormatMapService classificationFormatMapService, ITextElementProvider textElementProvider) : base(documentTabService)
		{
			this.saveService = saveService;
			this.tabsVMSettings = tabsVMSettings;
			this.appWindow = appWindow;
			this.classificationFormatMap = classificationFormatMapService.GetClassificationFormatMap("UIMisc");
			this.textElementProvider = textElementProvider;
		}

		// Token: 0x06002E54 RID: 11860 RVA: 0x000BBA4B File Offset: 0x000B9C4B
		public override void Execute(MenuTabGroupContext context)
		{
		}

		// Token: 0x06002E55 RID: 11861 RVA: 0x000BBA4D File Offset: 0x000B9C4D
		public IEnumerable<CreatedMenuItem> Create(IMenuItemContext context)
		{
			int index = 0;
			foreach (IDocumentTab tab in this.documentTabService.SortedTabs)
			{
				string header = AllTabsMenuItemCommand.GetHeader(index + 1, tab);
				ExportMenuItemAttribute attr = new ExportMenuItemAttribute
				{
					Header = header
				};
				IDocumentTab tabTmp = tab;
				AllTabsMenuItemCommand.MyMenuItem item = new AllTabsMenuItemCommand.MyMenuItem(delegate(IMenuItemContext ctx)
				{
					this.documentTabService.ActiveTab = tabTmp;
				}, index == 0);
				yield return new CreatedMenuItem(attr, item);
				int num = index + 1;
				index = num;
				if (num >= 10)
				{
					break;
				}
			}
			IEnumerator<IDocumentTab> enumerator = null;
			ExportMenuItemAttribute attr2 = new ExportMenuItemAttribute
			{
				Header = dnSpy_Resources.WindowsCommand
			};
			AllTabsMenuItemCommand.MyMenuItem item2 = new AllTabsMenuItemCommand.MyMenuItem(delegate(IMenuItemContext ctx)
			{
				this.ShowTabsDlg();
			}, false);
			yield return new CreatedMenuItem(attr2, item2);
			yield break;
			yield break;
		}

		// Token: 0x06002E56 RID: 11862 RVA: 0x000BBA5D File Offset: 0x000B9C5D
		private static string GetShortMenuItemHeader(string s)
		{
			if (s == null)
			{
				s = string.Empty;
			}
			if (s.Length > 40)
			{
				s = s.Substring(0, 40) + "...";
			}
			return UIUtilities.EscapeMenuItemHeader(s);
		}

		// Token: 0x06002E57 RID: 11863 RVA: 0x000BBA90 File Offset: 0x000B9C90
		private static string GetHeader(int i, IDocumentTab tab)
		{
			string s;
			if (i == 10)
			{
				s = "1_0";
			}
			else if (i > 10)
			{
				s = i.ToString();
			}
			else
			{
				s = string.Format("_{0}", i);
			}
			return s + " " + AllTabsMenuItemCommand.GetShortMenuItemHeader(tab.Content.Title);
		}

		// Token: 0x06002E58 RID: 11864 RVA: 0x000BBAE8 File Offset: 0x000B9CE8
		private void ShowTabsDlg()
		{
			TabsDlg tabsDlg = new TabsDlg();
			TabsVM vm = new TabsVM(this.documentTabService, this.saveService, this.tabsVMSettings, this.classificationFormatMap, this.textElementProvider);
			tabsDlg.DataContext = vm;
			tabsDlg.Owner = this.appWindow.MainWindow;
			tabsDlg.ShowDialog();
			if (vm.LastActivated != null)
			{
				vm.LastActivated.Tab.DocumentTabService.SetFocus(vm.LastActivated.Tab);
			}
		}

		// Token: 0x040011C1 RID: 4545
		private readonly ISaveService saveService;

		// Token: 0x040011C2 RID: 4546
		private readonly ITabsVMSettings tabsVMSettings;

		// Token: 0x040011C3 RID: 4547
		private readonly IAppWindow appWindow;

		// Token: 0x040011C4 RID: 4548
		private readonly IClassificationFormatMap classificationFormatMap;

		// Token: 0x040011C5 RID: 4549
		private readonly ITextElementProvider textElementProvider;

		// Token: 0x02000B8D RID: 2957
		private sealed class MyMenuItem : MenuItemBase
		{
			// Token: 0x060048CF RID: 18639 RVA: 0x0010B5EB File Offset: 0x001097EB
			public MyMenuItem(Action<IMenuItemContext> action, bool isChecked)
			{
				this.action = action;
				this.isChecked = isChecked;
			}

			// Token: 0x060048D0 RID: 18640 RVA: 0x0010B601 File Offset: 0x00109801
			public override void Execute(IMenuItemContext context)
			{
				this.action(context);
			}

			// Token: 0x060048D1 RID: 18641 RVA: 0x0010B60F File Offset: 0x0010980F
			public override bool IsChecked(IMenuItemContext context)
			{
				return this.isChecked;
			}

			// Token: 0x04002180 RID: 8576
			private readonly Action<IMenuItemContext> action;

			// Token: 0x04002181 RID: 8577
			private readonly bool isChecked;
		}
	}
}
