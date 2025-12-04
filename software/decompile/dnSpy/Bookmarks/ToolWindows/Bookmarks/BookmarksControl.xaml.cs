using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Threading;
using dnSpy.Contracts.Utilities;

namespace dnSpy.Bookmarks.ToolWindows.Bookmarks
{
	// Token: 0x020006E5 RID: 1765
	internal sealed partial class BookmarksControl : UserControl
	{
		// Token: 0x17000E72 RID: 3698
		// (get) Token: 0x0600352F RID: 13615 RVA: 0x000D4163 File Offset: 0x000D2363
		public ListView ListView
		{
			get
			{
				return this.listView;
			}
		}

		// Token: 0x17000E73 RID: 3699
		// (get) Token: 0x06003530 RID: 13616 RVA: 0x000D416B File Offset: 0x000D236B
		public TextBox SearchTextBox
		{
			get
			{
				return this.searchTextBox;
			}
		}

		// Token: 0x06003531 RID: 13617 RVA: 0x000D4173 File Offset: 0x000D2373
		public BookmarksControl()
		{
			this.InitializeComponent();
			this.SearchTextBox.GotKeyboardFocus += this.SearchTextBox_GotKeyboardFocus;
		}

		// Token: 0x06003532 RID: 13618 RVA: 0x000D4198 File Offset: 0x000D2398
		private void SearchTextBox_GotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
		{
			base.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(delegate()
			{
				this.SearchTextBox.SelectAll();
			}));
		}

		// Token: 0x06003533 RID: 13619 RVA: 0x000D41B3 File Offset: 0x000D23B3
		public void FocusSearchTextBox()
		{
			this.SearchTextBox.Focus();
			this.SearchTextBox.SelectAll();
		}

		// Token: 0x06003534 RID: 13620 RVA: 0x000D41CC File Offset: 0x000D23CC
		private void ListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			if (!UIUtilities.IsLeftDoubleClick<ListViewItem>(this.listView, e))
			{
				return;
			}
			EventHandler bookmarksListViewDoubleClick = this.BookmarksListViewDoubleClick;
			if (bookmarksListViewDoubleClick == null)
			{
				return;
			}
			bookmarksListViewDoubleClick(this, EventArgs.Empty);
		}

		// Token: 0x140000E3 RID: 227
		// (add) Token: 0x06003535 RID: 13621 RVA: 0x000D41F4 File Offset: 0x000D23F4
		// (remove) Token: 0x06003536 RID: 13622 RVA: 0x000D422C File Offset: 0x000D242C
		public event EventHandler BookmarksListViewDoubleClick;
	}
}
