using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Utilities;

namespace dnSpy.Documents.Tabs.Dialogs
{
	// Token: 0x0200066F RID: 1647
	internal sealed partial class OpenFromGACDlg : WindowBase
	{
		// Token: 0x060031D3 RID: 12755 RVA: 0x000C88E8 File Offset: 0x000C6AE8
		public OpenFromGACDlg()
		{
			this.InitializeComponent();
			RelayCommand cmd = new RelayCommand(delegate(object a)
			{
				this.searchBox.Focus();
				this.searchBox.SelectAll();
			}, null);
			base.InputBindings.Add(new KeyBinding(cmd, Key.E, ModifierKeys.Control));
			base.InputBindings.Add(new KeyBinding(cmd, Key.F, ModifierKeys.Control));
		}

		// Token: 0x17000D69 RID: 3433
		// (get) Token: 0x060031D4 RID: 12756 RVA: 0x000C893E File Offset: 0x000C6B3E
		public IEnumerable<GACFileVM> SelectedItems
		{
			get
			{
				foreach (object obj in this.listView.SelectedItems)
				{
					GACFileVM vm = (GACFileVM)obj;
					yield return vm;
				}
				IEnumerator enumerator = null;
				yield break;
				yield break;
			}
		}

		// Token: 0x060031D5 RID: 12757 RVA: 0x000C8950 File Offset: 0x000C6B50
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

		// Token: 0x060031D6 RID: 12758 RVA: 0x000C8985 File Offset: 0x000C6B85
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
