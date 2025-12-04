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
	// Token: 0x020004E4 RID: 1252
	internal sealed partial class SelectDlg : WindowBase
	{
		// Token: 0x0600288F RID: 10383 RVA: 0x000A8F3C File Offset: 0x000A713C
		public SelectDlg()
		{
			this.InitializeComponent();
			base.DataContextChanged += delegate(object s, DependencyPropertyChangedEventArgs e)
			{
				SelectVM vm = base.DataContext as SelectVM;
				if (vm != null)
				{
					base.InputBindings.Add(new KeyBinding(vm.SelectPositionAbsoluteCommand, new KeyGesture(Key.D1, ModifierKeys.Control)));
					base.InputBindings.Add(new KeyBinding(vm.SelectPositionFileCommand, new KeyGesture(Key.D2, ModifierKeys.Control)));
					base.InputBindings.Add(new KeyBinding(vm.SelectPositionRVACommand, new KeyGesture(Key.D3, ModifierKeys.Control)));
					base.InputBindings.Add(new KeyBinding(vm.SelectPositionCurrentCommand, new KeyGesture(Key.D4, ModifierKeys.Control)));
					base.InputBindings.Add(new KeyBinding(vm.SelectPositionCommand, new KeyGesture(Key.O, ModifierKeys.Control)));
					base.InputBindings.Add(new KeyBinding(vm.SelectLengthCommand, new KeyGesture(Key.L, ModifierKeys.Control)));
				}
			};
			base.Loaded += this.OnLoaded;
		}

		// Token: 0x06002890 RID: 10384 RVA: 0x000A8F6E File Offset: 0x000A716E
		private void OnLoaded(object sender, RoutedEventArgs e)
		{
			base.Loaded -= this.OnLoaded;
			this.startTextBox.SelectAll();
			this.endTextBox.SelectAll();
		}
	}
}
