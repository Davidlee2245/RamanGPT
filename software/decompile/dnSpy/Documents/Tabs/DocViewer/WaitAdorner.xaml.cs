using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x02000638 RID: 1592
	internal sealed partial class WaitAdorner : UserControl
	{
		// Token: 0x06003079 RID: 12409 RVA: 0x000C3CCB File Offset: 0x000C1ECB
		public WaitAdorner(Action onCancel, string message)
		{
			this.onCancel = onCancel;
			this.InitializeComponent();
			this.textBlock.Text = message;
		}

		// Token: 0x0600307A RID: 12410 RVA: 0x000C3CEC File Offset: 0x000C1EEC
		private void button_Click(object sender, RoutedEventArgs e)
		{
			this.onCancel();
			this.button.IsEnabled = false;
		}

		// Token: 0x0400128B RID: 4747
		private readonly Action onCancel;
	}
}
