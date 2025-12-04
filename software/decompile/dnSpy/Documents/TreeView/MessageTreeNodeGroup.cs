using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x02000526 RID: 1318
	internal sealed class MessageTreeNodeGroup : ITreeNodeGroup2, ITreeNodeGroup, IComparer<TreeNodeData>
	{
		// Token: 0x06002A59 RID: 10841 RVA: 0x000AEC92 File Offset: 0x000ACE92
		public MessageTreeNodeGroup(double order)
		{
			this.Order = order;
		}

		// Token: 0x17000BF6 RID: 3062
		// (get) Token: 0x06002A5A RID: 10842 RVA: 0x000AECA1 File Offset: 0x000ACEA1
		// (set) Token: 0x06002A5B RID: 10843 RVA: 0x000AECA9 File Offset: 0x000ACEA9
		public double Order { get; set; }

		// Token: 0x06002A5C RID: 10844 RVA: 0x000AECB4 File Offset: 0x000ACEB4
		public int Compare([AllowNull] TreeNodeData x, [AllowNull] TreeNodeData y)
		{
			if (x == y)
			{
				return 0;
			}
			bool flag = x is MessageNode;
			MessageNode b = y as MessageNode;
			if (!flag)
			{
				return -1;
			}
			if (b == null)
			{
				return 1;
			}
			return 0;
		}
	}
}
