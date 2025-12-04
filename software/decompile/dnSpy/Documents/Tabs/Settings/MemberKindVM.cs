using System;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.MVVM;

namespace dnSpy.Documents.Tabs.Settings
{
	// Token: 0x020005E3 RID: 1507
	internal sealed class MemberKindVM : ViewModelBase
	{
		// Token: 0x17000CCE RID: 3278
		// (get) Token: 0x06002EC8 RID: 11976 RVA: 0x000BD46B File Offset: 0x000BB66B
		public MemberKind Object { get; }

		// Token: 0x17000CCF RID: 3279
		// (get) Token: 0x06002EC9 RID: 11977 RVA: 0x000BD473 File Offset: 0x000BB673
		public string Text { get; }

		// Token: 0x06002ECA RID: 11978 RVA: 0x000BD47B File Offset: 0x000BB67B
		public MemberKindVM(MemberKind memberKind, string text)
		{
			this.Object = memberKind;
			this.Text = text;
		}
	}
}
