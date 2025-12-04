using System;
using System.ComponentModel.Composition;
using System.Windows.Input;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Extension;
using dnSpy.Contracts.ToolWindows.App;

namespace dnSpy.Search
{
	// Token: 0x02000212 RID: 530
	[ExportAutoLoaded]
	internal sealed class SearchCommandLoader : IAutoLoaded
	{
		// Token: 0x0600119F RID: 4511 RVA: 0x0004E030 File Offset: 0x0004C230
		static SearchCommandLoader()
		{
			SearchCommandLoader.SearchRoutedCommand.InputGestures.Add(new KeyGesture(Key.K, ModifierKeys.Control | ModifierKeys.Shift));
		}

		// Token: 0x060011A0 RID: 4512 RVA: 0x0004E064 File Offset: 0x0004C264
		[ImportingConstructor]
		private SearchCommandLoader(IDsToolWindowService toolWindowService, Lazy<ISearchService> searchService, IWpfCommandService wpfCommandService)
		{
			this.toolWindowService = toolWindowService;
			this.searchService = searchService;
			wpfCommandService.GetCommands(ControlConstants.GUID_MAINWINDOW).Add(SearchCommandLoader.SearchRoutedCommand, new ExecutedRoutedEventHandler(this.Search), new CanExecuteRoutedEventHandler(this.CanSearch), ModifierKeys.None, Key.None, ModifierKeys.None, Key.None, ModifierKeys.None, Key.None);
		}

		// Token: 0x060011A1 RID: 4513 RVA: 0x0004E0B8 File Offset: 0x0004C2B8
		private void CanSearch(object sender, CanExecuteRoutedEventArgs e)
		{
			e.CanExecute = true;
		}

		// Token: 0x060011A2 RID: 4514 RVA: 0x0004E0C4 File Offset: 0x0004C2C4
		private void Search(object sender, ExecutedRoutedEventArgs e)
		{
			this.toolWindowService.Show(SearchToolWindowContent.THE_GUID, null);
		}

		// Token: 0x04000775 RID: 1909
		public static readonly RoutedCommand SearchRoutedCommand = new RoutedCommand("SearchRoutedCommand", typeof(SearchCommandLoader));

		// Token: 0x04000776 RID: 1910
		private readonly IDsToolWindowService toolWindowService;

		// Token: 0x04000777 RID: 1911
		private readonly Lazy<ISearchService> searchService;
	}
}
