using System;
using System.ComponentModel.Composition;
using System.Windows.Input;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Extension;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005B4 RID: 1460
	[ExportAutoLoaded]
	internal sealed class InstallTabCommands : IAutoLoaded
	{
		// Token: 0x06002DC8 RID: 11720 RVA: 0x000BB050 File Offset: 0x000B9250
		[ImportingConstructor]
		private InstallTabCommands(IAppWindow appWindow, IDocumentTabService documentTabService)
		{
			this.documentTabService = documentTabService;
			IWpfCommands mainWindowCommands = appWindow.MainWindowCommands;
			mainWindowCommands.Add(new RoutedCommand("OpenNewTab", typeof(InstallTabCommands)), delegate(object s, ExecutedRoutedEventArgs e)
			{
				this.OpenNewTab();
			}, delegate(object s, CanExecuteRoutedEventArgs e)
			{
				e.CanExecute = this.CanOpenNewTab;
			}, ModifierKeys.Control, Key.T, ModifierKeys.None, Key.None, ModifierKeys.None, Key.None);
			mainWindowCommands.Add(new RoutedCommand("CloseActiveTab", typeof(InstallTabCommands)), delegate(object s, ExecutedRoutedEventArgs e)
			{
				this.CloseActiveTab();
			}, delegate(object s, CanExecuteRoutedEventArgs e)
			{
				e.CanExecute = this.CanCloseActiveTab;
			}, ModifierKeys.Control, Key.F4, ModifierKeys.None, Key.None, ModifierKeys.None, Key.None);
			mainWindowCommands.Add(new RoutedCommand("SelectNextTab", typeof(InstallTabCommands)), delegate(object s, ExecutedRoutedEventArgs e)
			{
				this.SelectNextTab();
			}, delegate(object s, CanExecuteRoutedEventArgs e)
			{
				e.CanExecute = this.CanSelectNextTab;
			}, ModifierKeys.Control, Key.Tab, ModifierKeys.None, Key.None, ModifierKeys.None, Key.None);
			mainWindowCommands.Add(new RoutedCommand("SelectPrevTab", typeof(InstallTabCommands)), delegate(object s, ExecutedRoutedEventArgs e)
			{
				this.SelectPrevTab();
			}, delegate(object s, CanExecuteRoutedEventArgs e)
			{
				e.CanExecute = this.CanSelectPrevTab;
			}, ModifierKeys.Control | ModifierKeys.Shift, Key.Tab, ModifierKeys.None, Key.None, ModifierKeys.None, Key.None);
		}

		// Token: 0x06002DC9 RID: 11721 RVA: 0x000BB151 File Offset: 0x000B9351
		internal static bool CanOpenNewTabInternal(IDocumentTabService documentTabService)
		{
			IDocumentTab activeTab = documentTabService.ActiveTab;
			return activeTab != null && activeTab.Content.CanClone;
		}

		// Token: 0x06002DCA RID: 11722 RVA: 0x000BB16C File Offset: 0x000B936C
		internal static void OpenNewTabInternal(IDocumentTabService documentTabService, bool clone = true)
		{
			IDocumentTab activeTab = documentTabService.ActiveTab;
			if (activeTab == null)
			{
				return;
			}
			if (clone && !activeTab.Content.CanClone)
			{
				return;
			}
			IDocumentTab newTab = documentTabService.OpenEmptyTab();
			if (clone)
			{
				newTab.Show(activeTab.Content.Clone(), activeTab.UIContext.CreateUIState(), null);
				documentTabService.SetFocus(newTab);
			}
		}

		// Token: 0x17000CA6 RID: 3238
		// (get) Token: 0x06002DCB RID: 11723 RVA: 0x000BB1C3 File Offset: 0x000B93C3
		private bool CanOpenNewTab
		{
			get
			{
				return InstallTabCommands.CanOpenNewTabInternal(this.documentTabService);
			}
		}

		// Token: 0x06002DCC RID: 11724 RVA: 0x000BB1D0 File Offset: 0x000B93D0
		private void OpenNewTab()
		{
			InstallTabCommands.OpenNewTabInternal(this.documentTabService, true);
		}

		// Token: 0x17000CA7 RID: 3239
		// (get) Token: 0x06002DCD RID: 11725 RVA: 0x000BB1DE File Offset: 0x000B93DE
		private bool CanCloseActiveTab
		{
			get
			{
				return this.documentTabService.TabGroupService.ActiveTabGroup != null && this.documentTabService.TabGroupService.ActiveTabGroup.CloseActiveTabCanExecute;
			}
		}

		// Token: 0x06002DCE RID: 11726 RVA: 0x000BB209 File Offset: 0x000B9409
		private void CloseActiveTab()
		{
			if (this.documentTabService.TabGroupService.ActiveTabGroup != null)
			{
				this.documentTabService.TabGroupService.ActiveTabGroup.CloseActiveTab();
			}
		}

		// Token: 0x17000CA8 RID: 3240
		// (get) Token: 0x06002DCF RID: 11727 RVA: 0x000BB232 File Offset: 0x000B9432
		private bool CanSelectNextTab
		{
			get
			{
				return this.documentTabService.TabGroupService.ActiveTabGroup != null && this.documentTabService.TabGroupService.ActiveTabGroup.SelectNextTabCanExecute;
			}
		}

		// Token: 0x06002DD0 RID: 11728 RVA: 0x000BB25D File Offset: 0x000B945D
		private void SelectNextTab()
		{
			if (this.documentTabService.TabGroupService.ActiveTabGroup != null)
			{
				this.documentTabService.TabGroupService.ActiveTabGroup.SelectNextTab();
			}
		}

		// Token: 0x17000CA9 RID: 3241
		// (get) Token: 0x06002DD1 RID: 11729 RVA: 0x000BB286 File Offset: 0x000B9486
		private bool CanSelectPrevTab
		{
			get
			{
				return this.documentTabService.TabGroupService.ActiveTabGroup != null && this.documentTabService.TabGroupService.ActiveTabGroup.SelectPreviousTabCanExecute;
			}
		}

		// Token: 0x06002DD2 RID: 11730 RVA: 0x000BB2B1 File Offset: 0x000B94B1
		private void SelectPrevTab()
		{
			if (this.documentTabService.TabGroupService.ActiveTabGroup != null)
			{
				this.documentTabService.TabGroupService.ActiveTabGroup.SelectPreviousTab();
			}
		}

		// Token: 0x040011B7 RID: 4535
		private readonly IDocumentTabService documentTabService;
	}
}
