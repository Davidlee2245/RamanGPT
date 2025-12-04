using System;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.MVVM;

namespace dnSpy.Documents.Tabs.Settings
{
	// Token: 0x020005E4 RID: 1508
	internal sealed class DocumentFilterTypeVM : ViewModelBase
	{
		// Token: 0x17000CD0 RID: 3280
		// (get) Token: 0x06002ECB RID: 11979 RVA: 0x000BD491 File Offset: 0x000BB691
		public DocumentFilterType FilterType { get; }

		// Token: 0x17000CD1 RID: 3281
		// (get) Token: 0x06002ECC RID: 11980 RVA: 0x000BD499 File Offset: 0x000BB699
		public string Text { get; }

		// Token: 0x06002ECD RID: 11981 RVA: 0x000BD4A1 File Offset: 0x000BB6A1
		public DocumentFilterTypeVM(DocumentFilterType documentFilterType, string text)
		{
			this.FilterType = documentFilterType;
			this.Text = text;
		}
	}
}
