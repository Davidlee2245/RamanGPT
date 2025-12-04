using System;
using System.ComponentModel;
using dnSpy.Contracts.MVVM;

namespace dnSpy.Documents.Tabs.Dialogs
{
	// Token: 0x0200067B RID: 1659
	internal class TabsVMSettings : ViewModelBase, ITabsVMSettings, INotifyPropertyChanged
	{
		// Token: 0x17000D84 RID: 3460
		// (get) Token: 0x06003228 RID: 12840 RVA: 0x000C9577 File Offset: 0x000C7777
		// (set) Token: 0x06003229 RID: 12841 RVA: 0x000C957F File Offset: 0x000C777F
		public bool SyntaxHighlight
		{
			get
			{
				return this.syntaxHighlight;
			}
			set
			{
				if (this.syntaxHighlight != value)
				{
					this.syntaxHighlight = value;
					base.OnPropertyChanged("SyntaxHighlight");
				}
			}
		}

		// Token: 0x0400134B RID: 4939
		private bool syntaxHighlight = true;
	}
}
