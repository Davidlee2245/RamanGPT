using System;
using System.ComponentModel;

namespace dnSpy.Documents.Tabs.DocViewer.ToolTips
{
	// Token: 0x0200063D RID: 1597
	internal interface ICodeToolTipSettings : INotifyPropertyChanged
	{
		// Token: 0x17000D0B RID: 3339
		// (get) Token: 0x060030AE RID: 12462
		bool SyntaxHighlight { get; }
	}
}
