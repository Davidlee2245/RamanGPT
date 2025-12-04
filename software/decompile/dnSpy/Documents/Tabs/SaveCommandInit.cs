using System;
using System.ComponentModel.Composition;
using System.Windows.Input;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Extension;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005A8 RID: 1448
	[ExportAutoLoaded]
	internal sealed class SaveCommandInit : IAutoLoaded
	{
		// Token: 0x06002D82 RID: 11650 RVA: 0x000B9A54 File Offset: 0x000B7C54
		[ImportingConstructor]
		private SaveCommandInit(ISaveService saveService, IAppWindow appWindow, IDocumentTabService documentTabService)
		{
			appWindow.MainWindowCommands.Add(ApplicationCommands.Save, delegate(object s, ExecutedRoutedEventArgs e)
			{
				saveService.Save(documentTabService.ActiveTab);
			}, delegate(object s, CanExecuteRoutedEventArgs e)
			{
				e.CanExecute = saveService.CanSave(documentTabService.ActiveTab);
			}, ModifierKeys.None, Key.None, ModifierKeys.None, Key.None, ModifierKeys.None, Key.None);
		}
	}
}
