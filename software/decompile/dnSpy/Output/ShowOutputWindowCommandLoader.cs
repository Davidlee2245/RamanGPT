using System;
using System.ComponentModel.Composition;
using System.Windows.Input;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Extension;
using dnSpy.Contracts.ToolWindows.App;

namespace dnSpy.Output
{
	// Token: 0x02000251 RID: 593
	[ExportAutoLoaded]
	internal sealed class ShowOutputWindowCommandLoader : IAutoLoaded
	{
		// Token: 0x06001620 RID: 5664 RVA: 0x00058B4C File Offset: 0x00056D4C
		[ImportingConstructor]
		private ShowOutputWindowCommandLoader(IWpfCommandService wpfCommandService, IDsToolWindowService toolWindowService)
		{
			IWpfCommands commands = wpfCommandService.GetCommands(ControlConstants.GUID_MAINWINDOW);
			commands.Add(ShowOutputWindowCommandLoader.ShowOutputWindowRoutedCommand, delegate(object s, ExecutedRoutedEventArgs e)
			{
				toolWindowService.Show(OutputToolWindowContent.THE_GUID, null);
			}, delegate(object s, CanExecuteRoutedEventArgs e)
			{
				e.CanExecute = true;
			}, ModifierKeys.None, Key.None, ModifierKeys.None, Key.None, ModifierKeys.None, Key.None);
			commands.Add(ShowOutputWindowCommandLoader.ShowOutputWindowRoutedCommand, ModifierKeys.Alt, Key.D2);
		}

		// Token: 0x04000832 RID: 2098
		public static readonly RoutedCommand ShowOutputWindowRoutedCommand = new RoutedCommand("ShowOutputWindowRoutedCommand", typeof(ShowOutputWindowCommandLoader));
	}
}
