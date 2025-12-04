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
	// Token: 0x020004D0 RID: 1232
	internal sealed partial class GoToMetadataDlg : WindowBase
	{
		// Token: 0x060027F4 RID: 10228 RVA: 0x000A6D4A File Offset: 0x000A4F4A
		public GoToMetadataDlg()
		{
			this.InitializeComponent();
			base.DataContextChanged += delegate(object s, DependencyPropertyChangedEventArgs e)
			{
				GoToMetadataVM vm = base.DataContext as GoToMetadataVM;
				if (vm != null)
				{
					base.InputBindings.Add(new KeyBinding(vm.GoToMetadataTableCommand, new KeyGesture(Key.D1, ModifierKeys.Control)));
					base.InputBindings.Add(new KeyBinding(vm.GoToMetadataMemberRvaCommand, new KeyGesture(Key.D2, ModifierKeys.Control)));
					base.InputBindings.Add(new KeyBinding(vm.GoToMetadataBlobCommand, new KeyGesture(Key.D3, ModifierKeys.Control)));
					base.InputBindings.Add(new KeyBinding(vm.GoToMetadatatStringsCommand, new KeyGesture(Key.D4, ModifierKeys.Control)));
					base.InputBindings.Add(new KeyBinding(vm.GoToMetadataUSCommand, new KeyGesture(Key.D5, ModifierKeys.Control)));
					base.InputBindings.Add(new KeyBinding(vm.GoToMetadataGUIDCommand, new KeyGesture(Key.D6, ModifierKeys.Control)));
				}
			};
			base.Loaded += this.OnLoaded;
		}

		// Token: 0x060027F5 RID: 10229 RVA: 0x000A6D7C File Offset: 0x000A4F7C
		private void OnLoaded(object sender, RoutedEventArgs e)
		{
			base.Loaded -= this.OnLoaded;
			this.numberTextBox.SelectAll();
		}
	}
}
