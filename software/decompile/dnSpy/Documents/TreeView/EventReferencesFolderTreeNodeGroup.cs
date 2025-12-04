using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x02000535 RID: 1333
	internal sealed class EventReferencesFolderTreeNodeGroup : ITreeNodeGroup2, ITreeNodeGroup, IComparer<TreeNodeData>
	{
		// Token: 0x06002A98 RID: 10904 RVA: 0x000AF466 File Offset: 0x000AD666
		public EventReferencesFolderTreeNodeGroup(double order)
		{
			this.Order = order;
		}

		// Token: 0x17000C05 RID: 3077
		// (get) Token: 0x06002A99 RID: 10905 RVA: 0x000AF475 File Offset: 0x000AD675
		// (set) Token: 0x06002A9A RID: 10906 RVA: 0x000AF47D File Offset: 0x000AD67D
		public double Order { get; set; }

		// Token: 0x06002A9B RID: 10907 RVA: 0x000AF488 File Offset: 0x000AD688
		public int Compare([AllowNull] TreeNodeData x, [AllowNull] TreeNodeData y)
		{
			if (x == y)
			{
				return 0;
			}
			bool flag = x is EventReferencesFolderNode;
			EventReferencesFolderNode b = y as EventReferencesFolderNode;
			if (!flag)
			{
				return -1;
			}
			if (b == null)
			{
				return 1;
			}
			return -1;
		}
	}
}
