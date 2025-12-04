using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Utilities;

namespace dnSpy.Documents.Tabs.Dialogs
{
	// Token: 0x02000667 RID: 1639
	internal sealed partial class OpenDocumentListDlg : WindowBase
	{
		// Token: 0x0600319C RID: 12700 RVA: 0x000C7EAC File Offset: 0x000C60AC
		public OpenDocumentListDlg()
		{
			this.InitializeComponent();
			this.listView.SelectionChanged += this.ListView_SelectionChanged;
			this.listView.KeyDown += this.ListView_KeyDown;
			RelayCommand cmd = new RelayCommand(delegate(object a)
			{
				this.searchBox.Focus();
				this.searchBox.SelectAll();
			}, null);
			base.InputBindings.Add(new KeyBinding(cmd, Key.E, ModifierKeys.Control));
			base.InputBindings.Add(new KeyBinding(cmd, Key.F, ModifierKeys.Control));
		}

		// Token: 0x0600319D RID: 12701 RVA: 0x000C7F30 File Offset: 0x000C6130
		private void ListView_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Key == Key.Delete && Keyboard.Modifiers == ModifierKeys.None)
			{
				OpenDocumentListVM vm = base.DataContext as OpenDocumentListVM;
				if (vm != null && vm.CanRemove)
				{
					vm.Remove();
				}
				e.Handled = true;
				return;
			}
		}

		// Token: 0x0600319E RID: 12702 RVA: 0x000C7F74 File Offset: 0x000C6174
		private void ListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			OpenDocumentListVM vm = base.DataContext as OpenDocumentListVM;
			if (vm != null)
			{
				vm.SelectedItems = this.listView.SelectedItems.OfType<DocumentListVM>().ToArray<DocumentListVM>();
			}
		}

		// Token: 0x17000D58 RID: 3416
		// (get) Token: 0x0600319F RID: 12703 RVA: 0x000C7FAB File Offset: 0x000C61AB
		public IEnumerable<DocumentListVM> SelectedItems
		{
			get
			{
				foreach (object obj in this.listView.SelectedItems)
				{
					DocumentListVM vm = (DocumentListVM)obj;
					yield return vm;
				}
				IEnumerator enumerator = null;
				yield break;
				yield break;
			}
		}

		// Token: 0x060031A0 RID: 12704 RVA: 0x000C7FBC File Offset: 0x000C61BC
		protected override void OnClosed(EventArgs e)
		{
			this.progressBar.IsIndeterminate = false;
			base.OnClosed(e);
			IDisposable id = base.DataContext as IDisposable;
			if (id != null)
			{
				id.Dispose();
			}
		}

		// Token: 0x060031A1 RID: 12705 RVA: 0x000C7FF1 File Offset: 0x000C61F1
		private void ListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			if (!UIUtilities.IsLeftDoubleClick<ListViewItem>(this.listView, e))
			{
				return;
			}
			base.ClickOK();
		}
	}
}
