using System;
using System.Collections.Generic;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.TreeView;
using dnSpy.Contracts.TreeView.Text;

namespace dnSpy.Settings.Dialog
{
	// Token: 0x020001FB RID: 507
	internal sealed class AppSettingsTreeViewNodeClassifierContext : TreeViewNodeClassifierContext
	{
		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x06001127 RID: 4391 RVA: 0x0004B9F4 File Offset: 0x00049BF4
		public SearchMatcher SearchMatcher { get; }

		// Token: 0x06001128 RID: 4392 RVA: 0x0004B9FC File Offset: 0x00049BFC
		public AppSettingsTreeViewNodeClassifierContext(SearchMatcher searchMatcher, string text, ITreeView treeView, TreeNodeData node, bool isToolTip, bool colorize, IReadOnlyCollection<SpanData<object>> colors = null) : base(text, treeView, node, isToolTip, colorize, colors)
		{
			if (searchMatcher == null)
			{
				throw new ArgumentNullException("searchMatcher");
			}
			this.SearchMatcher = searchMatcher;
		}
	}
}
