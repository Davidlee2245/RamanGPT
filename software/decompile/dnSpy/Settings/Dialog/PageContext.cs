using System;
using dnSpy.Contracts.TreeView;
using dnSpy.Contracts.TreeView.Text;

namespace dnSpy.Settings.Dialog
{
	// Token: 0x02000202 RID: 514
	internal sealed class PageContext
	{
		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x06001144 RID: 4420 RVA: 0x0004BD20 File Offset: 0x00049F20
		// (set) Token: 0x06001145 RID: 4421 RVA: 0x0004BD28 File Offset: 0x00049F28
		public IPageUIObjectLoader PageUIObjectLoader { get; set; }

		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x06001146 RID: 4422 RVA: 0x0004BD31 File Offset: 0x00049F31
		// (set) Token: 0x06001147 RID: 4423 RVA: 0x0004BD39 File Offset: 0x00049F39
		public ITreeView TreeView { get; set; }

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x06001148 RID: 4424 RVA: 0x0004BD42 File Offset: 0x00049F42
		// (set) Token: 0x06001149 RID: 4425 RVA: 0x0004BD4A File Offset: 0x00049F4A
		public ITreeViewNodeTextElementProvider TreeViewNodeTextElementProvider { get; set; }

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x0600114A RID: 4426 RVA: 0x0004BD53 File Offset: 0x00049F53
		// (set) Token: 0x0600114B RID: 4427 RVA: 0x0004BD5B File Offset: 0x00049F5B
		public SearchMatcher SearchMatcher { get; set; }
	}
}
