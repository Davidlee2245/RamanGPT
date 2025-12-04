using System;
using System.ComponentModel.Composition;
using System.Windows.Input;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Extension;
using dnSpy.Documents.Tabs.Dialogs;
using dnSpy.Documents.TreeView;
using dnSpy.Properties;
using Microsoft.Win32;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x0200056B RID: 1387
	[ExportAutoLoaded]
	internal sealed class OpenFileInit : IAutoLoaded
	{
		// Token: 0x06002C46 RID: 11334 RVA: 0x000B47D8 File Offset: 0x000B29D8
		[ImportingConstructor]
		private OpenFileInit(IDocumentTreeView documentTreeView, IAppWindow appWindow, AssemblyExplorerMostRecentlyUsedList mruList)
		{
			this.documentTreeView = documentTreeView;
			this.appWindow = appWindow;
			this.mruList = mruList;
			appWindow.MainWindowCommands.Add(ApplicationCommands.Open, delegate(object s, ExecutedRoutedEventArgs e)
			{
				this.Open();
				e.Handled = true;
			}, delegate(object s, CanExecuteRoutedEventArgs e)
			{
				e.CanExecute = true;
			}, ModifierKeys.None, Key.None, ModifierKeys.None, Key.None, ModifierKeys.None, Key.None);
		}

		// Token: 0x06002C47 RID: 11335 RVA: 0x000B4844 File Offset: 0x000B2A44
		private void Open()
		{
			OpenFileDialog openDlg = new OpenFileDialog
			{
				Filter = OpenFileInit.DotNetAssemblyOrModuleFilter,
				RestoreDirectory = true,
				Multiselect = true
			};
			bool? flag = openDlg.ShowDialog();
			bool flag2 = true;
			if (!(flag.GetValueOrDefault() == flag2 & flag != null))
			{
				return;
			}
			OpenDocumentsHelper.OpenDocuments(this.documentTreeView, this.appWindow.MainWindow, this.mruList, openDlg.FileNames, true);
		}

		// Token: 0x04001102 RID: 4354
		private readonly IDocumentTreeView documentTreeView;

		// Token: 0x04001103 RID: 4355
		private readonly IAppWindow appWindow;

		// Token: 0x04001104 RID: 4356
		private readonly AssemblyExplorerMostRecentlyUsedList mruList;

		// Token: 0x04001105 RID: 4357
		private static readonly string DotNetAssemblyOrModuleFilter = dnSpy_Resources.DotNetExes + " (*.exe, *.dll, *.netmodule, *.winmd)|*.exe;*.dll;*.netmodule;*.winmd|" + dnSpy_Resources.AllFiles + " (*.*)|*.*";
	}
}
