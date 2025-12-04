using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using dnSpy.Contracts.Utilities;

namespace dnSpy.Search
{
	// Token: 0x02000225 RID: 549
	internal sealed partial class SearchControl : UserControl
	{
		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x06001213 RID: 4627 RVA: 0x00051E5F File Offset: 0x0005005F
		public TextBox SearchTextBox
		{
			get
			{
				return this.searchTextBox;
			}
		}

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x06001214 RID: 4628 RVA: 0x00051E67 File Offset: 0x00050067
		public ListBox ListBox
		{
			get
			{
				return this.searchListBox;
			}
		}

		// Token: 0x06001215 RID: 4629 RVA: 0x00051E6F File Offset: 0x0005006F
		public SearchControl()
		{
			this.InitializeComponent();
		}

		// Token: 0x06001216 RID: 4630 RVA: 0x00051E7D File Offset: 0x0005007D
		private void searchListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			if (!UIUtilities.IsLeftDoubleClick<ListBoxItem>(this.searchListBox, e))
			{
				return;
			}
			e.Handled = true;
			EventHandler searchListBoxDoubleClick = this.SearchListBoxDoubleClick;
			if (searchListBoxDoubleClick == null)
			{
				return;
			}
			searchListBoxDoubleClick(this, EventArgs.Empty);
		}

		// Token: 0x1400005A RID: 90
		// (add) Token: 0x06001217 RID: 4631 RVA: 0x00051EAC File Offset: 0x000500AC
		// (remove) Token: 0x06001218 RID: 4632 RVA: 0x00051EE4 File Offset: 0x000500E4
		public event EventHandler SearchListBoxDoubleClick;
	}
}
