using System;
using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Utilities;
using dnSpy.Properties;

namespace dnSpy.Bookmarks.ToolWindows.Bookmarks
{
	// Token: 0x020006E4 RID: 1764
	[Export(typeof(IBookmarksContent))]
	internal sealed class BookmarksContent : IBookmarksContent, IUIObjectProvider
	{
		// Token: 0x17000E6D RID: 3693
		// (get) Token: 0x06003521 RID: 13601 RVA: 0x000D3FA3 File Offset: 0x000D21A3
		public object UIObject
		{
			get
			{
				return this.bookmarksControl;
			}
		}

		// Token: 0x17000E6E RID: 3694
		// (get) Token: 0x06003522 RID: 13602 RVA: 0x000D3FAB File Offset: 0x000D21AB
		public IInputElement FocusedElement
		{
			get
			{
				return this.bookmarksControl.ListView;
			}
		}

		// Token: 0x17000E6F RID: 3695
		// (get) Token: 0x06003523 RID: 13603 RVA: 0x000D3FB8 File Offset: 0x000D21B8
		public FrameworkElement ZoomElement
		{
			get
			{
				return this.bookmarksControl;
			}
		}

		// Token: 0x17000E70 RID: 3696
		// (get) Token: 0x06003524 RID: 13604 RVA: 0x000D3FC0 File Offset: 0x000D21C0
		public ListView ListView
		{
			get
			{
				return this.bookmarksControl.ListView;
			}
		}

		// Token: 0x17000E71 RID: 3697
		// (get) Token: 0x06003525 RID: 13605 RVA: 0x000D3FCD File Offset: 0x000D21CD
		public BookmarksOperations Operations { get; }

		// Token: 0x06003526 RID: 13606 RVA: 0x000D3FD8 File Offset: 0x000D21D8
		[ImportingConstructor]
		private BookmarksContent(IWpfCommandService wpfCommandService, IBookmarksVM bookmarksVM, BookmarksOperations bookmarksOperations, IMessageBoxService messageBoxService)
		{
			this.Operations = bookmarksOperations;
			this.bookmarksControl = new BookmarksControl();
			this.bookmarksVM = bookmarksVM;
			this.bookmarksControl.DataContext = new BookmarksContent.ControlVM(bookmarksVM, bookmarksOperations, messageBoxService, this.bookmarksControl);
			this.bookmarksControl.BookmarksListViewDoubleClick += this.BookmarksControl_BookmarksListViewDoubleClick;
			wpfCommandService.Add(ControlConstants.GUID_BOOKMARKS_CONTROL, this.bookmarksControl);
			wpfCommandService.Add(ControlConstants.GUID_BOOKMARKS_LISTVIEW, this.bookmarksControl.ListView);
			this.bookmarksControl.ListView.PreviewKeyDown += this.ListView_PreviewKeyDown;
		}

		// Token: 0x06003527 RID: 13607 RVA: 0x000D4078 File Offset: 0x000D2278
		private void BookmarksControl_BookmarksListViewDoubleClick(object sender, EventArgs e)
		{
			bool newTab = Keyboard.Modifiers == ModifierKeys.Shift || Keyboard.Modifiers == ModifierKeys.Control;
			if (!this.Operations.IsEditingValues && this.Operations.CanGoToLocation)
			{
				this.Operations.GoToLocation(newTab);
			}
		}

		// Token: 0x06003528 RID: 13608 RVA: 0x000D40C0 File Offset: 0x000D22C0
		private void ListView_PreviewKeyDown(object sender, KeyEventArgs e)
		{
			if (!e.Handled && e.Key == Key.Space && e.KeyboardDevice.Modifiers == ModifierKeys.None && this.Operations.CanToggleEnabled)
			{
				this.Operations.ToggleEnabled();
				e.Handled = true;
				return;
			}
		}

		// Token: 0x06003529 RID: 13609 RVA: 0x000D410C File Offset: 0x000D230C
		public void FocusSearchTextBox()
		{
			this.bookmarksControl.FocusSearchTextBox();
		}

		// Token: 0x0600352A RID: 13610 RVA: 0x000D4119 File Offset: 0x000D2319
		public void Focus()
		{
			UIUtilities.FocusSelector(this.bookmarksControl.ListView);
		}

		// Token: 0x0600352B RID: 13611 RVA: 0x000D412B File Offset: 0x000D232B
		public void OnClose()
		{
			this.bookmarksVM.IsOpen = false;
		}

		// Token: 0x0600352C RID: 13612 RVA: 0x000D4139 File Offset: 0x000D2339
		public void OnShow()
		{
			this.bookmarksVM.IsOpen = true;
		}

		// Token: 0x0600352D RID: 13613 RVA: 0x000D4147 File Offset: 0x000D2347
		public void OnHidden()
		{
			this.bookmarksVM.IsVisible = false;
		}

		// Token: 0x0600352E RID: 13614 RVA: 0x000D4155 File Offset: 0x000D2355
		public void OnVisible()
		{
			this.bookmarksVM.IsVisible = true;
		}

		// Token: 0x040014AB RID: 5291
		private readonly BookmarksControl bookmarksControl;

		// Token: 0x040014AC RID: 5292
		private readonly IBookmarksVM bookmarksVM;

		// Token: 0x02000C1A RID: 3098
		private sealed class ControlVM : ViewModelBase
		{
			// Token: 0x170012ED RID: 4845
			// (get) Token: 0x06004B12 RID: 19218 RVA: 0x00111A93 File Offset: 0x0010FC93
			public IBookmarksVM VM { get; }

			// Token: 0x170012EE RID: 4846
			// (get) Token: 0x06004B13 RID: 19219 RVA: 0x00111A9B File Offset: 0x0010FC9B
			private BookmarksOperations Operations { get; }

			// Token: 0x170012EF RID: 4847
			// (get) Token: 0x06004B14 RID: 19220 RVA: 0x00111AA3 File Offset: 0x0010FCA3
			public string ToggleCreateBookmarkToolTip
			{
				get
				{
					return ToolTipHelper.AddKeyboardShortcut(dnSpy_Resources.Bookmarks_ToggleCreateBookmark_ToolTip, null);
				}
			}

			// Token: 0x170012F0 RID: 4848
			// (get) Token: 0x06004B15 RID: 19221 RVA: 0x00111AB0 File Offset: 0x0010FCB0
			public string GoToPreviousBookmarkToolTip
			{
				get
				{
					return ToolTipHelper.AddKeyboardShortcut(dnSpy_Resources.Bookmarks_GoToPreviousBookmark_ToolTip, null);
				}
			}

			// Token: 0x170012F1 RID: 4849
			// (get) Token: 0x06004B16 RID: 19222 RVA: 0x00111ABD File Offset: 0x0010FCBD
			public string GoToNextBookmarkToolTip
			{
				get
				{
					return ToolTipHelper.AddKeyboardShortcut(dnSpy_Resources.Bookmarks_GoToNextBookmark_ToolTip, null);
				}
			}

			// Token: 0x170012F2 RID: 4850
			// (get) Token: 0x06004B17 RID: 19223 RVA: 0x00111ACA File Offset: 0x0010FCCA
			public string GoToPreviousBookmarkSameLabelToolTip
			{
				get
				{
					return ToolTipHelper.AddKeyboardShortcut(dnSpy_Resources.Bookmarks_GoToPreviousBookmarkSameLabel_ToolTip, null);
				}
			}

			// Token: 0x170012F3 RID: 4851
			// (get) Token: 0x06004B18 RID: 19224 RVA: 0x00111AD7 File Offset: 0x0010FCD7
			public string GoToNextBookmarkSameLabelToolTip
			{
				get
				{
					return ToolTipHelper.AddKeyboardShortcut(dnSpy_Resources.Bookmarks_GoToNextBookmarkSameLabel_ToolTip, null);
				}
			}

			// Token: 0x170012F4 RID: 4852
			// (get) Token: 0x06004B19 RID: 19225 RVA: 0x00111AE4 File Offset: 0x0010FCE4
			public string GoToPreviousBookmarkInFileToolTip
			{
				get
				{
					return ToolTipHelper.AddKeyboardShortcut(dnSpy_Resources.Bookmarks_GoToPreviousBookmarkInFile_ToolTip, null);
				}
			}

			// Token: 0x170012F5 RID: 4853
			// (get) Token: 0x06004B1A RID: 19226 RVA: 0x00111AF1 File Offset: 0x0010FCF1
			public string GoToNextBookmarkInFileToolTip
			{
				get
				{
					return ToolTipHelper.AddKeyboardShortcut(dnSpy_Resources.Bookmarks_GoToNextBookmarkInFile_ToolTip, null);
				}
			}

			// Token: 0x170012F6 RID: 4854
			// (get) Token: 0x06004B1B RID: 19227 RVA: 0x00111AFE File Offset: 0x0010FCFE
			public string RemoveBookmarkToolTip
			{
				get
				{
					return ToolTipHelper.AddKeyboardShortcut(dnSpy_Resources.Bookmarks_RemoveBookmark_ToolTip, null);
				}
			}

			// Token: 0x170012F7 RID: 4855
			// (get) Token: 0x06004B1C RID: 19228 RVA: 0x00111B0B File Offset: 0x0010FD0B
			public string RemoveMatchingBookmarksToolTip
			{
				get
				{
					return ToolTipHelper.AddKeyboardShortcut(dnSpy_Resources.Bookmarks_RemoveMatchingBookmarks_ToolTip, null);
				}
			}

			// Token: 0x170012F8 RID: 4856
			// (get) Token: 0x06004B1D RID: 19229 RVA: 0x00111B18 File Offset: 0x0010FD18
			public string ToggleMatchingBookmarksToolTip
			{
				get
				{
					return ToolTipHelper.AddKeyboardShortcut(dnSpy_Resources.Bookmarks_ToggleMatchingBookmarks_ToolTip, null);
				}
			}

			// Token: 0x170012F9 RID: 4857
			// (get) Token: 0x06004B1E RID: 19230 RVA: 0x00111B25 File Offset: 0x0010FD25
			public string ExportMatchingBookmarksToolTip
			{
				get
				{
					return ToolTipHelper.AddKeyboardShortcut(dnSpy_Resources.Bookmarks_ExportMatchingBookmarks_ToolTip, null);
				}
			}

			// Token: 0x170012FA RID: 4858
			// (get) Token: 0x06004B1F RID: 19231 RVA: 0x00111B32 File Offset: 0x0010FD32
			public string ImportBookmarksToolTip
			{
				get
				{
					return ToolTipHelper.AddKeyboardShortcut(dnSpy_Resources.Bookmarks_ImportBookmarks_ToolTip, null);
				}
			}

			// Token: 0x170012FB RID: 4859
			// (get) Token: 0x06004B20 RID: 19232 RVA: 0x00111B3F File Offset: 0x0010FD3F
			public string GoToLocationToolTip
			{
				get
				{
					return ToolTipHelper.AddKeyboardShortcut(dnSpy_Resources.Bookmarks_GoToLocation_ToolTip, null);
				}
			}

			// Token: 0x170012FC RID: 4860
			// (get) Token: 0x06004B21 RID: 19233 RVA: 0x00111B4C File Offset: 0x0010FD4C
			public string SearchToolTip
			{
				get
				{
					return ToolTipHelper.AddKeyboardShortcut(dnSpy_Resources.Bookmarks_Search_ToolTip, dnSpy_Resources.ShortCutKeyCtrlF);
				}
			}

			// Token: 0x170012FD RID: 4861
			// (get) Token: 0x06004B22 RID: 19234 RVA: 0x00111B5D File Offset: 0x0010FD5D
			public string ResetSearchSettingsToolTip
			{
				get
				{
					return ToolTipHelper.AddKeyboardShortcut(dnSpy_Resources.Bookmarks_ResetSearchSettings_ToolTip, null);
				}
			}

			// Token: 0x170012FE RID: 4862
			// (get) Token: 0x06004B23 RID: 19235 RVA: 0x00111B6A File Offset: 0x0010FD6A
			public string SearchHelpToolTip
			{
				get
				{
					return ToolTipHelper.AddKeyboardShortcut(dnSpy_Resources.SearchHelp_ToolTip, null);
				}
			}

			// Token: 0x170012FF RID: 4863
			// (get) Token: 0x06004B24 RID: 19236 RVA: 0x00111B77 File Offset: 0x0010FD77
			public ICommand ToggleCreateBookmarkCommand
			{
				get
				{
					return new RelayCommand(delegate(object a)
					{
						this.Operations.ToggleCreateBookmark();
					}, (object a) => this.Operations.CanToggleCreateBookmark);
				}
			}

			// Token: 0x17001300 RID: 4864
			// (get) Token: 0x06004B25 RID: 19237 RVA: 0x00111B96 File Offset: 0x0010FD96
			public ICommand GoToPreviousBookmarkCommand
			{
				get
				{
					return new RelayCommand(delegate(object a)
					{
						this.Operations.SelectPreviousBookmark();
					}, (object a) => this.Operations.CanSelectPreviousBookmark);
				}
			}

			// Token: 0x17001301 RID: 4865
			// (get) Token: 0x06004B26 RID: 19238 RVA: 0x00111BB5 File Offset: 0x0010FDB5
			public ICommand GoToNextBookmarkCommand
			{
				get
				{
					return new RelayCommand(delegate(object a)
					{
						this.Operations.SelectNextBookmark();
					}, (object a) => this.Operations.CanSelectNextBookmark);
				}
			}

			// Token: 0x17001302 RID: 4866
			// (get) Token: 0x06004B27 RID: 19239 RVA: 0x00111BD4 File Offset: 0x0010FDD4
			public ICommand GoToPreviousBookmarkSameLabelCommand
			{
				get
				{
					return new RelayCommand(delegate(object a)
					{
						this.Operations.SelectPreviousBookmarkWithSameLabel();
					}, (object a) => this.Operations.CanSelectPreviousBookmarkWithSameLabel);
				}
			}

			// Token: 0x17001303 RID: 4867
			// (get) Token: 0x06004B28 RID: 19240 RVA: 0x00111BF3 File Offset: 0x0010FDF3
			public ICommand GoToNextBookmarkSameLabelCommand
			{
				get
				{
					return new RelayCommand(delegate(object a)
					{
						this.Operations.SelectNextBookmarkWithSameLabel();
					}, (object a) => this.Operations.CanSelectNextBookmarkWithSameLabel);
				}
			}

			// Token: 0x17001304 RID: 4868
			// (get) Token: 0x06004B29 RID: 19241 RVA: 0x00111C12 File Offset: 0x0010FE12
			public ICommand GoToPreviousBookmarkInFileCommand
			{
				get
				{
					return new RelayCommand(delegate(object a)
					{
						this.Operations.SelectPreviousBookmarkInDocument();
					}, (object a) => this.Operations.CanSelectPreviousBookmarkInDocument);
				}
			}

			// Token: 0x17001305 RID: 4869
			// (get) Token: 0x06004B2A RID: 19242 RVA: 0x00111C31 File Offset: 0x0010FE31
			public ICommand GoToNextBookmarkInFileCommand
			{
				get
				{
					return new RelayCommand(delegate(object a)
					{
						this.Operations.SelectNextBookmarkInDocument();
					}, (object a) => this.Operations.CanSelectNextBookmarkInDocument);
				}
			}

			// Token: 0x17001306 RID: 4870
			// (get) Token: 0x06004B2B RID: 19243 RVA: 0x00111C50 File Offset: 0x0010FE50
			public ICommand RemoveBookmarksCommand
			{
				get
				{
					return new RelayCommand(delegate(object a)
					{
						this.Operations.RemoveBookmarks();
					}, (object a) => this.Operations.CanRemoveBookmarks);
				}
			}

			// Token: 0x17001307 RID: 4871
			// (get) Token: 0x06004B2C RID: 19244 RVA: 0x00111C6F File Offset: 0x0010FE6F
			public ICommand RemoveMatchingBookmarksCommand
			{
				get
				{
					return new RelayCommand(delegate(object a)
					{
						this.Operations.RemoveMatchingBookmarks();
					}, (object a) => this.Operations.CanRemoveMatchingBookmarks);
				}
			}

			// Token: 0x17001308 RID: 4872
			// (get) Token: 0x06004B2D RID: 19245 RVA: 0x00111C8E File Offset: 0x0010FE8E
			public ICommand ToggleMatchingBookmarksCommand
			{
				get
				{
					return new RelayCommand(delegate(object a)
					{
						this.Operations.ToggleMatchingBookmarks();
					}, (object a) => this.Operations.CanToggleMatchingBookmarks);
				}
			}

			// Token: 0x17001309 RID: 4873
			// (get) Token: 0x06004B2E RID: 19246 RVA: 0x00111CAD File Offset: 0x0010FEAD
			public ICommand ExportMatchingBookmarksCommand
			{
				get
				{
					return new RelayCommand(delegate(object a)
					{
						this.Operations.ExportMatchingBookmarks();
					}, (object a) => this.Operations.CanExportMatchingBookmarks);
				}
			}

			// Token: 0x1700130A RID: 4874
			// (get) Token: 0x06004B2F RID: 19247 RVA: 0x00111CCC File Offset: 0x0010FECC
			public ICommand ResetSearchSettingsCommand
			{
				get
				{
					return new RelayCommand(delegate(object a)
					{
						this.Operations.ResetSearchSettings();
					}, (object a) => this.Operations.CanResetSearchSettings);
				}
			}

			// Token: 0x1700130B RID: 4875
			// (get) Token: 0x06004B30 RID: 19248 RVA: 0x00111CEB File Offset: 0x0010FEEB
			public ICommand ImportBookmarksCommand
			{
				get
				{
					return new RelayCommand(delegate(object a)
					{
						this.Operations.ImportBookmarks();
					}, (object a) => this.Operations.CanImportBookmarks);
				}
			}

			// Token: 0x1700130C RID: 4876
			// (get) Token: 0x06004B31 RID: 19249 RVA: 0x00111D0A File Offset: 0x0010FF0A
			public ICommand GoToLocationCommand
			{
				get
				{
					return new RelayCommand(delegate(object a)
					{
						this.Operations.GoToLocation(false);
					}, (object a) => this.Operations.CanGoToLocation);
				}
			}

			// Token: 0x1700130D RID: 4877
			// (get) Token: 0x06004B32 RID: 19250 RVA: 0x00111D29 File Offset: 0x0010FF29
			public ICommand SearchHelpCommand
			{
				get
				{
					return new RelayCommand(delegate(object a)
					{
						this.SearchHelp();
					}, null);
				}
			}

			// Token: 0x06004B33 RID: 19251 RVA: 0x00111D3D File Offset: 0x0010FF3D
			public ControlVM(IBookmarksVM vm, BookmarksOperations operations, IMessageBoxService messageBoxService, DependencyObject control)
			{
				this.VM = vm;
				this.Operations = operations;
				this.messageBoxService = messageBoxService;
				this.control = control;
			}

			// Token: 0x06004B34 RID: 19252 RVA: 0x00111D62 File Offset: 0x0010FF62
			private void SearchHelp()
			{
				this.messageBoxService.Show(this.VM.GetSearchHelpText(), MsgBoxButton.OK, Window.GetWindow(this.control));
			}

			// Token: 0x0400233D RID: 9021
			private readonly IMessageBoxService messageBoxService;

			// Token: 0x0400233E RID: 9022
			private readonly DependencyObject control;
		}
	}
}
