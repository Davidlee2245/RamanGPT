using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using dnSpy.Contracts.Controls;

namespace dnSpy.MainApp
{
	// Token: 0x020002AC RID: 684
	internal sealed partial class MainWindow : MetroWindow
	{
		// Token: 0x060017A9 RID: 6057 RVA: 0x0005DE64 File Offset: 0x0005C064
		public MainWindow(object content)
		{
			this.InitializeComponent();
			this.contentPresenter.Content = content;
			base.CommandBindings.Add(new CommandBinding(ApplicationCommands.Close, delegate(object s, ExecutedRoutedEventArgs e)
			{
				base.Close();
			}, delegate(object s, CanExecuteRoutedEventArgs e)
			{
				e.CanExecute = true;
			}));
		}
	}
}
