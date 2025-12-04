using System;
using System.ComponentModel.Composition;
using System.Windows.Input;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Extension;

namespace dnSpy.MainApp
{
	// Token: 0x020002BD RID: 701
	[ExportAutoLoaded]
	internal sealed class FullScreenInit : IAutoLoaded
	{
		// Token: 0x06001831 RID: 6193 RVA: 0x000605F4 File Offset: 0x0005E7F4
		[ImportingConstructor]
		private FullScreenInit(IAppWindow appWindow, IDocumentTreeView documentTreeView)
		{
			FullScreenCommand fullScreenCommand = new FullScreenCommand(appWindow);
			appWindow.MainWindowCommands.Add(MetroWindow.FullScreenCommand, delegate(object s, ExecutedRoutedEventArgs e)
			{
				fullScreenCommand.FullScreen();
			}, delegate(object s, CanExecuteRoutedEventArgs e)
			{
				e.CanExecute = true;
			}, ModifierKeys.Alt | ModifierKeys.Shift, Key.Return, ModifierKeys.None, Key.None, ModifierKeys.None, Key.None);
			appWindow.MainWindowCommands.Add(FullScreenInit.CollapseUnusedNodesCommand, delegate(object s, ExecutedRoutedEventArgs e)
			{
				documentTreeView.TreeView.CollapseUnusedNodes();
			}, delegate(object s, CanExecuteRoutedEventArgs e)
			{
				e.CanExecute = true;
			}, ModifierKeys.Control | ModifierKeys.Shift, Key.P, ModifierKeys.None, Key.None, ModifierKeys.None, Key.None);
		}

		// Token: 0x04000923 RID: 2339
		private static readonly RoutedCommand CollapseUnusedNodesCommand = new RoutedCommand("CollapseUnusedNodesCommand", typeof(FullScreenInit));
	}
}
