using System;
using System.ComponentModel.Composition;
using System.Windows.Input;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Extension;
using dnSpy.Contracts.MVVM;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x0200059E RID: 1438
	[ExportAutoLoaded]
	internal sealed class NavigationCommandInstaller : IAutoLoaded
	{
		// Token: 0x06002D43 RID: 11587 RVA: 0x000B85EC File Offset: 0x000B67EC
		[ImportingConstructor]
		private NavigationCommandInstaller(IDocumentTabService documentTabService, IAppWindow appWindow)
		{
			this.documentTabService = documentTabService;
			IWpfCommands mainWindowCommands = appWindow.MainWindowCommands;
			mainWindowCommands.Add(NavigationCommands.BrowseBack, new RelayCommand(delegate(object a)
			{
				this.BrowseBack();
			}, (object a) => this.CanBrowseBack), ModifierKeys.None, Key.None);
			mainWindowCommands.Add(NavigationCommands.BrowseForward, new RelayCommand(delegate(object a)
			{
				this.BrowseForward();
			}, (object a) => this.CanBrowseForward), ModifierKeys.None, Key.None);
		}

		// Token: 0x17000C90 RID: 3216
		// (get) Token: 0x06002D44 RID: 11588 RVA: 0x000B865F File Offset: 0x000B685F
		private bool CanBrowseBack
		{
			get
			{
				IDocumentTab activeTab = this.documentTabService.ActiveTab;
				return activeTab != null && activeTab.CanNavigateBackward;
			}
		}

		// Token: 0x06002D45 RID: 11589 RVA: 0x000B8677 File Offset: 0x000B6877
		private void BrowseBack()
		{
			if (!this.CanBrowseBack)
			{
				return;
			}
			this.documentTabService.ActiveTab.NavigateBackward();
		}

		// Token: 0x17000C91 RID: 3217
		// (get) Token: 0x06002D46 RID: 11590 RVA: 0x000B8692 File Offset: 0x000B6892
		private bool CanBrowseForward
		{
			get
			{
				IDocumentTab activeTab = this.documentTabService.ActiveTab;
				return activeTab != null && activeTab.CanNavigateForward;
			}
		}

		// Token: 0x06002D47 RID: 11591 RVA: 0x000B86AA File Offset: 0x000B68AA
		private void BrowseForward()
		{
			if (!this.CanBrowseForward)
			{
				return;
			}
			this.documentTabService.ActiveTab.NavigateForward();
		}

		// Token: 0x04001162 RID: 4450
		private readonly IDocumentTabService documentTabService;
	}
}
