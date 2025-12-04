using System;
using System.ComponentModel.Composition;
using System.Windows.Input;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Extension;
using dnSpy.Contracts.ToolWindows.App;

namespace dnSpy.MainApp
{
	// Token: 0x02000288 RID: 648
	[ExportAutoLoaded]
	internal sealed class ShowDocumentTreeViewCommandLoader : IAutoLoaded
	{
		// Token: 0x0600173C RID: 5948 RVA: 0x0005D510 File Offset: 0x0005B710
		[ImportingConstructor]
		private ShowDocumentTreeViewCommandLoader(IWpfCommandService wpfCommandService, IDsToolWindowService toolWindowService)
		{
			wpfCommandService.GetCommands(ControlConstants.GUID_MAINWINDOW).Add(ShowDocumentTreeViewCommandLoader.ShowDocumentTreeViewRoutedCommand, delegate(object s, ExecutedRoutedEventArgs e)
			{
				toolWindowService.Show(DocumentTreeViewWindowContent.THE_GUID, null);
			}, delegate(object s, CanExecuteRoutedEventArgs e)
			{
				e.CanExecute = true;
			}, ModifierKeys.Alt | ModifierKeys.Control, Key.L, ModifierKeys.None, Key.None, ModifierKeys.None, Key.None);
		}

		// Token: 0x040008BF RID: 2239
		public static readonly RoutedCommand ShowDocumentTreeViewRoutedCommand = new RoutedCommand("ShowDocumentTreeViewRoutedCommand", typeof(ShowDocumentTreeViewCommandLoader));
	}
}
