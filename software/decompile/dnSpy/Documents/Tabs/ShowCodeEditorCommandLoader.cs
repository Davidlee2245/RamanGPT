using System;
using System.ComponentModel.Composition;
using System.Windows.Input;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Extension;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x02000577 RID: 1399
	[ExportAutoLoaded]
	internal sealed class ShowCodeEditorCommandLoader : IAutoLoaded
	{
		// Token: 0x06002C6B RID: 11371 RVA: 0x000B4D48 File Offset: 0x000B2F48
		[ImportingConstructor]
		private ShowCodeEditorCommandLoader(IWpfCommandService wpfCommandService, IDocumentTabService documentTabService)
		{
			IWpfCommands commands = wpfCommandService.GetCommands(ControlConstants.GUID_MAINWINDOW);
			commands.Add(ShowCodeEditorCommandLoader.ShowCodeEditorRoutedCommand, delegate(object s, ExecutedRoutedEventArgs e)
			{
				IDocumentTab activeTab = documentTabService.ActiveTab;
				if (activeTab == null)
				{
					return;
				}
				activeTab.TrySetFocus();
			}, delegate(object s, CanExecuteRoutedEventArgs e)
			{
				e.CanExecute = (documentTabService.ActiveTab != null);
			}, ModifierKeys.Alt | ModifierKeys.Control, Key.D0, ModifierKeys.Alt | ModifierKeys.Control, Key.NumPad0, ModifierKeys.None, Key.F7);
			commands.Add(ShowCodeEditorCommandLoader.ShowCodeEditorRoutedCommand, ModifierKeys.None, Key.Escape);
		}

		// Token: 0x04001118 RID: 4376
		public static readonly RoutedCommand ShowCodeEditorRoutedCommand = new RoutedCommand("ShowCodeEditorRoutedCommand", typeof(ShowCodeEditorCommandLoader));
	}
}
