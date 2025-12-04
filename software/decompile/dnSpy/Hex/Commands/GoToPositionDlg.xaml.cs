using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using dnSpy.Contracts.Controls;

namespace dnSpy.Hex.Commands
{
	// Token: 0x020004D3 RID: 1235
	internal sealed partial class GoToPositionDlg : WindowBase
	{
		// Token: 0x06002817 RID: 10263 RVA: 0x000A7280 File Offset: 0x000A5480
		public GoToPositionDlg()
		{
			this.InitializeComponent();
			base.DataContextChanged += delegate(object s, DependencyPropertyChangedEventArgs e)
			{
				GoToPositionVM vm = base.DataContext as GoToPositionVM;
				if (vm != null)
				{
					base.InputBindings.Add(new KeyBinding(vm.SelectPositionAbsoluteCommand, new KeyGesture(Key.D1, ModifierKeys.Control)));
					base.InputBindings.Add(new KeyBinding(vm.SelectPositionFileCommand, new KeyGesture(Key.D2, ModifierKeys.Control)));
					base.InputBindings.Add(new KeyBinding(vm.SelectPositionRVACommand, new KeyGesture(Key.D3, ModifierKeys.Control)));
					base.InputBindings.Add(new KeyBinding(vm.SelectPositionCurrentCommand, new KeyGesture(Key.D4, ModifierKeys.Control)));
				}
			};
			base.Loaded += this.OnLoaded;
		}

		// Token: 0x06002818 RID: 10264 RVA: 0x000A72B2 File Offset: 0x000A54B2
		private void OnLoaded(object sender, RoutedEventArgs e)
		{
			base.Loaded -= this.OnLoaded;
			this.offsetTextBox.SelectAll();
		}
	}
}
