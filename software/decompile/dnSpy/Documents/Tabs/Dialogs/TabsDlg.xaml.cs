using System;
using System.CodeDom.Compiler;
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
	// Token: 0x02000678 RID: 1656
	internal partial class TabsDlg : WindowBase
	{
		// Token: 0x06003205 RID: 12805 RVA: 0x000C9104 File Offset: 0x000C7304
		public TabsDlg()
		{
			this.InitializeComponent();
			this.listView.SelectionChanged += this.ListView_SelectionChanged;
			UIUtilities.FocusSelector(this.listView);
			base.InputBindings.Add(new KeyBinding(new RelayCommand(delegate(object a)
			{
				base.ClickCancel();
			}, null), Key.Escape, ModifierKeys.None));
		}

		// Token: 0x06003206 RID: 12806 RVA: 0x000C9168 File Offset: 0x000C7368
		private void ListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			TabsVM vm = base.DataContext as TabsVM;
			if (vm != null)
			{
				vm.SelectedItems = this.listView.SelectedItems.OfType<TabVM>().ToArray<TabVM>();
			}
		}

		// Token: 0x06003207 RID: 12807 RVA: 0x000C919F File Offset: 0x000C739F
		private void ListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			if (!UIUtilities.IsLeftDoubleClick<ListViewItem>(this.listView, e))
			{
				return;
			}
			this.ExitDialog();
		}

		// Token: 0x06003208 RID: 12808 RVA: 0x000C91B6 File Offset: 0x000C73B6
		private void activateButton_Click(object sender, RoutedEventArgs e)
		{
			this.ExitDialog();
		}

		// Token: 0x06003209 RID: 12809 RVA: 0x000C91C0 File Offset: 0x000C73C0
		private void ExitDialog()
		{
			TabsVM vm = base.DataContext as TabsVM;
			if (vm == null)
			{
				return;
			}
			vm.Activate(this.listView.SelectedItem as TabVM);
			base.ClickOK();
		}
	}
}
