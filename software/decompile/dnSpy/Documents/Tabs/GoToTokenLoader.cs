using System;
using System.ComponentModel.Composition;
using System.Windows.Input;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Extension;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x02000598 RID: 1432
	[ExportAutoLoaded]
	internal sealed class GoToTokenLoader : IAutoLoaded
	{
		// Token: 0x06002D33 RID: 11571 RVA: 0x000B83E0 File Offset: 0x000B65E0
		[ImportingConstructor]
		private GoToTokenLoader(IWpfCommandService wpfCommandService, IDocumentTabService documentTabService)
		{
			this.documentTabService = documentTabService;
			wpfCommandService.GetCommands(ControlConstants.GUID_DOCUMENTVIEWER_UICONTEXT).Add(GoToTokenLoader.GoToToken, delegate(object s, ExecutedRoutedEventArgs e)
			{
				GoToTokenCommand.ExecuteInternal(documentTabService);
			}, delegate(object s, CanExecuteRoutedEventArgs e)
			{
				e.CanExecute = GoToTokenCommand.CanExecuteInternal(documentTabService);
			}, ModifierKeys.Control, Key.D, ModifierKeys.None, Key.None, ModifierKeys.None, Key.None);
			wpfCommandService.GetCommands(ControlConstants.GUID_DOCUMENT_TREEVIEW).Add(GoToTokenLoader.GoToToken, delegate(object s, ExecutedRoutedEventArgs e)
			{
				GoToTokenCommand.ExecuteInternal(documentTabService);
			}, delegate(object s, CanExecuteRoutedEventArgs e)
			{
				e.CanExecute = GoToTokenCommand.CanExecuteInternal(documentTabService);
			}, ModifierKeys.Control, Key.D, ModifierKeys.None, Key.None, ModifierKeys.None, Key.None);
		}

		// Token: 0x04001160 RID: 4448
		private static readonly RoutedCommand GoToToken = new RoutedCommand("GoToToken", typeof(GoToTokenLoader));

		// Token: 0x04001161 RID: 4449
		private readonly IDocumentTabService documentTabService;
	}
}
