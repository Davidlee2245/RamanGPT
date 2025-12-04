using System;
using System.ComponentModel;
using dnSpy.Contracts.MVVM;

namespace dnSpy.Documents.Tabs.DocViewer.ToolTips
{
	// Token: 0x0200063E RID: 1598
	internal class CodeToolTipSettings : ViewModelBase, ICodeToolTipSettings, INotifyPropertyChanged
	{
		// Token: 0x17000D0C RID: 3340
		// (get) Token: 0x060030AF RID: 12463 RVA: 0x000C537F File Offset: 0x000C357F
		// (set) Token: 0x060030B0 RID: 12464 RVA: 0x000C5387 File Offset: 0x000C3587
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

		// Token: 0x040012A7 RID: 4775
		private bool syntaxHighlight = true;
	}
}
