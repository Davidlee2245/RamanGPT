using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using dnSpy.Contracts.Controls;

namespace dnSpy.Documents.Tabs.Dialogs
{
	// Token: 0x0200065B RID: 1627
	internal sealed partial class ExportToProjectDlg : WindowBase
	{
		// Token: 0x0600312C RID: 12588 RVA: 0x000C7079 File Offset: 0x000C5279
		public ExportToProjectDlg()
		{
			this.InitializeComponent();
		}

		// Token: 0x0600312D RID: 12589 RVA: 0x000C7088 File Offset: 0x000C5288
		protected override void OnClosed(EventArgs e)
		{
			this.progressBar.IsIndeterminate = false;
			base.OnClosed(e);
			ExportToProjectVM vm = base.DataContext as ExportToProjectVM;
			if (vm != null)
			{
				vm.Cancel();
			}
		}
	}
}
