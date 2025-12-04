using System;
using System.ComponentModel.Composition;
using System.Windows.Input;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Extension;
using dnSpy.Contracts.MVVM;

namespace dnSpy.Bookmarks.ToolWindows.Bookmarks
{
	// Token: 0x020006EE RID: 1774
	[ExportAutoLoaded]
	internal sealed class BookmarksCommandsLoader : IAutoLoaded
	{
		// Token: 0x06003637 RID: 13879 RVA: 0x000D63C8 File Offset: 0x000D45C8
		[ImportingConstructor]
		private BookmarksCommandsLoader(IWpfCommandService wpfCommandService, Lazy<IBookmarksContent> bookmarksContent)
		{
			IWpfCommands commands = wpfCommandService.GetCommands(ControlConstants.GUID_BOOKMARKS_LISTVIEW);
			commands.Add(new RelayCommand(delegate(object a)
			{
				bookmarksContent.Value.Operations.Copy();
			}, (object a) => bookmarksContent.Value.Operations.CanCopy), ModifierKeys.Control, Key.C);
			commands.Add(new RelayCommand(delegate(object a)
			{
				bookmarksContent.Value.Operations.Copy();
			}, (object a) => bookmarksContent.Value.Operations.CanCopy), ModifierKeys.Control, Key.Insert);
			commands.Add(new RelayCommand(delegate(object a)
			{
				bookmarksContent.Value.Operations.RemoveBookmarks();
			}, (object a) => bookmarksContent.Value.Operations.CanRemoveBookmarks), ModifierKeys.None, Key.Delete);
			commands.Add(new RelayCommand(delegate(object a)
			{
				bookmarksContent.Value.Operations.GoToLocation(false);
			}, (object a) => bookmarksContent.Value.Operations.CanGoToLocation), ModifierKeys.None, Key.Return);
			commands.Add(new RelayCommand(delegate(object a)
			{
				bookmarksContent.Value.Operations.EditName();
			}, (object a) => bookmarksContent.Value.Operations.CanEditName), ModifierKeys.None, Key.F2);
			commands.Add(new RelayCommand(delegate(object a)
			{
				bookmarksContent.Value.Operations.EditName();
			}, (object a) => bookmarksContent.Value.Operations.CanEditName), ModifierKeys.Control, Key.D1);
			commands.Add(new RelayCommand(delegate(object a)
			{
				bookmarksContent.Value.Operations.EditLabels();
			}, (object a) => bookmarksContent.Value.Operations.CanEditLabels), ModifierKeys.Control, Key.D2);
			IWpfCommands commands2 = wpfCommandService.GetCommands(ControlConstants.GUID_BOOKMARKS_CONTROL);
			commands2.Add(new RelayCommand(delegate(object a)
			{
				bookmarksContent.Value.FocusSearchTextBox();
			}, null), ModifierKeys.Control, Key.F);
			commands2.Add(new RelayCommand(delegate(object a)
			{
				bookmarksContent.Value.FocusSearchTextBox();
			}, null), ModifierKeys.Control, Key.E);
		}
	}
}
